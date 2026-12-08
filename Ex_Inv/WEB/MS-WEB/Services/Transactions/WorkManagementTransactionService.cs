using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Exceptions;

namespace MS_WEB.Services.Transactions
{
    public class WorkManagementTransactionService : IWorkManagementTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public WorkManagementTransactionService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask<List<string>> RegistDsWork(string userName, int portScheduleId)
        {
            _context = await _factory.CreateDbContextAsync();

            List<string> returnErrors = new();

            //await _context.SaveChangesAsync();

            //入港予定情報の取得
            var ps = await _context.MstPortschedules
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.PortScheduleId == portScheduleId)
                .SingleOrDefaultAsync();
            if (ps == null)
            {
                // 該当データが無い場合、エラーをセット
                returnErrors.Add("データが見つかりません。(作業予定)");
                return returnErrors;
            }

            var workSchedules = await _context.YotWorkSchedules
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.VesselCd == ps.VesselCd)
                .Where(x => x.DsVoyageNo == ps.ImpVoyageNo)
                .Where(x => x.OperationCd == "DS")
                .ToListAsync();

            //既存の作業予定削除
            _context.YotWorkSchedules.RemoveRange(workSchedules);

            //BLコンテナ情報を取得
            // コンテナ情報IDよりBL情報、ヤード情報をつなぎあわせて情報を取得
            var containers = await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.PortScheduleId == portScheduleId)
                .Where(x => x.Bls.Count > 0)
                .ToListAsync();

            foreach (var cn in containers)
            {
                var bl = cn.Bls.FirstOrDefault();
                if (bl == null)
                {
                    continue;
                }

                // 作業実績の存在チェック
                var wr = await _context.YotWorkResults
                    .AsNoTracking()
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.ContainerInfoId == cn.ContainerInfoId)
                    .Where(x => x.VesselCd == cn.VesselCd)
                    .Where(x => x.DsVoyageNo == cn.VoyageNo)
                    .Where(x => x.OperationCd == "DS")
                    .SingleOrDefaultAsync();
                if (wr != null)
                {
                    //すでに実績あり
                    continue;
                }

                var ws = new YotWorkSchedule()
                {
                    ContainerInfoId = cn.ContainerInfoId,
                    PlacardNo = null,

                    ContainerNo = cn.ContainerNo,
                    ContainerSize = cn.ContainerSize,
                    ContainerType = cn.ContainerType,
                    ContainerHeight = cn.ContainerHeight,
                    GrossWeight = cn.GrossWeight,
                    FreightformCd = cn.FreightformCd,
                    RequestingAgencyCd = "VP",
                    OperationCd = "DS",
                    WorkPriority = "2",
                    LocationFrom = "CH",
                    LocationTo = "YARD",
                    BerthCd = ps.BerthCd,
                    OperatorCd = cn.OperatorCd,
                    VesselCd = cn.VesselCd,
                    BlNo = bl.BlNo,
                    Pod = cn.Pod,
                    DsVoyageNo = cn.VoyageNo,
                    LdVoyageNo = "",
                    VehicleIdTo = "1",
                    SetReeferTemp = cn.SetReeferTemp,
                    WorkStateCd = "0",
                    InventoryStatusFrom = cn.InventoryStatus,
                    InventoryStatusTo = cn.FreightformCd == "E" ? InventoryStatus.ImportEmptyDischarge.Code : InventoryStatus.ImportFullDischarge.Code,
                    TerminalCd = ps.YardBlockId,
                    DamageSoundDiv = "U",
                    DeleteFlg = 0,
                    LastUpdatedByCd = userName,
                    CreateDt = DateTime.Now,
                    UpdateDt = DateTime.Now
                };
                _context.YotWorkSchedules.Add(ws);

                //ヤード情報は実績が上がったら作成する
                //ここではつくらない（本船プランのため）
            }
            await _context.SaveChangesAsync();
            return new List<string>();
        }

        public async ValueTask<List<string>> RegistLdWork(string userName, int portScheduleId)
        {
            _context = await _factory.CreateDbContextAsync();

            List<string> returnErrors = new();

            //await _context.SaveChangesAsync();

            //入港予定情報の取得
            var ps = await _context.MstPortschedules
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.PortScheduleId == portScheduleId)
                .SingleOrDefaultAsync();
            if (ps == null)
            {
                // 該当データが無い場合、エラーをセット
                returnErrors.Add("データが見つかりません。(作業予定)");
                return returnErrors;
            }

            var workSchedules = await _context.YotWorkSchedules
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.VesselCd == ps.VesselCd)
                .Where(x => x.LdVoyageNo == ps.ExpVoyageNo)
                .Where(x => x.OperationCd == "LD")
                .ToListAsync();

            //既存の作業予定削除
            _context.YotWorkSchedules.RemoveRange(workSchedules);

            //Bookingコンテナ情報を取得
            // コンテナ情報IDよりBL情報、ヤード情報をつなぎあわせて情報を取得
            var containers = await _context.MstContainers
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.PortScheduleId == portScheduleId)
                .Where(x => x.BookingId > 0)
                .ToListAsync();

            foreach (var cn in containers)
            {
                var book = await _context.MstBookings
                    .AsNoTracking()
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.BookingId == cn.BookingId)
                    .SingleOrDefaultAsync();
                if (book == null)
                {
                    continue;
                }

                var yard = await _context.YotYards
                    .AsNoTracking()
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.ContainerInfoId == cn.ContainerInfoId)
                    .SingleOrDefaultAsync();
                //if (yard == null)
                //{
                //    continue;
                //}

                // 作業実績の存在チェック
                var wr = await _context.YotWorkResults
                    .AsNoTracking()
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.ContainerInfoId == cn.ContainerInfoId)
                    .Where(x => x.VesselCd == cn.VesselCd)
                    .Where(x => x.LdVoyageNo == cn.VoyageNo)
                    .Where(x => x.OperationCd == "LD")
                    .SingleOrDefaultAsync();
                if (wr != null)
                {
                    //すでに実績あり
                    continue;
                }

                var damages = await _context.MstDamages
                    .AsNoTracking()
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.ContainerInfoId == cn.ContainerInfoId)
                    .ToListAsync();

                var ws = new YotWorkSchedule()
                {
                    ContainerInfoId = cn.ContainerInfoId,
                    PlacardNo = null,

                    ContainerNo = cn.ContainerNo,
                    ContainerSize = cn.ContainerSize,
                    ContainerType = cn.ContainerType,
                    ContainerHeight = cn.ContainerHeight,
                    GrossWeight = cn.GrossWeight,
                    FreightformCd = cn.FreightformCd,
                    RequestingAgencyCd = "VP",
                    OperationCd = "LD",
                    WorkPriority = "2",
                    LocationFrom = "YARD",
                    LocationTo = "CH",
                    BerthCd = ps.BerthCd,
                    OperatorCd = cn.OperatorCd,
                    VesselCd = cn.VesselCd,
                    BookingNo = book.BookingNo,
                    Pod = cn.Pod,
                    DsVoyageNo = "",
                    LdVoyageNo = cn.VoyageNo,
                    VehicleIdFrom = "1",
                    SetReeferTemp = cn.SetReeferTemp,
                    WorkStateCd = "0",
                    InventoryStatusFrom = cn.InventoryStatus,
                    InventoryStatusTo = cn.FreightformCd == "E" ? InventoryStatus.ExportEmptyLoadingEndOfManage.Code : InventoryStatus.ExportFullLoadingEndOfManage.Code,
                    TerminalCd = yard?.TerminalCd ?? "",
                    DamageSoundDiv = damages.Count == 0 ? "S" : "D",
                    DeleteFlg = 0,
                    LastUpdatedByCd = userName,
                    CreateDt = DateTime.Now,
                    UpdateDt = DateTime.Now
                };
                _context.YotWorkSchedules.Add(ws);

                //ヤード情報は実績が上がったら削除する
                //ここでは削除しない（本船プランのため）
            }
            await _context.SaveChangesAsync();
            return new List<string>();
        }

        public async ValueTask<List<string>> RegistWorkProgressAsync(string userName, int workScheduleId,
            string cargohandringVehicleCd, string locationFrom, string locationTo, string remarks)
        {
            _context = await _factory.CreateDbContextAsync();

            List<string> returnErrors = new();

            var ws = await _context.YotWorkSchedules
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.WorkScheduleId == workScheduleId)
                .SingleOrDefaultAsync();
            if (ws == null)
            {
                // 該当データが無い場合、エラーをセット
                returnErrors.Add("データが見つかりません。(作業予定)");
                return returnErrors;
            }

            // 作業予定のリマーク、荷役機器を更新、FROM、TOのロケーション更新
            ws.LocationFrom = locationFrom;
            ws.LocationTo = locationTo;
            ws.Remarks = remarks;
            ws.VehicleIdFrom = cargohandringVehicleCd;
            ws.VehicleIdTo = cargohandringVehicleCd;
            ws.DeleteFlg = 0;
            ws.LastUpdatedByCd = userName;
            ws.UpdateDt = DateTime.Now;
            ws.WorkStartDt = DateTime.Now;
            _context.Entry(ws).State = EntityState.Modified;

            var upLocation = "";
            if (ws.OperationCd.Substring(1, 1).Equals("O") || ws.OperationCd.Equals("LD"))
            {
                upLocation = locationFrom;
            }
            else
            {
                upLocation = locationTo;
            }

            var yardData = await _context.YotYards
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == ws.ContainerInfoId)
                .SingleOrDefaultAsync();
            if (yardData != null)
            {
                yardData.YardBlockId = upLocation;
                yardData.DeleteFlg = 0;
                yardData.LastUpdatedByCd = userName;
                yardData.UpdateDt = DateTime.Now;
                _context.Entry(yardData).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();

            return new List<string>();
        }

        public async ValueTask<List<string>> CompleteToWorkAsync(string userName, int workScheduleId)
        {
            _context = await _factory.CreateDbContextAsync();

            List<string> returnErrors = new();

            //作業予定のステータスを3完了にする
            //作業終了を現在時刻を入れる
            var ws = await _context.YotWorkSchedules
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.WorkScheduleId == workScheduleId)
                .SingleOrDefaultAsync();
            if (ws == null)
            {
                // 該当データが無い場合、エラーをセット
                returnErrors.Add("データが見つかりません。(作業予定)");
                return returnErrors;
            }

            ws.WorkStateCd = "3";
            //ws.WorkStartDt = null;
            ws.WorkEndDt = DateTime.Now;
            ws.DeleteFlg = 0;
            ws.LastUpdatedByCd = userName;
            ws.UpdateDt = DateTime.Now;
            _context.Entry(ws).State = EntityState.Modified;

            //作業実績に転機し、予定を消す
            var wr = new YotWorkResult()
            {
                WorkScheduleId = ws.WorkScheduleId,
                ContainerInfoId = ws.ContainerInfoId,
                PlacardNo = ws.PlacardNo,
                ContainerNo = ws.ContainerNo,
                ContainerSize = ws.ContainerSize,
                ContainerType = ws.ContainerType,
                ContainerHeight = ws.ContainerHeight,
                GrossWeight = ws.GrossWeight,
                FreightformCd = ws.FreightformCd,
                WorkStartDt = ws.WorkStartDt,
                WorkEndDt = ws.WorkEndDt,
                RequestingAgencyCd = ws.RequestingAgencyCd,
                OperationCd = ws.OperationCd,
                WorkPriority = ws.WorkPriority,
                LocationFrom = ws.LocationFrom,
                LocationTo = ws.LocationTo,
                ChassisAllocateCd = ws.ChassisAllocateCd,
                BerthCd = ws.BerthCd,
                OperatorCd = ws.OperatorCd,
                VesselCd = ws.VesselCd,
                BookingNo = ws.BookingNo,
                BlNo = ws.BlNo,
                Pod = ws.Pod,
                DsVoyageNo = ws.DsVoyageNo,
                LdVoyageNo = ws.LdVoyageNo,
                VehicleIdFrom = ws.VehicleIdFrom,
                VehicleIdTo = ws.VehicleIdTo,
                SetReeferTemp = ws.SetReeferTemp,
                PowersupplyFromSw = ws.PowersupplyFromSw,
                PowersupplyToSw = ws.PowersupplyToSw,
                OvertimeSw = ws.OvertimeSw,
                WashInFlg = ws.WashInFlg,
                InspectionId = ws.InspectionId,
                FfContainreNo = ws.FfContainreNo,
                RepairFlg = ws.RepairFlg,
                WorkStateCd = ws.WorkStateCd,
                InventoryStatusFrom = ws.InventoryStatusFrom,
                InventoryStatusTo = ws.InventoryStatusTo,
                TerminalCd = ws.TerminalCd,
                DamageSoundDiv = ws.DamageSoundDiv,
                DeleteFlg = 0,
                LastUpdatedByCd = userName,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };
            _context.YotWorkResults.Add(wr);

            bool IsChangeContainerInfo = false;
            //ヤード情報Sにする（INのとき）
            //ヤード情報を消す（OUTのとき）
            if (ws.OperationCd.Substring(1, 1).Equals("O") || ws.OperationCd.Equals("LD"))
            {
                var codeList = InventoryStatus.ManageCodeList();
                // コンテナ情報を更新
                var mstContainer = await _context.MstContainers
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.ContainerInfoId == ws.ContainerInfoId)
                    .Where(x => codeList.Any(code => code == x.InventoryStatus))
                    .SingleOrDefaultAsync();
                if (mstContainer != null)
                {
                    mstContainer.YardLocation = "";
                    mstContainer.ManagementFlg = 1;
                    mstContainer.DeleteFlg = 0;
                    mstContainer.LastUpdatedByCd = userName;
                    mstContainer.UpdateDt = DateTime.Now;
                    if (ws.OperationCd.Equals("LD"))
                    {
                        //インベントリーステータスはLDのときのみ更新
                        if (mstContainer.FreightformCd == "E")
                        {
                            mstContainer.InventoryStatus = InventoryStatus.ExportEmptyLoadingEndOfManage.Code;
                        }
                        else
                        {
                            mstContainer.InventoryStatus = InventoryStatus.ExportFullLoadingEndOfManage.Code;
                        }
                    }
                    _context.Entry(mstContainer).State = EntityState.Modified;
                }

                if (ws.OperationCd.Substring(1, 1).Equals("O") && !ws.OperationCd.Equals("SO"))
                {
                    //CYO作成要求（ゲート引取作業完了時）LDとSOは作成しない
                    var mstNaccs = new MstNacc()
                    {
                        NaccsType = 1,
                        //todo: DB項目不一致のため一時無効化する
                        //NaccsFolder= "CYO",
                        //SendrequestFlag = 1,
                        //PortScheduleId = mstContainer.PortScheduleId,
                        ContainerInfoId = ws.ContainerInfoId,
                        ContainerNo = ws.ContainerNo,
                        //todo: DB項目不一致のため一時無効化する
                        //BlId= mstContainer.BlId,
                        //BlNo = ws.BlNo,
                        //WorkScheduleId= ws.WorkScheduleId,

                        DeleteFlg = 0,
                        LastUpdatedByCd = userName,
                        CreateDt = DateTime.Now,
                        UpdateDt = DateTime.Now
                    };
                    _context.MstNaccs.Add(mstNaccs);
                }
                var mstPermission = await _context.MstPermissions
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.ContainerInfoId == ws.ContainerInfoId)
                    .SingleOrDefaultAsync();
                if (mstPermission != null)
                {
                    mstPermission.GateOutDate = DateTime.Now;
                    mstPermission.DeleteFlg = 0;
                    mstPermission.LastUpdatedByCd = userName;
                    mstPermission.UpdateDt = DateTime.Now;
                    _context.Entry(mstPermission).State = EntityState.Modified;
                }
                var delYardData = await _context.YotYards
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.ContainerInfoId == ws.ContainerInfoId)
                    .SingleOrDefaultAsync();
                if (delYardData != null)
                {
                    _context.YotYards.Remove(delYardData);
                }
            }
            else
            {
                // コンテナ情報を更新
                string invent = "";
                invent = InventoryStatus.GetStatusGateInWorkEnd(ws.OperationCd, ws.FreightformCd);
                if (!string.IsNullOrWhiteSpace(invent))
                {
                    var mstContainer = await _context.MstContainers
                        .Where(x => x.DeleteFlg == 0)
                        .Where(x => x.ContainerInfoId == ws.ContainerInfoId)
                        .SingleOrDefaultAsync();
                    if (mstContainer != null)
                    {
                        mstContainer.YardLocation = ws.LocationTo;
                        mstContainer.InventoryStatus = invent;
                        mstContainer.DeleteFlg = 0;
                        mstContainer.LastUpdatedByCd = userName;
                        mstContainer.UpdateDt = DateTime.Now;
                        _context.Entry(mstContainer).State = EntityState.Modified;
                    }
                    if (ws.OperationCd == "VI")
                    { //輸入返却
                        //元となったコンテナの情報をコピー
                        var mstContainerVan = new MstContainer();
                        mstContainerVan.ContainerNo = mstContainer.ContainerNo;
                        mstContainerVan.ContainerSize = mstContainer.ContainerSize;
                        mstContainerVan.ContainerType = mstContainer.ContainerType;
                        mstContainerVan.ContainerHeight = mstContainer.ContainerHeight;
                        mstContainerVan.OperatorCd = mstContainer.OperatorCd;
                        mstContainerVan.ShippingCd = mstContainer.ShippingCd;
                        mstContainerVan.YardLocation = mstContainer.YardLocation;

                        mstContainerVan.FreightformCd = "E";
                        mstContainerVan.InventoryStatus = InventoryStatus.VanpoolStockContainer.Code;
                        mstContainerVan.DeleteFlg = 0;
                        mstContainerVan.LastUpdatedByCd = userName;
                        mstContainerVan.CreateDt = DateTime.Now;
                        //通常空コンテナとして登録
                        _context.Entry(mstContainerVan).State = EntityState.Added;

                        IsChangeContainerInfo = true;
                    }
                }

                if (ws.OperationCd.Substring(0, 1).Equals("I") && !ws.OperationCd.Equals("SI"))
                {

                    var codeList = InventoryStatus.ManageCodeList();
                    var mstContainer = await _context.MstContainers
                        .Where(x => x.DeleteFlg == 0)
                        .Where(x => x.ContainerInfoId == ws.ContainerInfoId)
                        .Where(x => codeList.Any(code => code == x.InventoryStatus))
                        .SingleOrDefaultAsync();

                    //CYA作成要求（ゲート引取作業完了時）DSとSIは作成しない
                    var mstNaccs = new MstNacc()
                    {
                        NaccsType = 1,
                        //todo: DB項目不一致のため一時無効化する
                        //NaccsFolder= "CYA",
                        //SendrequestFlag = 1,
                        //PortScheduleId = mstContainer.PortScheduleId,
                        ContainerInfoId = ws.ContainerInfoId,
                        ContainerNo = ws.ContainerNo,
                        //todo: DB項目不一致のため一時無効化する
                        //BlId= mstContainer.BlId,
                        //BlNo = ws.BlNo,
                        //WorkScheduleId= ws.WorkScheduleId,

                        DeleteFlg = 0,
                        LastUpdatedByCd = userName,
                        CreateDt = DateTime.Now,
                        UpdateDt = DateTime.Now
                    };
                    _context.MstNaccs.Add(mstNaccs);
                }

                var mstPermission = await _context.MstPermissions
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.ContainerInfoId == ws.ContainerInfoId)
                    .SingleOrDefaultAsync();
                if (mstPermission != null)
                {
                    if (!ws.OperationCd.Equals("DS"))
                        mstPermission.GateInDate = DateTime.Now;
                    mstPermission.DeleteFlg = 0;
                    mstPermission.LastUpdatedByCd = userName;
                    mstPermission.UpdateDt = DateTime.Now;
                    _context.Entry(mstPermission).State = EntityState.Modified;
                }

                var upYardData = await _context.YotYards
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.ContainerInfoId == ws.ContainerInfoId)
                    .SingleOrDefaultAsync();
                if (upYardData != null)
                {
                    upYardData.ContainerNo = ws.ContainerNo;
                    upYardData.StackStatus = "S";
                    upYardData.DeleteFlg = 0;
                    upYardData.LastUpdatedByCd = userName;
                    upYardData.UpdateDt = DateTime.Now;
                    _context.Entry(upYardData).State = EntityState.Modified;
                }
                else
                {
                    var yotYard = new YotYard()
                    {
                        ContainerInfoId = ws.ContainerInfoId,
                        ContainerNo = ws.ContainerNo,
                        ContainerSize = ws.ContainerSize,
                        ContainerType = ws.ContainerType,
                        FreightformCd = ws.FreightformCd,
                        StackStatus = "S",
                        YardBlockId = ws.LocationTo,
                        TerminalCd = ws.TerminalCd,
                        DeleteFlg = 0,
                        LastUpdatedByCd = userName,
                        CreateDt = DateTime.Now,
                        UpdateDt = DateTime.Now
                    };
                    _context.YotYards.Add(yotYard);
                }
            }

            //削除してはダメ
            ////作業予定を消す
            //_context.YotWorkSchedules.Remove(ws);

            await _context.SaveChangesAsync();

            if (IsChangeContainerInfo)
            { //空返却によりContainerInfoが切り替わっている

                //IDのため再取得
                var newMstContainer = await _context.MstContainers
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerNo == ws.ContainerNo)
                .Where(x => x.InventoryStatus == InventoryStatus.VanpoolStockContainer.Code)
                .OrderByDescending(x => x.ContainerInfoId)
                .SingleOrDefaultAsync();

                var upYardData = await _context.YotYards
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.ContainerInfoId == ws.ContainerInfoId)
                    .SingleOrDefaultAsync();
                if (newMstContainer != null && upYardData != null)
                {
                    upYardData.ContainerInfoId = newMstContainer.ContainerInfoId;
                }
                _context.Entry(upYardData).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }

            return new List<string>();
        }

        public async ValueTask<List<string>> RemoveWorkAsync(string userName, int workScheduleId)
        {
            _context = await _factory.CreateDbContextAsync();

            List<string> returnErrors = new();

            //作業予定情報の取得
            var ws = await _context.YotWorkSchedules
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.WorkScheduleId == workScheduleId)
                .SingleOrDefaultAsync();
            if (ws == null)
            {
                // 該当データが無い場合、エラーをセット
                returnErrors.Add("データが見つかりません。(作業予定)");
                return returnErrors;
            }

            //ヤード情報を消す（INのとき）
            //ヤード情報をSにする（OUTのとき）
            if (ws.OperationCd.Substring(1, 1).Equals("I") || ws.OperationCd.Equals("DS"))
            {
                var delYardData = await _context.YotYards
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.ContainerInfoId == ws.ContainerInfoId)
                    .SingleOrDefaultAsync();
                if (delYardData != null)
                {
                    _context.YotYards.Remove(delYardData);
                }
            }
            else
            {
                var upYardData = await _context.YotYards
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.ContainerInfoId == ws.ContainerInfoId)
                    .SingleOrDefaultAsync();
                if (upYardData != null)
                {
                    upYardData.StackStatus = "S";
                    upYardData.DeleteFlg = 0;
                    upYardData.LastUpdatedByCd = userName;
                    upYardData.UpdateDt = DateTime.Now;
                    _context.Entry(upYardData).State = EntityState.Modified;
                }
                else
                {
                    var yotYard = new YotYard()
                    {
                        ContainerInfoId = ws.ContainerInfoId,
                        ContainerNo = ws.ContainerNo,
                        ContainerSize = ws.ContainerSize,
                        ContainerType = ws.ContainerType,
                        FreightformCd = ws.FreightformCd,
                        StackStatus = "S",
                        DeleteFlg = 0,
                        LastUpdatedByCd = userName,
                        CreateDt = DateTime.Now,
                        UpdateDt = DateTime.Now
                    };
                    _context.YotYards.Add(yotYard);
                }
            }

            //作業予定を削除する
            _context.YotWorkSchedules.Remove(ws);

            await _context.SaveChangesAsync();
            return new List<string>();
        }

        public async ValueTask<bool> CreateWorkResultsAsync(string userName, IEnumerable<MS_WEB.Pages.MS182.StatusChangeContainer> containers, string inventoryStatusCode,
                string inYard, string previousTerminalCd, string nextTerminalCd, string returnPreplace, DateTime? workEndDate, decimal? grossWeight)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var container in containers.Select(c => c.MstContainer))
            {
                //まずはコンテナ情報を取得
                var result = await TryGetContainerAsync(container);
                if (!result.sameDataExists)
                    throw new Exception();

                MstContainer cn = result.currentContainer;

                await SaveMstContainerReturnPreplaceAsync(container, inventoryStatusCode, returnPreplace, userName);

                //入港予定取得
                MstPortschedule ps = null;
                if (cn.PortScheduleId > 0)
                {
                    ps = await _context.MstPortschedules
                        .AsNoTracking()
                        .Where(x => x.PortScheduleId == cn.PortScheduleId)
                        .SingleOrDefaultAsync();
                }

                //B/L情報取得
                MstBl bl = cn.Bls.FirstOrDefault();

                //Booking情報取得
                MstBooking booking = null;
                if (cn.BookingId > 0)
                {
                    booking = await _context.MstBookings
                        .AsNoTracking()
                        .Where(x => x.BookingId == cn.BookingId)
                        .SingleOrDefaultAsync();
                }

                var opeCd = InventoryStatus.GetOperationCode(inventoryStatusCode);
                var requestingAgencyCd = "";
                if (InventoryStatus.IsVesselWork(inventoryStatusCode))
                {
                    requestingAgencyCd = "VP";
                }
                else if (InventoryStatus.IsGateWork(inventoryStatusCode))
                {
                    requestingAgencyCd = "GT";
                }
                else
                {
                    requestingAgencyCd = "YP";
                }

                //作業予定の形に仕立てる
                var ws = new YotWorkSchedule()
                {
                    ContainerInfoId = cn.ContainerInfoId,
                    PlacardNo = null,

                    ContainerNo = cn.ContainerNo,
                    ContainerSize = cn.ContainerSize,
                    ContainerType = cn.ContainerType,
                    ContainerHeight = cn.ContainerHeight,
                    GrossWeight = grossWeight,
                    FreightformCd = cn.FreightformCd,
                    RequestingAgencyCd = requestingAgencyCd,
                    OperationCd = opeCd,
                    WorkPriority = "2",
                    LocationFrom = "",
                    LocationTo = inYard,
                    BerthCd = inYard,
                    OperatorCd = cn.OperatorCd,
                    VesselCd = ps?.VesselCd,
                    BlNo = bl?.BlNo,
                    BookingNo = booking?.BookingNo,
                    Pod = cn.Pod,
                    DsVoyageNo = ps?.ImpVoyageNo,
                    LdVoyageNo = ps?.ExpVoyageNo,
                    VehicleIdFrom = "1",
                    VehicleIdTo = "1",
                    SetReeferTemp = cn.SetReeferTemp,
                    WorkEndDt = workEndDate,
                    WorkStateCd = "9",
                    CargohandringIssueClass = "3",
                    InventoryStatusTo = inventoryStatusCode,
                    TerminalCd = inYard,
                    DamageSoundDiv = cn.RankCd?.Length > 0 ? cn.RankCd.Substring(0, 1) : "",
                    DeleteFlg = 0,
                    LastUpdatedByCd = userName,
                    CreateDt = DateTime.Now,
                    UpdateDt = DateTime.Now
                };
                _context.YotWorkSchedules.Add(ws);
                await _context.SaveChangesAsync();

                //作業実績へコピー
                ws = await GetWorkScheduleAsync(container);
                if (ws != null)
                {
                    var wr = new YotWorkResult()
                    {
                        WorkScheduleId = ws.WorkScheduleId,
                        ContainerInfoId = ws.ContainerInfoId,
                        PlacardNo = ws.PlacardNo,

                        ContainerNo = ws.ContainerNo,
                        ContainerSize = ws.ContainerSize,
                        ContainerType = ws.ContainerType,
                        ContainerHeight = ws.ContainerHeight,
                        GrossWeight = ws.GrossWeight,
                        FreightformCd = ws.FreightformCd,
                        RequestingAgencyCd = ws.RequestingAgencyCd,
                        OperationCd = ws.OperationCd,
                        WorkPriority = ws.WorkPriority,
                        LocationFrom = ws.LocationFrom,
                        LocationTo = ws.LocationTo,
                        BerthCd = ws.BerthCd,
                        OperatorCd = ws.OperatorCd,
                        VesselCd = ws.VesselCd,
                        BlNo = ws.BlNo,
                        BookingNo = ws.BookingNo,
                        Pod = ws.Pod,
                        DsVoyageNo = ws.DsVoyageNo,
                        LdVoyageNo = ws.LdVoyageNo,
                        VehicleIdTo = ws.VehicleIdTo,
                        SetReeferTemp = ws.SetReeferTemp,
                        WorkEndDt = ws.WorkEndDt,
                        WorkStateCd = ws.WorkStateCd,
                        CargohandringIssueClass = ws.CargohandringIssueClass,
                        InventoryStatusTo = ws.InventoryStatusTo,
                        TerminalCd = ws.TerminalCd,
                        DamageSoundDiv = ws.DamageSoundDiv,
                        PreviousTerminalCd = previousTerminalCd,
                        NextTerminalCd = nextTerminalCd,
                        DeleteFlg = 0,
                        LastUpdatedByCd = userName,
                        CreateDt = DateTime.Now,
                        UpdateDt = DateTime.Now
                    };

                    _context.YotWorkResults.Add(wr);
                    await _context.SaveChangesAsync();
                }

                if (inventoryStatusCode == InventoryStatus.ImportEmptyGateIn.Code)
                {
                    var shippingCd = await GetParentShippingCdOrDefaultAsync(cn.ShippingCd);

                    MstContainer vanCn = new()
                    {
                        ContainerNo = cn.ContainerNo,
                        ContainerSize = cn.ContainerSize,
                        ContainerType = cn.ContainerType,
                        ContainerHeight = cn.ContainerHeight,
                        GrossWeight = cn.GrossWeight,
                        FreightformCd = "E",
                        CargoWeight = cn.CargoWeight,
                        IsSoc = cn.IsSoc,
                        ImpOrExp = 0,
                        ShippingCd = shippingCd,
                        InventoryStatus = InventoryStatus.VanpoolStockContainer.Code,
                        DeleteFlg = 0,
                        LastUpdatedByCd = userName,
                        CreateDt = DateTime.Now,
                        UpdateDt = DateTime.Now
                    };

                    _context.MstContainers.Add(vanCn);
                    await _context.SaveChangesAsync();

                    //コンテナIDのため再取得
                    vanCn = await GetLatestContainerAsync(vanCn.ContainerNo);

                    //在庫情報を作成するため中身を切り替え
                    cn = vanCn;
                }

                if (OperationCode.IsInYard(opeCd))
                {
                    //在庫作成
                    YotYard yard = new()
                    {
                        YardBlockId = inYard,
                        TerminalCd = inYard,
                        StackStatus = "S",
                        ContainerInfoId = cn.ContainerInfoId,
                        ContainerNo = cn.ContainerNo,
                        ContainerSize = cn.ContainerSize,
                        ContainerType = cn.ContainerType,
                        FreightformCd = cn.FreightformCd,
                        DeleteFlg = 0,
                        LastUpdatedByCd = userName,
                        CreateDt = DateTime.Now,
                        UpdateDt = DateTime.Now
                    };
                    _context.YotYards.Add(yard);
                    await _context.SaveChangesAsync();
                }
                else if (OperationCode.IsOutYard(opeCd))
                {
                    //在庫削除
                    var yards = await GetYardsInYardAsync(cn.ContainerNo);
                    foreach (var yard in yards)
                    {
                        yard.DeleteFlg = 1;
                        _context.Entry(yard).State = EntityState.Modified;
                    }
                    await _context.SaveChangesAsync();
                }
            }

            return true;
        }

        private async ValueTask<(bool sameDataExists, MstContainer? currentContainer)> TryGetContainerAsync(MstContainer container)
        {
            var targetContainer = await _context.MstContainers
                .Include(x => x.Bls)
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .FirstOrDefaultAsync();
            return (targetContainer is not null, targetContainer);
        }

        private async ValueTask<MstContainer> GetLatestContainerAsync(string containerNo)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(x => x.ContainerNo == containerNo)
                .OrderByDescending(x => x.ContainerInfoId)
                .FirstOrDefaultAsync();
        }

        private async ValueTask<List<YotYard>> GetYardsInYardAsync(string containerNo)
        {
            return await _context.YotYards
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0 &&
                x.ContainerNo == containerNo &&
               x.StackStatus == "S")
                .OrderByDescending(x => x.ContainerInfoId)
                .ToListAsync();
        }

        private async ValueTask<YotWorkSchedule> GetWorkScheduleAsync(MstContainer container)
        {
            return await _context.YotWorkSchedules
                .AsNoTracking()
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .OrderByDescending(x => x.WorkScheduleId)
                .FirstOrDefaultAsync();
        }

        private async ValueTask<string> GetParentShippingCdOrDefaultAsync(string shippingCd)
        {
            var shippingGroup = await _context.MsmShippingLineGroups
                .AsNoTracking()
                .Where(x => x.SubShippingLineCode == shippingCd)
                .SingleOrDefaultAsync();

            if (shippingGroup != null)
            {
                return shippingGroup.MainShippingLineCode;
            }
            return shippingCd;
        }

        public async ValueTask UpdateWorkResultsAsync(MstContainer mstContainer, string inventoryStatusCode, string returnPreplace, YotWorkResult yotWorkResult, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            await SaveMstContainerReturnPreplaceAsync(mstContainer, inventoryStatusCode, returnPreplace, userName);
            await SaveTerminalAsync(yotWorkResult, userName);
        }

        private async ValueTask SaveMstContainerReturnPreplaceAsync(MstContainer mstContainer, string inventoryStatusCode, string returnPreplace, string userName)
        {
            //輸入実入りコンテナ「IMRV」「IFDS」「IFGO」「IFGE」の場合のみ,返却先を登録
            if (!InventoryStatus.IsImportFull(inventoryStatusCode) && String.IsNullOrWhiteSpace(returnPreplace))
                return;

            var result = await TryGetContainerAsync(mstContainer);
            if (!result.sameDataExists) throw new Exception();

            await UpdateMstContainerReturnPreplaceAsync(result.currentContainer, mstContainer, returnPreplace, userName);
        }

        private async ValueTask UpdateMstContainerReturnPreplaceAsync(MstContainer currentContainer, MstContainer container, string returnPreplace, string userName)
        {
            currentContainer.ReturnPreplace = returnPreplace;
            currentContainer.LastUpdatedByCd = userName;
            currentContainer.UpdateDt = DateTime.Now;

            _context.Entry(currentContainer).State = EntityState.Modified;
        }

        private async ValueTask SaveTerminalAsync(YotWorkResult yotWorkResult, string userName)
        {
            var result = await TryGetYotWorkResultAsync(yotWorkResult);

            if (result.sameDataExists)
                await UpdateTerminalAsync(result.currentYotWorkResult, yotWorkResult, userName);
            else
                throw new DataNotFoundException();
        }

        private async ValueTask UpdateTerminalAsync(YotWorkResult currentYotWorkResult, YotWorkResult yotWorkResult, string userName)
        {
            currentYotWorkResult.LocationTo = yotWorkResult.LocationTo;
            currentYotWorkResult.BerthCd = yotWorkResult.BerthCd;
            currentYotWorkResult.TerminalCd = yotWorkResult.TerminalCd;
            currentYotWorkResult.PreviousTerminalCd = yotWorkResult.PreviousTerminalCd;
            currentYotWorkResult.NextTerminalCd = yotWorkResult.NextTerminalCd;
            currentYotWorkResult.InventoryStatusTo = yotWorkResult.InventoryStatusTo;
            currentYotWorkResult.LastUpdatedByCd = userName;
            currentYotWorkResult.UpdateDt = DateTime.Now;

            _context.Entry(currentYotWorkResult).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, YotWorkResult? currentYotWorkResult)> TryGetYotWorkResultAsync(YotWorkResult yotWorkResult)
        {
            var targetYotWorkResult = await _context.YotWorkResults.FindAsync(yotWorkResult.OrderId);
            return (targetYotWorkResult is not null, targetYotWorkResult);
        }
    }
}
