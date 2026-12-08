using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using System.Text.RegularExpressions;

namespace MS_WEB.Services.Transactions
{
    public class GateOutWorkCreateTransactionService : IGateOutWorkCreateTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public GateOutWorkCreateTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask<List<string>> CreateGateOutWorkAsync(MstContainer mstContainer, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            List<string> returnErrors = new();

            //1.データ取得
            // コンテナ情報IDよりBL情報、許可情報、ヤード情報をつなぎあわせて情報を取得
            // コンテナ情報IDが指定される想定
            //2.データチェック
            // 存在チェック（コンテナ情報、BL情報は必須）
            var codeList = InventoryStatus.ImportInYardCodeList();
            var container = await _context.MstContainers
                .Include(x => x.Bls)
                .Where(x => x.DeleteFlg == 0)
                .Where(x => codeList.Any(code => code == x.InventoryStatus))
                .Where(x => x.ContainerInfoId == mstContainer.ContainerInfoId)
                .SingleOrDefaultAsync();
            if (container == null)
            {
                returnErrors.Add("データが見つかりません。(コンテナ情報)");
                return returnErrors;
            }
            var mstBl = container.Bls.FirstOrDefault();
            if (mstBl == null)
            {
                returnErrors.Add("データが見つかりません。(BL情報)");
                return returnErrors;
            }
            var permission = await _context.MstPermissions
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .FirstOrDefaultAsync();
            if (permission == null)
            {
                returnErrors.Add("データが見つかりません。(許可情報)");
                return returnErrors;
            }

            var yard = await _context.YotYards
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .SingleOrDefaultAsync();
            if (yard == null)
            {
                returnErrors.Add("データが見つかりません。(ヤード在庫情報)");
                return returnErrors;
            }

            // 税関検査の完了確認
            var inspections = await _context.MstInspections
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == mstContainer.ContainerInfoId)
                .ToListAsync();
            if (inspections.Any() &&
                inspections.Any(x => x.InspectionCompletionFlg != 1))
            {
                //検査ありかつ未完了の検査があった場合はエラー
                returnErrors.Add("税関検査未完了のため処理できません。");
                return returnErrors;
            }

            // FreeTimeの期限確認
            if (!permission.FreetimeTo.HasValue || permission.FreetimeTo.Value.Date < DateTime.Now.Date)
            {
                returnErrors.Add("FREETIMEが設定されていないか期限切れです。");
                return returnErrors;
            }

            // 許可情報のチェック（許可がない場合はNG）
            // 見る条件が変わる可能性があるので、いったん変数に格納
            var prmissionFlg = permission.GateOutWhetherFlg;
            if (prmissionFlg != 1)
            {
                returnErrors.Add("許可されていないため処理できません。");
                return returnErrors;
            }

            //　引き当て済みのチェック
            if (yard.StackStatus != "S")
            {
                returnErrors.Add("引当済みのため処理できません。");
                return returnErrors;
            }

            // プラカード情報
            var placard = await GetPlacard(userName);

            // コンテナ情報を更新
            container.Remarks = mstContainer.Remarks;
            container.CarrierJp = mstContainer.CarrierJp;
            container.Movement = mstContainer.TransportationDestination;
            container.PlacardNo = placard.PlacardNo;
            container.DeleteFlg = 0;
            container.LastUpdatedByCd = userName;
            container.UpdateDt = DateTime.Now;
            _context.Entry(container).State = EntityState.Modified;

            var isManage = await IsManageAfterGateOut(container.ReturnPlaceCd);
            var damages = await _context.MstDamages
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .ToListAsync();
            var workSchedule = new YotWorkSchedule()
            {
                ContainerInfoId = mstContainer.ContainerInfoId,
                PlacardNo = placard.PlacardNo,

                ContainerNo = mstContainer.ContainerNo,
                ContainerSize = mstContainer.ContainerSize,
                ContainerType = mstContainer.ContainerType,
                ContainerHeight = mstContainer.ContainerHeight,
                GrossWeight = mstContainer.GrossWeight,
                FreightformCd = mstContainer.FreightformCd,

                RequestingAgencyCd = "GT",
                OperationCd = "IO",
                WorkPriority = "3",
                LocationFrom = yard.YardBlockId,
                LocationTo = " ",
                BerthCd = mstContainer.BerthCd,
                VesselCd = mstContainer.VesselCd,
                BlNo = mstBl.BlNo,
                Pod = mstContainer.Pod,
                DsVoyageNo = mstContainer.VoyageNo,
                LdVoyageNo = "",

                SetReeferTemp = mstContainer.SetReeferTemp,
                PowersupplyFromSw = mstContainer.RefFlg,

                WorkStateCd = "1",
                InventoryStatusFrom = mstContainer.InventoryStatus,
                InventoryStatusTo = InventoryStatus.GetStatusGateOut(mstContainer.InventoryStatus, isManage),
                TerminalCd = yard?.TerminalCd ?? "",
                DamageSoundDiv = damages.Count == 0 ? "S" : "D",
                DeleteFlg = 0,
                LastUpdatedByCd = userName,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.Entry(workSchedule).State = EntityState.Added;

            yard.StackStatus = "R"; //予約
            yard.DeleteFlg = 0;
            yard.LastUpdatedByCd = userName;
            yard.UpdateDt = DateTime.Now;
            _context.Entry(yard).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return returnErrors;
        }

        private async ValueTask<bool> IsManageAfterGateOut(string returnPlaceCd)
        {
            var terminal = await _context.MsmTerminals
                .AsNoTracking()
                .Where(x => x.TerminalCd == returnPlaceCd)
                .SingleOrDefaultAsync();
            if (terminal == null) return false;
            return terminal.OwnershipFlg == 1;
        }

        private async ValueTask<YotPlacard> GetPlacard(string userName)
        {

            var now = DateTime.Now;
            var gateDt = $"{now:yyyyMMdd}";
            var placard = await _context.YotPlacards
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.GateDt == gateDt)
                .SingleOrDefaultAsync();

            //プラカード情報
            if (placard == null)
            {
                placard = new YotPlacard()
                {
                    GateDt = gateDt,
                    PlacardNo = "1",
                    DeleteFlg = 0,
                    LastUpdatedByCd = userName,
                    CreateDt = now,
                    UpdateDt = now,
                };
                _context.Entry(placard).State = EntityState.Added;
            }
            else
            {
                bool isInteger = int.TryParse(placard.PlacardNo, out int number);
                if (isInteger)
                {
                    placard.PlacardNo = (number + 1).ToString("0000");
                }
                else
                {
                    var charString = Regex.Match(placard.PlacardNo, @"[A-Za-z]+").Value;
                    var intNo = Regex.Match(placard.PlacardNo, @"\d+").Value;

                    var placardNo = Convert.ToInt32(intNo) + 1;
                    placard.PlacardNo = charString.Length == 2 ? charString + placardNo.ToString("00") : charString + placardNo.ToString("000");
                }

                placard.LastUpdatedByCd = userName;
                placard.UpdateDt = now;
                _context.Entry(placard).State = EntityState.Modified;
            }

            return placard;
        }

        public async ValueTask<List<string>> CreateEmptyVanWorkAsync(MstContainer mstContainer, MstContainer yardContainer, MstBooking mstBooking, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            List<string> returnErrors = new();

            //1.データ取得
            //コンテナ情報IDよりBooking情報、ヤード情報をつなぎあわせて情報を取得
            //コンテナ情報IDが指定される想定
            // 2.データチェック
            // 存在チェック（コンテナマスタ、コンテナ情報、Booking情報は必須）
            //MST_CONTAINER

            var codeList = InventoryStatus.EmptyInYardCodeList();
            codeList.Add(InventoryStatus.ExportSchedule.Code);
            codeList.Add(InventoryStatus.ExportEmptyGateOut.Code);
           var container = await _context.MstContainers
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == mstContainer.ContainerInfoId)
                .Where(x => codeList.Any(code => code == x.InventoryStatus))
                .SingleOrDefaultAsync();
            if (container == null)
            {
                returnErrors.Add("データが見つかりません。(コンテナ情報)");
                return returnErrors;
            }

            //YOT_YARD
            var yard = await _context.YotYards
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerNo == yardContainer.ContainerNo)
                .Where(x => x.ContainerInfoId == yardContainer.ContainerInfoId)
                .SingleOrDefaultAsync();
            if (yard == null)
            {
                yard = await _context.YotYards
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerNo == yardContainer.ContainerNo)
                .SingleOrDefaultAsync();
                if (yard == null)
                {
                    returnErrors.Add("データが見つかりません。(ヤード在庫情報)");
                    return returnErrors;
                }
            }

            //ci2は無視

            //MST_BOOKING
            MstBooking booking;
            if (mstContainer.BookingId > 0)
            {
                booking = await _context.MstBookings
                    .AsNoTracking()
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.BookingId == mstContainer.BookingId)
                    .SingleOrDefaultAsync();
            }
            else
            {
                booking = mstBooking;
                mstContainer.PortScheduleId = booking.PortScheduleId;
                mstContainer.BookingId = booking.BookingId;
            }
            if (booking == null)
            {
                returnErrors.Add("データが見つかりません。(Booking情報)");
                return returnErrors;
            }

            //　引き当て済みのチェック
            if (yard.StackStatus != "S")
            {
                returnErrors.Add("引当済みのため処理できません。");
                return returnErrors;
            }

            //プラカード情報
            var placard = await GetPlacard(userName);

            // コンテナ情報を更新（インベントリーステータスは搬出で）
            if (string.IsNullOrWhiteSpace(mstContainer.ContainerNo) &&
                mstContainer.ContainerInfoId != yardContainer.ContainerInfoId)
            {

                var yardCntr = await _context.MstContainers
                     .Where(x => x.ContainerInfoId == yardContainer.ContainerInfoId)
                     .SingleOrDefaultAsync();
                if (yardCntr != null)
                {
                    yardCntr.DeleteFlg = 1;
                    yardCntr.LastUpdatedByCd = userName;
                    yardCntr.UpdateDt = DateTime.Now;
                    _context.Entry(yardCntr).State = EntityState.Modified;
                }

                mstContainer.ContainerNo = yardContainer.ContainerNo;
                container.ContainerNo = yardContainer.ContainerNo;
            }
            container.PortScheduleId = mstContainer.PortScheduleId;
            container.BookingId = mstContainer.BookingId;
            container.Remarks = mstContainer.Remarks;
            container.CarrierJp = mstContainer.CarrierJp;
            container.PlacardNo = placard.PlacardNo;
            container.FreightformCd = "E";
            container.DeleteFlg = 0;
            container.LastUpdatedByCd = userName;
            container.UpdateDt = DateTime.Now;
            _context.Entry(container).State = EntityState.Modified;

            codeList = InventoryStatus.EmptyInYardCodeList();
            var containers = await _context.MstContainers
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerNo == mstContainer.ContainerNo)
                .Where(x => codeList.Any(code => code == x.InventoryStatus))
                .ToListAsync();
            foreach (var cntr in containers)
            {
                cntr.InventoryStatus = InventoryStatus.GetStatusGateOutToOutOfManage(cntr.InventoryStatus);
                _context.Entry(cntr).State = EntityState.Modified;
            }

            var isManage = await IsManageAfterGateOut(container.ReturnPlaceCd);
            var damages = await _context.MstDamages
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .ToListAsync();
            //作業予定の作成
            //YOT_WORK_SCHEDULE
            var workSchedule = new YotWorkSchedule()
            {
                ContainerInfoId = mstContainer.ContainerInfoId,
                PlacardNo = placard.PlacardNo,

                ContainerNo = mstContainer.ContainerNo,
                ContainerSize = mstContainer.ContainerSize,
                ContainerType = mstContainer.ContainerType,
                ContainerHeight = mstContainer.ContainerHeight,
                GrossWeight = mstContainer.GrossWeight,
                FreightformCd = "E",

                RequestingAgencyCd = "GT",
                OperationCd = "VO",
                WorkPriority = "3",
                LocationFrom = yard.YardBlockId,
                LocationTo = " ",
                BerthCd = mstContainer.BerthCd,
                VesselCd = mstContainer.VesselCd,
                BookingNo = booking.BookingNo,
                Pod = mstContainer.Pod,
                LdVoyageNo = booking.VoyageNo,
                WorkStateCd = "1",
                InventoryStatusFrom = mstContainer.InventoryStatus,
                InventoryStatusTo = InventoryStatus.GetStatusGateOut(mstContainer.InventoryStatus, isManage),
                TerminalCd = yard?.TerminalCd ?? "",
                DamageSoundDiv = damages.Count == 0 ? "S" : "D",
                DeleteFlg = 0,
                LastUpdatedByCd = userName,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
            };
            _context.Entry(workSchedule).State = EntityState.Added;

            if (string.IsNullOrWhiteSpace(mstContainer.ContainerNo) &&
                mstContainer.ContainerInfoId != yardContainer.ContainerInfoId)
                yard.ContainerInfoId = mstContainer.ContainerInfoId;

            yard.StackStatus = "R"; //予約
            yard.DeleteFlg = 0;
            yard.LastUpdatedByCd = userName;
            yard.UpdateDt = DateTime.Now;
            _context.Entry(yard).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return returnErrors;
        }

        public async ValueTask CreateInspectionWorkAsync(MstContainer mstContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var blNo = "";
            var bookingNo = "";
            var Vessel = "";
            var imVoy = "";
            var exVoy = "";

            var importExportContainer = await FetchImportExportContainerByContainerInfoIdAsync(mstContainer.ContainerInfoId);

            if (importExportContainer == null)
                throw new InvalidOperationException("データが見つかりません。");

            var msmContaienr = await FetchByContainerNoAsync(importExportContainer.ContainerNo);
            var mstInspection = await FetchByInspectionIdAsync(Convert.ToInt32(importExportContainer.InspectionId));
            var yotYard = await FetchYotYardByContainerInfoIdAsync(importExportContainer.ContainerInfoId);

            if (msmContaienr == null || mstInspection == null || yotYard == null)
                throw new InvalidOperationException("データが見つかりません。");

            if (yotYard.StackStatus != "S")
                throw new InvalidOperationException("引当済みのため処理できません。");

            if (importExportContainer.Bls.Count > 0)
            {
                var bl = importExportContainer.Bls.FirstOrDefault();

                if (bl != null)
                {
                    blNo = bl.BlNo;
                    Vessel = bl.VesselCd;
                    imVoy = bl.VoyageNo;
                }
            }
            else if (importExportContainer.BookingId != null)
            {
                var booking = await FetchByBookingIdAsync(Convert.ToInt32(importExportContainer.BookingId));

                if (booking != null)
                {
                    bookingNo = booking.BookingNo;
                    Vessel = booking.VesselCd;
                    exVoy = booking.VoyageNo;
                }
            }

            var placard = await GetPlacard(mstContainer.LastUpdatedByCd);

            importExportContainer.Remarks = mstContainer.Remarks;
            importExportContainer.CarrierJp = mstContainer.CarrierJp;
            importExportContainer.HandOverSealNo1 = mstContainer.HandOverSealNo1;
            importExportContainer.HandOverSealNo2 = mstContainer.HandOverSealNo2;
            importExportContainer.HandOverSealNo3 = mstContainer.HandOverSealNo3;
            importExportContainer.PlacardNo = placard.PlacardNo;
            importExportContainer.DeleteFlg = 0;
            importExportContainer.LastUpdatedByCd = mstContainer.LastUpdatedByCd;
            importExportContainer.UpdateDt = DateTime.Now;

            _context.Entry(importExportContainer).State = EntityState.Modified;

            var isManage = await IsManageAfterGateOut(importExportContainer.ReturnPlaceCd);
            var damages = await _context.MstDamages
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == importExportContainer.ContainerInfoId)
                .ToListAsync();
            var yotWorkSchedule = new YotWorkSchedule()
            {

                ContainerInfoId = importExportContainer.ContainerInfoId,
                PlacardNo = placard.PlacardNo,
                ContainerNo = importExportContainer.ContainerNo,
                ContainerSize = importExportContainer.ContainerSize,
                ContainerType = importExportContainer.ContainerType,
                ContainerHeight = importExportContainer.ContainerHeight,
                GrossWeight = importExportContainer.GrossWeight,
                FreightformCd = importExportContainer.FreightformCd,
                InspectionId = mstInspection.InspectionId,
                RequestingAgencyCd = "GT",
                OperationCd = "CO",
                WorkPriority = "3",
                LocationFrom = yotYard.YardBlockId,
                LocationTo = " ",
                BerthCd = importExportContainer.BerthCd,
                VesselCd = Vessel,
                BookingNo = bookingNo,
                BlNo = blNo,
                DsVoyageNo = imVoy,
                LdVoyageNo = exVoy,
                SetReeferTemp = importExportContainer.SetReeferTemp,
                PowersupplyFromSw = importExportContainer.RefFlg,
                WorkStateCd = "1",
                InventoryStatusFrom = importExportContainer.InventoryStatus,
                InventoryStatusTo = InventoryStatus.GetStatusGateOut(mstContainer.InventoryStatus, isManage),
                TerminalCd = yotYard?.TerminalCd ?? "",
                DamageSoundDiv = damages.Count == 0 ? "S" : "D",
                DeleteFlg = 0,
                LastUpdatedByCd = mstContainer.LastUpdatedByCd,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.Entry(yotWorkSchedule).State = EntityState.Added;

            yotYard.StackStatus = "R";
            yotYard.DeleteFlg = 0;
            yotYard.LastUpdatedByCd = mstContainer.LastUpdatedByCd;
            yotYard.UpdateDt = DateTime.Now;

            _context.Entry(yotYard).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        public async ValueTask CreateForwardingWorkAsync(MstContainer mstContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var forwardingContainer = await FetchForwardingContainerByContainerInfoIdAsync(mstContainer.ContainerInfoId);

            if (forwardingContainer == null)
                throw new InvalidOperationException("データが見つかりません。");

            var msmContaienr = await FetchByContainerNoAsync(forwardingContainer.ContainerNo);
            var mstForwarding = await FetchByForwardingIdAsync(Convert.ToInt32(forwardingContainer.ForwardingId));
            var yotYard = await FetchYotYardByContainerNoAsync(forwardingContainer.ContainerNo);

            if (msmContaienr == null || mstForwarding == null || yotYard == null)
                throw new InvalidOperationException("データが見つかりません。");

            if (yotYard.StackStatus != "S")
                throw new InvalidOperationException("引当済みのため処理できません。");

            var placard = await GetPlacard(mstContainer.LastUpdatedByCd);

            forwardingContainer.ForwardingId = mstForwarding.ForwardingId;
            forwardingContainer.FreightformCd = "E";
            forwardingContainer.PlacardNo = placard.PlacardNo;
            forwardingContainer.Remarks = mstContainer.Remarks;
            forwardingContainer.CarrierJp = mstContainer.CarrierJp;
            forwardingContainer.DeleteFlg = 0;
            forwardingContainer.LastUpdatedByCd = mstContainer.LastUpdatedByCd;
            forwardingContainer.UpdateDt = DateTime.Now;

            _context.Entry(forwardingContainer).State = EntityState.Modified;

            var isManage = await IsManageAfterGateOut(forwardingContainer.ReturnPlaceCd);
            var damages = await _context.MstDamages
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == forwardingContainer.ContainerInfoId)
                .ToListAsync();
            var yotWorkSchedule = new YotWorkSchedule()
            {
                ContainerInfoId = forwardingContainer.ContainerInfoId,
                PlacardNo = placard.PlacardNo,
                ContainerNo = forwardingContainer.ContainerNo,
                ContainerSize = forwardingContainer.ContainerSize,
                ContainerType = forwardingContainer.ContainerType,
                ContainerHeight = forwardingContainer.ContainerHeight,
                GrossWeight = forwardingContainer.GrossWeight,
                FreightformCd = forwardingContainer.FreightformCd,
                RequestingAgencyCd = "GT",
                OperationCd = "PO",
                WorkPriority = "3",
                LocationFrom = yotYard.YardBlockId,
                LocationTo = " ",
                BerthCd = forwardingContainer.BerthCd,
                WorkStateCd = "1",
                ForwardingNo = mstForwarding.ForwardingNo,
                InventoryStatusFrom = forwardingContainer.InventoryStatus,
                InventoryStatusTo = InventoryStatus.GetStatusGateOut(mstContainer.InventoryStatus, isManage),
                TerminalCd = yotYard?.TerminalCd ?? "",
                DamageSoundDiv = damages.Count == 0 ? "S" : "D",
                DeleteFlg = 0,
                LastUpdatedByCd = mstContainer.LastUpdatedByCd,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.Entry(yotWorkSchedule).State = EntityState.Added;

            yotYard.StackStatus = "R";
            yotYard.DeleteFlg = 0;
            yotYard.LastUpdatedByCd = mstContainer.LastUpdatedByCd;
            yotYard.UpdateDt = DateTime.Now;

            _context.Entry(yotYard).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        private async ValueTask<MstContainer> FetchImportExportContainerByContainerInfoIdAsync(int containerInfoId)
        {
            var codeList = InventoryStatus.ImportInYardCodeList();
            codeList.AddRange(InventoryStatus.ExportInYardCodeList());
            return await _context.MstContainers
                .Include(x => x.Bls)
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId
                    && x.FreightformCd == "F"
                    && codeList.Any(code => code == x.InventoryStatus));
        }

        private async ValueTask<MsmContainer> FetchByContainerNoAsync(string containerNo)
        {
            return await _context.MsmContainers
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo);
        }

        private async ValueTask<MstInspection> FetchByInspectionIdAsync(int inspectionId)
        {
            return await _context.MstInspections
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.InspectionId == inspectionId);
        }

        private async ValueTask<YotYard> FetchYotYardByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.YotYards
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<MstBl> FetchByBlIdAsync(int blId)
        {
            return await _context.MstBls
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.BlId == blId);
        }

        private async ValueTask<MstBooking> FetchByBookingIdAsync(int bookingId)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.BookingId == bookingId);
        }

        private async ValueTask<MstContainer> FetchForwardingContainerByContainerInfoIdAsync(int containerInfoId)
        {
            var codeList = InventoryStatus.EmptyInYardCodeList();
            return await _context.MstContainers
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId
                    && ((codeList.Any(code => code == x.InventoryStatus)
                        && x.FreightformCd == "E")
                        || x.InventoryStatus == InventoryStatus.VanSchedule.Code));
        }

        private async ValueTask<MstForwarding> FetchByForwardingIdAsync(int forwardingId)
        {
            return await _context.MstForwardings
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ForwardingId == forwardingId);
        }

        private async ValueTask<YotYard> FetchYotYardByContainerNoAsync(string containerNo)
        {
            return await _context.YotYards
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo);
        }
    }
}