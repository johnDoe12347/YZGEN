using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS129;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;

namespace MS_WEB.Services.Transactions
{
    public class GateInWorkCreateTransactionService : IGateInWorkCreateTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public GateInWorkCreateTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask<List<string>> CreateWorkExportInAsync(string userNm, MstContainer container, string toLoc)
        {
            _context = await _factory.CreateDbContextAsync();

            List<string> returnErrors = new();

            //データ取得
            //MST_CONTAINER（必須）
            var cntrInf = await _context.MstContainers
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .SingleOrDefaultAsync();
            if (cntrInf == null)
            {
                // 該当データが無い場合、エラーをセット
                returnErrors.Add("データが見つかりません。(コンテナ情報)");
                return returnErrors;
            }
            //MST_BOOKING（必須）
            var booking = await _context.MstBookings
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.BookingId == container.BookingId)
                .SingleOrDefaultAsync();
            if (booking == null)
            {
                // 該当データが無い場合、エラーをセット
                returnErrors.Add("データが見つかりません。(Booking情報)");
                return returnErrors;
            }
            //空ピックからの実入り搬入
            if (cntrInf.FreightformCd == "E" && booking.FreightformCd == "F")
            {
                cntrInf.FreightformCd = booking.FreightformCd;
            }

            //MSM_VESSELS（必須）
            var vessel = await _context.MsmVessels
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.VesselCd == booking.VesselCd)
                .SingleOrDefaultAsync();
            if (vessel == null)
            {
                // 該当データが無い場合、エラーをセット
                returnErrors.Add("データが見つかりません。(本船マスタ情報)");
                return returnErrors;
            }

            //MSM_CONTAINERS
            var cntrMst = await _context.MsmContainers
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerNo == cntrInf.ContainerNo)
                .SingleOrDefaultAsync();

            //MSM_TERMINALS
            var returnPlace = await _context.MsmTerminals
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.TerminalCd == cntrInf.ReturnPlaceCd)
                .SingleOrDefaultAsync();

            //MSM_OPERATOR
            var operators = await _context.MsmOperators
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();

            //MSM_SHIPPING_LINES
            var shippingLines = await _context.MsmShippingLines
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();


            //ダメージ情報取得（複数レコードの可能性あり）
            //MST_DAMAGE
            var damages = await _context.MstDamages
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == cntrInf.ContainerInfoId)
                .ToListAsync();

            //MSM_COMMON(MS0067)
            var damagePoints = await _context.MsmCommons
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.CommonDiv == "MS0067")
                .ToListAsync();

            //MSM_DAMAGE
            var damageMasters = await _context.MsmDamages
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();

            List<string> damageRemarks = new();
            foreach (var dmg in damages)
            {
                var point = damagePoints.Find(x => x.CommonCd == dmg.DamagePointDtlCd);
                var part = damageMasters.Find(x => x.DamagePartsContentsCd == dmg.DamagePartsCd);
                var content = damageMasters.Find(x => x.DamagePartsContentsCd == dmg.DamageContentsCd);

                damageRemarks.Add(GetEirDamageRemark(
                    point?.Value1,
                    dmg.DamageSplitCd,
                    part?.DamagePartsContentsNmEng,
                    dmg.DamageRepairDiv,
                    dmg.DamageRepairCostDiv,
                    content?.DamagePartsContentsNmEng,
                    dmg.DamageRemark
                    ));
            }

            //LocationToの確定
            var yardBlockId = "";
            if (string.IsNullOrWhiteSpace(toLoc))
            {
                //LocationToの指定が無ければ「AUTO」
                //ロケーション自動
                yardBlockId = "AUTO ";
            }
            else
            {
                //LocationToの指定があるなら5桁右空白埋め
                //ロケーション手動
                if (toLoc.Length < 5)
                    toLoc = toLoc.PadRight(5, char.Parse(" "));
                yardBlockId = toLoc.Substring(0, 5);
            }

            //搬入済みのチェック（在庫）
            //YOT_YARD
            var existStackCntrs = await _context.YotYards
                .AsNoTracking()
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
            if (existStackCntrs.Any())
            {
                // 指定コンテナの在庫データが既にある場合、エラーをセット
                returnErrors.Add("指定コンテナの在庫データが既に存在するため、保存できません。");
                return returnErrors;
            }

            //搬入済みのチェック（作業予定）
            //YOT_WORK_SCHEDULE
            var existWorkSchedules = await _context.YotWorkSchedules
                .AsNoTracking()
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .Where(x => x.OperationCd == "EI")
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
            if (existWorkSchedules.Any())
            {
                // 指定コンテナの作業予定データが既にある場合、エラーをセット
                returnErrors.Add("指指定コンテナの作業予定データが既に存在するため、保存できません。");
                return returnErrors;
            }

            //コンテナマスタ作成(無ければ)
            if (cntrMst == null)
            {
                //Weightの取得
                var tareWeight = 0.0m;
                var maxGrossWeight = 0.0m;

                var commonWeight = await _context.MsmCommonChanges
                    .AsNoTracking()
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.CommonDiv == "ST" &&
                                      x.Value1 == container.ContainerSize &&
                                      x.Value2 == container.ContainerType &&
                                      x.Value3 == container.ContainerHeight)
                    .SingleOrDefaultAsync();

                if (commonWeight != null)
                {
                    decimal.TryParse(commonWeight.Value4, out tareWeight);

                    decimal.TryParse(commonWeight.Value5, out maxGrossWeight);
                }

                //コンテナマスタ作成
                var msmCntr = new MsmContainer()
                {
                    ContainerNo = container.ContainerNo,
                    ContainerSizeCd = container.ContainerSize,
                    ContainerTypeCd = container.ContainerType,
                    ContainerHeightCd = container.ContainerHeight,
                    TareWeight = tareWeight >= 0 ? tareWeight : (decimal?)null,
                    MaxGrossWeight = maxGrossWeight >= 0 ? maxGrossWeight : (decimal?)null,
                    DeleteFlg = 0,
                    CreateDt = DateTime.Now,
                    UpdateDt = DateTime.Now,
                    LastUpdatedByCd = userNm
                };
                _context.Entry(msmCntr).State = EntityState.Added;
            }

            //搬入出許可情報
            //MST_PERMISSION(Insert or Update)
            var permission = await _context.MstPermissions
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .SingleOrDefaultAsync();
            if (permission == null)
            {
                permission = new MstPermission()
                {
                    DeleteFlg = 0,
                    CreateDt = DateTime.Now,
                    ContainerInfoId = container.ContainerInfoId,
                    ContainerNo = container.ContainerNo,
                    GateInDate = DateTime.Now,
                    UpdateDt = DateTime.Now,
                    LastUpdatedByCd = userNm
                };
                _context.Entry(permission).State = EntityState.Added;
            }
            else
            {
                permission.ContainerNo = container.ContainerNo;
                permission.GateInDate = DateTime.Now;
                permission.UpdateDt = DateTime.Now;
                permission.LastUpdatedByCd = userNm;
                _context.Entry(permission).State = EntityState.Modified;
            }

            //YOT_YARD(Insert)
            var yotYard = new YotYard()
            {
                YardBlockId = yardBlockId,
                FreightformCd = container.FreightformCd,
                ContainerInfoId = container.ContainerInfoId,
                ContainerNo = container.ContainerNo,
                ContainerSize = container.ContainerSize,
                ContainerType = container.ContainerType,
                StackStatus = "R",
                DeleteFlg = 0,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = userNm
            };
            _context.Entry(yotYard).State = EntityState.Added;

            //YOT_EIR(Insert)
            var yotEir = new YotEir();
            yotEir.EirNo = await GetEirNo();
            yotEir.InOrOut = "IN";
            yotEir.ContainerState = "EXPORT FULL";
            yotEir.ShippingCd = booking.ShippingCd;
            yotEir.ShippingNmJpn = shippingLines.Find(x => x.ShippingCd == booking.ShippingCd)?.ShippingNmJpn ?? "";
            yotEir.VesselCd = cntrInf.VesselCd;
            yotEir.VesselNmJpn = vessel.VesselNmJpn;
            yotEir.CarrierJp = container.CarrierJp;
            yotEir.MovementPlaceNm = string.Format("〇〇ターミナル（{0}）", operators.Find(x => x.OperatorCd == booking.OperatorCd)?.OperatorNmJpn);
            yotEir.GateInOutDt = DateTime.Now;
            yotEir.ContainerNo = container.ContainerNo;
            yotEir.ContainerType = container.ContainerType;
            yotEir.ContainerSize = container.ContainerSize;
            yotEir.ContainerHeight = container.ContainerHeight;
            yotEir.GrossWeight = container.GrossWeight;
            yotEir.Seal1 = container.Seal1;
            yotEir.Seal2 = container.Seal2;
            yotEir.Seal3 = container.Seal3;
            yotEir.Reseal1 = container.Reseal1;
            yotEir.Reseal2 = container.Reseal2;
            yotEir.Reseal3 = container.Reseal3;
            yotEir.ImoNo = vessel.ImoNo;
            yotEir.SetReeferTemp = cntrInf.SetReeferTemp;
            yotEir.VesselCd = cntrInf.VesselCd;
            yotEir.VoyageNo = cntrInf.VoyageNo;
            yotEir.BookingNo = booking.BookingNo;
            yotEir.ConsigneeNm = booking.ConsigneeNm;
            yotEir.Por = booking.Por;
            yotEir.Pol = booking.Pol;
            yotEir.Pod = booking.Pod;
            yotEir.FinalDestinationCd = booking.FinalDestinationCd;
            yotEir.TransportationDestination = cntrInf.Movement;
            yotEir.ReturnPreplace = returnPlace?.TerminalNmJpn ?? "";
            yotEir.RemarksGate = container.Remarks;
            yotEir.RemarksDamage01 = damageRemarks.Count > 0 ? damageRemarks[0] : "";
            yotEir.RemarksDamage02 = damageRemarks.Count > 1 ? damageRemarks[1] : "";
            yotEir.RemarksDamage03 = damageRemarks.Count > 2 ? damageRemarks[2] : "";
            yotEir.RemarksDamage04 = damageRemarks.Count > 3 ? damageRemarks[3] : "";
            yotEir.RemarksDamage05 = damageRemarks.Count > 4 ? damageRemarks[4] : "";
            yotEir.RemarksDamage06 = damageRemarks.Count > 5 ? damageRemarks[5] : "";
            yotEir.RemarksDamage07 = damageRemarks.Count > 6 ? damageRemarks[6] : "";
            yotEir.RemarksDamage08 = damageRemarks.Count > 7 ? damageRemarks[7] : "";
            yotEir.RemarksDamage09 = damageRemarks.Count > 8 ? damageRemarks[8] : "";
            yotEir.RemarksDamage10 = damageRemarks.Count > 9 ? damageRemarks[9] : "";
            yotEir.BerthCd = " ";
            yotEir.YardLocation = yotYard.YardBlockId;
            yotEir.DeleteFlg = 0;
            yotEir.CreateDt = DateTime.Now;
            yotEir.UpdateDt = DateTime.Now;
            yotEir.LastUpdatedByCd = userNm;
            _context.Entry(yotEir).State = EntityState.Added;

            //MST_CONTAINER(Update)
            cntrInf.ContainerNo = container.ContainerNo;
            cntrInf.CarrierJp = container.CarrierJp;
            cntrInf.GrossWeight = container.GrossWeight;
            cntrInf.OverLengthAfter = container.OverLengthAfter;
            cntrInf.OverLengthFront = container.OverLengthFront;
            cntrInf.OverTop = container.OverTop;
            cntrInf.OverWideLeft = container.OverWideLeft;
            cntrInf.OverWideRight = container.OverWideRight;
            cntrInf.DangerImdg1 = container.DangerImdg1;
            cntrInf.DangerImdg2 = container.DangerImdg2;
            cntrInf.DangerImdg3 = container.DangerImdg3;
            cntrInf.DangerImdg4 = container.DangerImdg4;
            cntrInf.DangerImdg5 = container.DangerImdg5;
            cntrInf.DangerUn1 = container.DangerUn1;
            cntrInf.DangerUn2 = container.DangerUn2;
            cntrInf.DangerUn3 = container.DangerUn3;
            cntrInf.DangerUn4 = container.DangerUn4;
            cntrInf.DangerUn5 = container.DangerUn5;
            cntrInf.Seal1 = container.Seal1;
            cntrInf.Seal2 = container.Seal2;
            cntrInf.Seal3 = container.Seal3;
            cntrInf.Reseal1 = container.Reseal1;
            cntrInf.Reseal2 = container.Reseal2;
            cntrInf.Reseal3 = container.Reseal3;
            cntrInf.VentilatorOpeningDiv = container.VentilatorOpeningDiv;
            cntrInf.AmountOfVentilation = container.AmountOfVentilation;
            cntrInf.VentOpenRate = container.VentOpenRate;
            cntrInf.GateRemark = container.GateRemark;
            cntrInf.LastUpdatedByCd = userNm;
            cntrInf.UpdateDt = DateTime.Now;
            _context.Entry(cntrInf).State = EntityState.Modified;

            //YOT_WORK_SCHEDULE(Insert)
            var yotWorkSchedule = new YotWorkSchedule()
            {
                ContainerInfoId = container.ContainerInfoId,
                EirNo = yotEir.EirNo,
                ContainerNo = container.ContainerNo,
                ContainerSize = container.ContainerSize,
                ContainerType = container.ContainerType,
                ContainerHeight = container.ContainerHeight,
                GrossWeight = container.GrossWeight,
                FreightformCd = container.FreightformCd,
                //WORK_START_DT = " ",
                //WORK_END_DT = " ",
                RequestingAgencyCd = "GT",
                OperationCd = "EI",
                WorkPriority = "3",
                LocationFrom = " ",
                LocationTo = yotYard.YardBlockId,
                //CHASSIS_ALLOCATE_CD = " ",
                BerthCd = " ",
                //TERMINAL_OPERATOR_ID = 0,(DB不要)
                VesselCd = container.VesselCd,
                BookingNo = booking.BookingNo,
                //////BL_NO = selectData.BL_NO,
                Pod = booking.Pod,
                DsVoyageNo = " ",
                LdVoyageNo = cntrInf.VoyageNo,
                //VEHICLE_ID_FROM = " ",
                //VEHICLE_ID_TO = " ",
                SetReeferTemp = cntrInf.SetReeferTemp,
                //POWERSUPPLY_FROM_SW = selectData.REF_FLG,
                PowersupplyToSw = cntrInf.RefFlg,
                //OVERTIME_SW = " ",
                //WASH_IN_FLG = 0,
                //VEGETABLE_INSPECTION_FLG = 0,
                //FF_CONTAINRE_NO = " ",
                //REPAIR_FLG = 0,
                WorkStateCd = "1",
                InventoryStatusFrom = cntrInf.InventoryStatus,
                InventoryStatusTo = InventoryStatus.GetStatusGateInWorkEnd("EI", container.FreightformCd),
                TerminalCd = yardBlockId,
                DamageSoundDiv = damages.Count == 0 ? "S" : "D",
                DeleteFlg = 0,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = userNm
            };
            _context.Entry(yotWorkSchedule).State = EntityState.Added;


            await _context.SaveChangesAsync();
            return new List<string>();
        }

        public async ValueTask<List<string>> CreateWorkEmptyVanInAsync(string userNm, MstContainer container, string toLoc)
        {
            _context = await _factory.CreateDbContextAsync();

            List<string> returnErrors = new();

            //データ取得
            //MST_CONTAINER（必須）
            var cntrInf = await _context.MstContainers
                .Include(x => x.Bls)
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .SingleOrDefaultAsync();
            if (cntrInf == null)
            {
                // 該当データが無い場合、エラーをセット
                returnErrors.Add("データが見つかりません。(コンテナ情報)");
                return returnErrors;
            }

            ////MST_BL（必須）
            //var bl = await _context.MstBls
            //    .AsNoTracking()
            //    .Where(x => x.DeleteFlg == 0)
            //    .Where(x => x.BlId == container.BlId)
            //    .SingleOrDefaultAsync();
            //if (bl == null)
            //{
            //    // 該当データが無い場合、エラーをセット
            //    returnErrors.Add("データが見つかりません。(Booking情報)");
            //    return returnErrors;
            //}
            if (cntrInf.Bls.Count == 0)
            {
                // 該当データが無い場合、エラーをセット
                returnErrors.Add("データが見つかりません。(Booking情報)");
                return returnErrors;
            }
            var bl = cntrInf.Bls.FirstOrDefault();

            //MSM_CONTAINERS
            var cntrMst = await _context.MsmContainers
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerNo == cntrInf.ContainerNo)
                .SingleOrDefaultAsync();

            //MSM_VESSELS
            var vessel = await _context.MsmVessels
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.VesselCd == cntrInf.VesselCd)
                .SingleOrDefaultAsync();

            //MSM_TERMINALS
            var returnPlace = await _context.MsmTerminals
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.TerminalCd == cntrInf.ReturnPlaceCd)
                .SingleOrDefaultAsync();

            //MSM_OPERATOR
            var operators = await _context.MsmOperators
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();

            //MSM_SHIPPING_LINES
            var shippingLines = await _context.MsmShippingLines
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();

            //ダメージ情報取得（複数レコードの可能性あり）
            //MST_DAMAGE
            var damages = await _context.MstDamages
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == cntrInf.ContainerInfoId)
                .ToListAsync();

            //MSM_COMMON(MS0067)
            var damagePoints = await _context.MsmCommons
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.CommonDiv == "MS0067")
                .ToListAsync();

            //MSM_DAMAGE
            var damageMasters = await _context.MsmDamages
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();

            List<string> damageRemarks = new();
            foreach (var dmg in damages)
            {
                var point = damagePoints.Find(x => x.CommonCd == dmg.DamagePointDtlCd);
                var part = damageMasters.Find(x => x.DamagePartsContentsCd == dmg.DamagePartsCd);
                var content = damageMasters.Find(x => x.DamagePartsContentsCd == dmg.DamageContentsCd);

                damageRemarks.Add(GetEirDamageRemark(
                    point?.Value1,
                    dmg.DamageSplitCd,
                    part?.DamagePartsContentsNmEng,
                    dmg.DamageRepairDiv,
                    dmg.DamageRepairCostDiv,
                    content?.DamagePartsContentsNmEng,
                    dmg.DamageRemark
                    ));
            }

            //LocationToの確定
            var yardBlockId = "";
            if (string.IsNullOrWhiteSpace(toLoc))
            {
                //LocationToの指定が無ければ「AUTO」
                //ロケーション自動
                yardBlockId = "AUTO ";
            }
            else
            {
                //LocationToの指定があるなら5桁右空白埋め
                //ロケーション手動
                if (toLoc.Length < 5)
                    toLoc = toLoc.PadRight(5, char.Parse(" "));
                yardBlockId = toLoc.Substring(0, 5);
            }

            //搬入済みのチェック（在庫）
            //YOT_YARD
            var existStackCntrs = await _context.YotYards
                .AsNoTracking()
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
            if (existStackCntrs.Any())
            {
                // 指定コンテナの在庫データが既にある場合、エラーをセット
                returnErrors.Add("指定コンテナの在庫データが既に存在するため、保存できません。");
                return returnErrors;
            }

            //搬入済みのチェック（作業予定）
            //YOT_WORK_SCHEDULE
            var existWorkSchedules = await _context.YotWorkSchedules
                .AsNoTracking()
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .Where(x => x.OperationCd == "VI")
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
            if (existWorkSchedules.Any())
            {
                // 指定コンテナの作業予定データが既にある場合、エラーをセット
                returnErrors.Add("指指定コンテナの作業予定データが既に存在するため、保存できません。");
                return returnErrors;
            }

            //コンテナマスタ作成(無ければ)
            if (cntrMst == null)
            {
                //Weightの取得
                var tareWeight = 0.0m;
                var maxGrossWeight = 0.0m;

                var commonWeight = await _context.MsmCommonChanges
                    .AsNoTracking()
                    .Where(x => x.DeleteFlg == 0)
                    .Where(x => x.CommonDiv == "ST" &&
                                      x.Value1 == container.ContainerSize &&
                                      x.Value2 == container.ContainerType &&
                                      x.Value3 == container.ContainerHeight)
                    .SingleOrDefaultAsync();

                if (commonWeight != null)
                {
                    decimal.TryParse(commonWeight.Value4, out tareWeight);

                    decimal.TryParse(commonWeight.Value5, out maxGrossWeight);
                }

                //コンテナマスタ作成
                var msmCntr = new MsmContainer()
                {
                    ContainerNo = container.ContainerNo,
                    ContainerSizeCd = container.ContainerSize,
                    ContainerTypeCd = container.ContainerType,
                    ContainerHeightCd = container.ContainerHeight,
                    TareWeight = tareWeight >= 0 ? tareWeight : (decimal?)null,
                    MaxGrossWeight = maxGrossWeight >= 0 ? maxGrossWeight : (decimal?)null,
                    DeleteFlg = 0,
                    CreateDt = DateTime.Now,
                    UpdateDt = DateTime.Now,
                    LastUpdatedByCd = userNm
                };
                _context.Entry(msmCntr).State = EntityState.Added;
            }

            //搬入出許可情報
            //MST_PERMISSION(Insert or Update)
            var permission = await _context.MstPermissions
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .SingleOrDefaultAsync();
            if (permission == null)
            {
                permission = new MstPermission()
                {
                    DeleteFlg = 0,
                    CreateDt = DateTime.Now,
                    ContainerInfoId = container.ContainerInfoId,
                    ContainerNo = container.ContainerNo,
                    GateInDate = DateTime.Now,
                    UpdateDt = DateTime.Now,
                    LastUpdatedByCd = userNm
                };
                _context.Entry(permission).State = EntityState.Added;
            }
            else
            {
                permission.ContainerNo = container.ContainerNo;
                permission.GateInDate = DateTime.Now;
                permission.UpdateDt = DateTime.Now;
                permission.LastUpdatedByCd = userNm;
                _context.Entry(permission).State = EntityState.Modified;
            }

            //YOT_YARD(Insert)
            var yotYard = new YotYard()
            {
                YardBlockId = yardBlockId,
                FreightformCd = "E",
                ContainerInfoId = container.ContainerInfoId,
                ContainerNo = container.ContainerNo,
                ContainerSize = container.ContainerSize,
                ContainerType = container.ContainerType,
                StackStatus = "R",
                DeleteFlg = 0,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = userNm
            };
            _context.Entry(yotYard).State = EntityState.Added;

            //YOT_EIR(Insert)
            var yotEir = new YotEir();
            yotEir.EirNo = await GetEirNo();
            yotEir.InOrOut = "IN";
            yotEir.ContainerState = "EMPTY";
            yotEir.ShippingCd = bl.ShippingCd;
            yotEir.ShippingNmJpn = shippingLines.Find(x => x.ShippingCd == bl.ShippingCd)?.ShippingNmJpn ?? "";
            yotEir.VesselCd = cntrInf.VesselCd;
            yotEir.VesselNmJpn = vessel.VesselNmJpn;
            yotEir.CarrierJp = container.CarrierJp;
            yotEir.MovementPlaceNm = string.Format("〇〇ターミナル（{0}）", operators.Find(x => x.OperatorCd == bl.OperatorCd)?.OperatorNmJpn);
            yotEir.GateInOutDt = DateTime.Now;
            yotEir.ContainerNo = container.ContainerNo;
            yotEir.ContainerType = container.ContainerType;
            yotEir.ContainerSize = container.ContainerSize;
            yotEir.ContainerHeight = container.ContainerHeight;
            //yotEir.GrossWeight = container.GrossWeight;
            yotEir.Seal1 = container.Seal1;
            yotEir.Seal2 = container.Seal2;
            yotEir.Seal3 = container.Seal3;
            //yotEir.Reseal1 = container.Reseal1;
            //yotEir.Reseal2 = container.Reseal2;
            //yotEir.Reseal3 = container.Reseal3;
            yotEir.ImoNo = vessel.ImoNo;
            yotEir.SetReeferTemp = cntrInf.SetReeferTemp;
            yotEir.VesselCd = cntrInf.VesselCd;
            yotEir.VoyageNo = cntrInf.VoyageNo;
            yotEir.BlNo = bl.BlNo;
            yotEir.ConsigneeNm = bl.ConsigneeNm;
            yotEir.Por = bl.Por;
            yotEir.Pol = bl.Pol;
            yotEir.Pod = bl.Pod;
            yotEir.FinalDestinationCd = bl.FinalDestinationCd;
            yotEir.TransportationDestination = cntrInf.TransportationDestination;
            yotEir.ReturnPreplace = returnPlace?.TerminalNmJpn ?? "";
            yotEir.RemarksGate = container.Remarks;
            yotEir.RemarksDamage01 = damageRemarks.Count > 0 ? damageRemarks[0] : "";
            yotEir.RemarksDamage02 = damageRemarks.Count > 1 ? damageRemarks[1] : "";
            yotEir.RemarksDamage03 = damageRemarks.Count > 2 ? damageRemarks[2] : "";
            yotEir.RemarksDamage04 = damageRemarks.Count > 3 ? damageRemarks[3] : "";
            yotEir.RemarksDamage05 = damageRemarks.Count > 4 ? damageRemarks[4] : "";
            yotEir.RemarksDamage06 = damageRemarks.Count > 5 ? damageRemarks[5] : "";
            yotEir.RemarksDamage07 = damageRemarks.Count > 6 ? damageRemarks[6] : "";
            yotEir.RemarksDamage08 = damageRemarks.Count > 7 ? damageRemarks[7] : "";
            yotEir.RemarksDamage09 = damageRemarks.Count > 8 ? damageRemarks[8] : "";
            yotEir.RemarksDamage10 = damageRemarks.Count > 9 ? damageRemarks[9] : "";
            yotEir.BerthCd = " ";
            yotEir.YardLocation = yotYard.YardBlockId;
            yotEir.UserNm = userNm;
            yotEir.DeleteFlg = 0;
            yotEir.CreateDt = DateTime.Now;
            yotEir.UpdateDt = DateTime.Now;
            yotEir.LastUpdatedByCd = userNm;
            _context.Entry(yotEir).State = EntityState.Added;

            //MST_CONTAINER(Update)
            cntrInf.ContainerNo = container.ContainerNo;
            cntrInf.CarrierJp = container.CarrierJp;
            cntrInf.GrossWeight = container.GrossWeight;
            cntrInf.OverLengthAfter = container.OverLengthAfter;
            cntrInf.OverLengthFront = container.OverLengthFront;
            cntrInf.OverTop = container.OverTop;
            cntrInf.OverWideLeft = container.OverWideLeft;
            cntrInf.OverWideRight = container.OverWideRight;
            cntrInf.DangerImdg1 = container.DangerImdg1;
            cntrInf.DangerImdg2 = container.DangerImdg2;
            cntrInf.DangerImdg3 = container.DangerImdg3;
            cntrInf.DangerImdg4 = container.DangerImdg4;
            cntrInf.DangerImdg5 = container.DangerImdg5;
            cntrInf.DangerUn1 = container.DangerUn1;
            cntrInf.DangerUn2 = container.DangerUn2;
            cntrInf.DangerUn3 = container.DangerUn3;
            cntrInf.DangerUn4 = container.DangerUn4;
            cntrInf.DangerUn5 = container.DangerUn5;
            cntrInf.Seal1 = container.Seal1;
            cntrInf.Seal2 = container.Seal2;
            cntrInf.Seal3 = container.Seal3;
            cntrInf.Reseal1 = container.Reseal1;
            cntrInf.Reseal2 = container.Reseal2;
            cntrInf.Reseal3 = container.Reseal3;
            cntrInf.VentilatorOpeningDiv = container.VentilatorOpeningDiv;
            cntrInf.AmountOfVentilation = container.AmountOfVentilation;
            cntrInf.VentOpenRate = container.VentOpenRate;
            cntrInf.GateRemark = container.GateRemark;
            cntrInf.LastUpdatedByCd = userNm;
            cntrInf.UpdateDt = DateTime.Now;
            _context.Entry(cntrInf).State = EntityState.Modified;

            //YOT_WORK_SCHEDULE(Insert)
            var yotWorkSchedule = new YotWorkSchedule()
            {
                ContainerInfoId = container.ContainerInfoId,
                EirNo = yotEir.EirNo,
                ContainerNo = container.ContainerNo,
                ContainerSize = container.ContainerSize,
                ContainerType = container.ContainerType,
                ContainerHeight = container.ContainerHeight,
                //GrossWeight = container.GrossWeight,
                FreightformCd = "E",
                //WORK_START_DT = " ",
                //WORK_END_DT = " ",
                RequestingAgencyCd = "GT",
                OperationCd = "VI",
                WorkPriority = "3",
                LocationFrom = " ",
                LocationTo = yotYard.YardBlockId,
                //CHASSIS_ALLOCATE_CD = " ",
                BerthCd = " ",
                //TERMINAL_OPERATOR_ID = 0,(DB不要)
                VesselCd = container.VesselCd,
                //BookingNo = Booking.BookingNo,
                BlNo = bl.BlNo,
                Pod = bl.Pod,
                DsVoyageNo = cntrInf.VoyageNo,
                LdVoyageNo = " ",
                //VEHICLE_ID_FROM = " ",
                //VEHICLE_ID_TO = " ",
                SetReeferTemp = cntrInf.SetReeferTemp,
                //POWERSUPPLY_FROM_SW = selectData.REF_FLG,
                PowersupplyToSw = cntrInf.RefFlg,
                //OVERTIME_SW = " ",
                //WASH_IN_FLG = 0,
                //VEGETABLE_INSPECTION_FLG = 0,
                //FF_CONTAINRE_NO = " ",
                //REPAIR_FLG = 0,
                WorkStateCd = "1",
                InventoryStatusFrom = cntrInf.InventoryStatus,
                InventoryStatusTo = InventoryStatus.GetStatusGateInWorkEnd("VI", container.FreightformCd),
                TerminalCd = yardBlockId,
                DamageSoundDiv = damages.Count == 0 ? "S" : "D",
                DeleteFlg = 0,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = userNm
            };
            _context.Entry(yotWorkSchedule).State = EntityState.Added;

            await _context.SaveChangesAsync();
            return new List<string>();
        }

        protected async ValueTask<string> GetEirNo()
        {
            var now = DateTime.Now;
            var eirDate = $"{now:yyyyMMdd}";

            var eir = await _context.YotEirs
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.EirNo.Substring(0, 8) == eirDate)
                .OrderByDescending(x => x.EirNo)
                .FirstOrDefaultAsync();

            var eirNo = "";

            if (eir == null)
            {
                eirNo = eirDate + "0001";
            }
            else
            {
                var seq = int.Parse(eir.EirNo.Substring(8, 4));
                seq++;
                eirNo = eirDate + seq.ToString("0000");
            }
            return eirNo;
        }

        /// <summary>
        /// EIRに表示するダメージ情報の整形
        /// </summary>
        /// <param name="posNm">場所名称</param>
        /// <param name="splitCd">分割コード</param>
        /// <param name="partNm">詳細箇所名称</param>
        /// <param name="repairDiv">修理区分</param>
        /// <param name="typeNm">内容名称</param>
        /// <param name="remark">ダメージリマーク</param>
        /// <returns></returns>
        protected string GetEirDamageRemark(string posNm, string splitCd, string partNm,
            int? repairDiv, int? repairCost, string typeNm, string remark)
        {
            posNm = posNm != null ? posNm.PadRight(10) : "".PadRight(10);
            splitCd = splitCd != null ? splitCd.PadRight(2) : "".PadRight(2);
            partNm = partNm != null ? partNm.PadRight(35) : "".PadRight(35);
            var repairMark = repairDiv == null ? new string(char.Parse(" "), 3) :
                repairDiv == 0 ? new string(char.Parse(" "), 3) :   //なし
                repairDiv == 1 ? "X  " :                            //仮修理した(X)
                repairDiv == 2 ? "XN " :                            //仮修理してあった(XN)
                repairDiv == 3 ? "XXN" :                            //仮修理したが更に仮修理した(XXN)
                new string(char.Parse(" "), 3);
            var repairCostMark = repairCost == null ? "　" :
                repairDiv == 0 ? "　" :
                repairDiv == 1 ? "荷" :
                repairDiv == 2 ? "船" :
                repairDiv == 3 ? "港" :
                new string(char.Parse(" "), 2);
            typeNm = typeNm != null ? typeNm.PadRight(25) : "".PadRight(25);
            remark = remark != null ? remark.PadRight(100) : "".PadRight(100);

            //EIRの出力フォーマットは要調査
            return string.Format("{0}({1}) {2} {3}{4} {5}\r\n{6}",
                posNm.Substring(0, 10),
                splitCd.Substring(0, 2),
                partNm.Substring(0, 35),
                repairMark.Substring(0, 3),
                repairCostMark.Substring(0, 1),
                typeNm.Substring(0, 25),
                remark.Substring(0, 100));
        }

        public async ValueTask CreateWorkInForwardingAsync(SelectForwardingContainer selectForwardingContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var mstContainer = await FetchByContainerInfoIdAsync(selectForwardingContainer.ContainerInfoId);
            var mstForwarding = await FetchByForwardingIdAsync(Convert.ToInt32(mstContainer.ForwardingId));
            var msmContainer = await FetchByContainerNoAsync(mstContainer.ContainerNo);
            var msmOperator = await FetchByOperatorCdAsync(mstForwarding.OperatorCd);
            var msmVessles = await FetchByVesselCdAysnc(mstForwarding.VesselCd);
            var msmShippingLines = await FetchByShippingCdAsync(mstForwarding.ShippingCd);

            if (mstContainer == null)
                throw new InvalidOperationException("データが見つかりません。(コンテナ情報)");

            if (mstForwarding == null)
                throw new InvalidOperationException("データが見つかりません。(回送情報)");

            if (msmOperator == null)
                msmOperator = new MsmOperator();

            if (msmVessles == null)
                msmVessles = new MsmVessel();

            if (msmShippingLines == null)
                msmShippingLines = new MsmShippingLine();

            var damageRemark = new string[10] { "", "", "", "", "", "", "", "", "", "" };

            var mstDamageList = await FetchDamageByContainerInfoIdAsync(Convert.ToInt32(selectForwardingContainer.ContainerInfoId));
            var index = 0;

            foreach (var mstDamage in mstDamageList)
            {
                if (index >= 9)
                    break;

                var msmCommon = await FetchByDamagePointDtlCdAsync(mstDamage.DamagePointDtlCd);
                var msmDamagePart = await FetchByDamagePartsCdAsync(mstDamage.DamagePartsCd);
                var msmDamageType = await FetchByDamageContentsCdAsync(mstDamage.DamageContentsCd);

                damageRemark[index] = GetEirDamageRemark(
                    msmCommon.Value1,
                    mstDamage.DamageSplitCd,
                    msmDamagePart.DamagePartsContentsNmEng,
                    mstDamage.DamageRepairDiv,
                    mstDamage.DamageRepairCostDiv,
                    mstDamage.DamageContentsCd,
                    mstDamage.DamageRemark);

                index = index + 1;
            }

            //LocationToの確定
            var yardBlockId = "";
            if (string.IsNullOrWhiteSpace(selectForwardingContainer.YardLocation))
            {
                //ロケーション自動
                yardBlockId = "AUTO ";
            }
            else
            {
                //ロケーション手動
                if (selectForwardingContainer.YardLocation.Length < 5)
                    selectForwardingContainer.YardLocation = selectForwardingContainer.YardLocation.PadRight(5, char.Parse(" "));
                yardBlockId = selectForwardingContainer.YardLocation.Substring(0, 5);
            }

            var yotYard = await FetchYotYardByContainerInfoIdAsync(Convert.ToInt32(selectForwardingContainer.ContainerInfoId));
            if (yotYard != null)
                throw new InvalidOperationException("指定コンテナの在庫データが既に存在する");

            var operationCd = "PI";
            var yotWorkSchedule = await FetchByContainerInfoIdAndOperationCdAsync(Convert.ToInt32(selectForwardingContainer.ContainerInfoId), operationCd);
            if (yotWorkSchedule != null)
                throw new InvalidOperationException("指定コンテナの作業予定データが既に存在する");

            var mstPermissionToUpdate = await FetchPermissionByContainerInfoIdAsync(Convert.ToInt32(selectForwardingContainer.ContainerInfoId));

            if (mstPermissionToUpdate == null)
            {
                var mstPermissionToSave = new MstPermission();
                mstPermissionToSave.ContainerInfoId = Convert.ToInt32(selectForwardingContainer.ContainerInfoId);
                mstPermissionToSave.ContainerNo = selectForwardingContainer.ContainerNo;
                mstPermissionToSave.DeleteFlg = 0;
                mstPermissionToSave.CreateDt = DateTime.Now;
                mstPermissionToSave.GateInDate = DateTime.Now;
                mstPermissionToSave.LastUpdatedByCd = selectForwardingContainer.LastUpdatedByCd;
                _context.Entry(mstPermissionToSave).State = EntityState.Added;
            }
            else
            {
                mstPermissionToUpdate.GateInDate = DateTime.Now;
                mstPermissionToUpdate.UpdateDt = DateTime.Now;
                mstPermissionToUpdate.LastUpdatedByCd = selectForwardingContainer.LastUpdatedByCd;
                _context.Entry(mstPermissionToUpdate).State = EntityState.Modified;
            }

            //Weightの取得
            var tareWeight = 0.0m;
            var maxGrossWeight = 0.0m;
            var commonDiv = "ST";
            await GetContainerBaseWeight(commonDiv, selectForwardingContainer.ContainerSize, selectForwardingContainer.ContainerType, selectForwardingContainer.ContainerHeight,
                tareWeight, maxGrossWeight);

            if (msmContainer == null)
            {
                var msmCntr = new MsmContainer()
                {
                    ContainerNo = selectForwardingContainer.ContainerNo,
                    ContainerSizeCd = selectForwardingContainer.ContainerSize,
                    ContainerTypeCd = selectForwardingContainer.ContainerType,
                    ContainerHeightCd = selectForwardingContainer.ContainerHeight,
                    TareWeight = tareWeight >= 0 ? tareWeight : (decimal?)null,
                    MaxGrossWeight = maxGrossWeight >= 0 ? maxGrossWeight : (decimal?)null,
                    LastUpdatedByCd = selectForwardingContainer.LastUpdatedByCd,
                    DeleteFlg = 0,
                    CreateDt = DateTime.Now,
                    UpdateDt = DateTime.Now,
                };
                _context.Entry(msmCntr).State = EntityState.Added;
            }

            var newYotYard = new YotYard()
            {
                YardBlockId = yardBlockId,
                FreightformCd = "E",
                ContainerInfoId = selectForwardingContainer.ContainerInfoId,
                ContainerNo = selectForwardingContainer.ContainerNo,
                ContainerSize = selectForwardingContainer.ContainerSize,
                ContainerType = selectForwardingContainer.ContainerType,
                StackStatus = "R",
                LastUpdatedByCd = selectForwardingContainer.LastUpdatedByCd,
                DeleteFlg = 0,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
            };
            _context.Entry(newYotYard).State = EntityState.Added;

            var yotEir = new YotEir();
            yotEir.EirNo = await GetEirNo();
            yotEir.InOrOut = "IN";
            yotEir.ContainerState = "POSITIONING";
            yotEir.ShippingCd = mstForwarding.ShippingCd;
            yotEir.ShippingNmJpn = msmShippingLines.ShippingNmJpn;
            yotEir.VesselCd = mstContainer.VesselCd;
            yotEir.VesselNmJpn = msmVessles.VesselNmJpn;
            yotEir.VoyageNo = mstContainer.VoyageNo;
            yotEir.CarrierJp = selectForwardingContainer.CarrierJp;
            yotEir.MovementPlaceNm = string.Format("〇〇ターミナル（{0}）", msmOperator == null ? "" : msmOperator.OperatorNmJpn);
            yotEir.GateInOutDt = DateTime.Now;
            yotEir.ContainerNo = selectForwardingContainer.ContainerNo;
            yotEir.ContainerType = selectForwardingContainer.ContainerType;
            yotEir.ContainerSize = selectForwardingContainer.ContainerSize;
            yotEir.ContainerHeight = selectForwardingContainer.ContainerHeight;
            yotEir.GrossWeight = null;
            yotEir.ImoNo = msmVessles.ImoNo;
            yotEir.RemarksGate = selectForwardingContainer.GateRemark;
            yotEir.RemarksDamage01 = damageRemark[0];
            yotEir.RemarksDamage02 = damageRemark[1];
            yotEir.RemarksDamage03 = damageRemark[2];
            yotEir.RemarksDamage04 = damageRemark[3];
            yotEir.RemarksDamage05 = damageRemark[4];
            yotEir.RemarksDamage06 = damageRemark[5];
            yotEir.RemarksDamage07 = damageRemark[6];
            yotEir.RemarksDamage08 = damageRemark[7];
            yotEir.RemarksDamage09 = damageRemark[8];
            yotEir.RemarksDamage10 = damageRemark[9];
            yotEir.BerthCd = " ";
            yotEir.YardLocation = newYotYard.YardBlockId;
            yotEir.UserNm = selectForwardingContainer.UserNm;
            yotEir.DeleteFlg = 0;
            yotEir.CreateDt = DateTime.Now;
            yotEir.UpdateDt = DateTime.Now;
            yotEir.LastUpdatedByCd = selectForwardingContainer.LastUpdatedByCd;
            _context.Entry(yotEir).State = EntityState.Added;

            if (mstContainer != null)
            {
                mstContainer.ContainerInfoId = Convert.ToInt32(selectForwardingContainer.ContainerInfoId);
                mstContainer.ContainerNo = selectForwardingContainer.ContainerNo;
                mstContainer.CarrierJp = selectForwardingContainer.CarrierJp;
                mstContainer.OverLengthAfter = selectForwardingContainer.OverLengthAfter;
                mstContainer.OverLengthFront = selectForwardingContainer.OverLengthFront;
                mstContainer.OverTop = selectForwardingContainer.OverTop;
                mstContainer.OverWideLeft = selectForwardingContainer.OverWideLeft;
                mstContainer.OverWideRight = selectForwardingContainer.OverWideRight;
                mstContainer.GateRemark = selectForwardingContainer.GateRemark;
                mstContainer.UpdateDt = DateTime.Now;
                mstContainer.LastUpdatedByCd = selectForwardingContainer.LastUpdatedByCd;
                mstContainer.DeleteFlg = 0;
                _context.Entry(mstContainer).State = EntityState.Modified;
            }

            var newYotWorkSchedule = new YotWorkSchedule()
            {
                ContainerInfoId = selectForwardingContainer.ContainerInfoId,
                EirNo = yotEir.EirNo,
                ContainerNo = selectForwardingContainer.ContainerNo,
                ContainerSize = selectForwardingContainer.ContainerSize,
                ContainerType = selectForwardingContainer.ContainerType,
                ContainerHeight = selectForwardingContainer.ContainerHeight,
                FreightformCd = "E",
                RequestingAgencyCd = "GT",
                OperationCd = "PI",
                WorkPriority = "3",
                LocationFrom = " ",
                LocationTo = newYotYard.YardBlockId,
                BerthCd = " ",
                VesselCd = mstContainer.VesselCd,
                DsVoyageNo = " ",
                LdVoyageNo = " ",
                SetReeferTemp = mstContainer.SetReeferTemp,
                PowersupplyToSw = mstContainer.RefFlg,
                WorkStateCd = "1",
                InventoryStatusFrom = mstContainer.InventoryStatus,
                InventoryStatusTo = InventoryStatus.GetStatusGateInWorkEnd("PI", mstContainer.FreightformCd),
                TerminalCd = yardBlockId,
                DamageSoundDiv = mstDamageList.Count == 0 ? "S" : "D",
                DeleteFlg = 0,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = selectForwardingContainer.LastUpdatedByCd
            };
            _context.Entry(newYotWorkSchedule).State = EntityState.Added;

            await _context.SaveChangesAsync();
        }

        private async ValueTask GetContainerBaseWeight(string commonDiv, string containerSize, string containerType, string containerHeight, decimal tareWeight, decimal maxGrossWeight)
        {
            var commonWeight = await _context.MsmCommonChanges
                 .Where(msmCommonChange =>
                     msmCommonChange.DeleteFlg == 0
                     && msmCommonChange.CommonDiv == commonDiv
                     && msmCommonChange.Value1 == containerSize
                     && msmCommonChange.Value2 == containerType
                     && msmCommonChange.Value3 == containerHeight)
                 .Select(x => new { MaxGrossWeight = x.Value4, TareWeight = x.Value5 })
                 .FirstOrDefaultAsync();


            tareWeight = -1;
            maxGrossWeight = -1;

            if (commonWeight != null)
            {
                decimal.TryParse(commonWeight.TareWeight, out tareWeight);

                decimal.TryParse(commonWeight.MaxGrossWeight, out maxGrossWeight);

            }
        }

        private async ValueTask<MsmShippingLine> FetchByShippingCdAsync(string? shippingCd)
        {
            return await _context.MsmShippingLines
                .SingleOrDefaultAsync(msmShippingLine =>
                    msmShippingLine.DeleteFlg == 0
                    && msmShippingLine.ShippingCd == shippingCd);
        }

        private async ValueTask<MsmOperator> FetchByOperatorCdAsync(string? operatorCd)
        {
            return await _context.MsmOperators
                .SingleOrDefaultAsync(msmOperator =>
                    msmOperator.DeleteFlg == 0
                    && msmOperator.OperatorCd == operatorCd);
        }

        private async ValueTask<MstForwarding> FetchByForwardingIdAsync(int forwardingId)
        {
            return await _context.MstForwardings
                .SingleOrDefaultAsync(mstForwarding =>
                    mstForwarding.DeleteFlg == 0
                    && mstForwarding.ForwardingDiv == 1
                    && mstForwarding.ForwardingId == forwardingId);
        }

        public async ValueTask CreateWorkInspectionInAsync(FGInspectionContainer inspectionContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var mstContainer = await FetchByContainerInfoIdAsync(Convert.ToInt32(inspectionContainer.ContainerInfoId));
            var mstBooking = await FetchByBookingIdAsync(Convert.ToInt32(mstContainer.BookingId));
            var mstBl = mstContainer.Bls.FirstOrDefault();
            var msmContainer = await FetchByContainerNoAsync(mstContainer.ContainerNo);
            var msmVessles = await FetchByVesselCdAysnc(mstContainer.VesselCd);
            var msmTerminal = await FetchByTerminalCdAsync(mstContainer.MovementPlaceCd);

            if (mstBooking == null)
                mstBooking = new MstBooking();

            if (mstBl == null)
                mstBl = new MstBl();

            var fregihtFormCd = mstContainer.ImpOrExp == 2 ? mstBooking.FreightformCd : mstBl.FreightformCd;
            var finalDestCd = mstContainer.ImpOrExp == 2 ? mstBooking.FinalDestinationCd : mstBl.FinalDestinationCd;
            var por = mstContainer.ImpOrExp == 2 ? mstBooking.Por : mstBl.Por;
            var pol = mstContainer.ImpOrExp == 2 ? mstBooking.Pol : mstBl.Pol;
            var pod = mstContainer.ImpOrExp == 2 ? mstBooking.Pod : mstBl.Pod;
            var bookingNo = mstContainer.ImpOrExp == 2 ? mstBooking.BookingNo : "";
            var blNo = mstContainer.ImpOrExp == 2 ? "" : mstBl.BlNo;

            var damageRemark = new string[10] { "", "", "", "", "", "", "", "", "", "" };

            var mstDamageList = await FetchDamageByContainerInfoIdAsync(Convert.ToInt32(inspectionContainer.ContainerInfoId));
            var index = 0;

            foreach (var mstDamage in mstDamageList)
            {
                if (index >= 9)
                    break;

                var msmCommon = await FetchByDamagePointDtlCdAsync(mstDamage.DamagePointDtlCd);
                var msmDamagePart = await FetchByDamagePartsCdAsync(mstDamage.DamagePartsCd);
                var msmDamageType = await FetchByDamageContentsCdAsync(mstDamage.DamageContentsCd);

                damageRemark[index] = GetEirDamageRemark(
                    msmCommon.Value1,
                    mstDamage.DamageSplitCd,
                    msmDamagePart.DamagePartsContentsNmEng,
                    mstDamage.DamageRepairDiv,
                    mstDamage.DamageRepairCostDiv,
                    mstDamage.DamageContentsCd,
                    mstDamage.DamageRemark);

                index = index + 1;
            }

            //LocationToの確定
            var yardBlockId = "";
            if (string.IsNullOrWhiteSpace(inspectionContainer.YardLocation))
            {
                //ロケーション自動
                yardBlockId = "AUTO ";
            }
            else
            {
                //ロケーション手動
                if (inspectionContainer.YardLocation.Length < 5)
                    inspectionContainer.YardLocation = inspectionContainer.YardLocation.PadRight(5, char.Parse(" "));
                yardBlockId = inspectionContainer.YardLocation.Substring(0, 5);
            }

            var yotYard = await FetchYotYardByContainerInfoIdAsync(Convert.ToInt32(inspectionContainer.ContainerInfoId));
            if (yotYard != null)
                throw new InvalidOperationException("指定コンテナの在庫データが既に存在する");

            var operationCd = "CI";
            var yotWorkSchedule = await FetchByContainerInfoIdAndOperationCdAsync(Convert.ToInt32(inspectionContainer.ContainerInfoId), operationCd);
            if (yotWorkSchedule != null)
                throw new InvalidOperationException("指定コンテナの作業予定データが既に存在する");

            var mstPermissionToUpdate = await FetchPermissionByContainerInfoIdAsync(Convert.ToInt32(inspectionContainer.ContainerInfoId));

            if (mstPermissionToUpdate == null)
            {
                var mstPermissionToSave = new MstPermission();
                mstPermissionToSave.ContainerInfoId = Convert.ToInt32(inspectionContainer.ContainerInfoId);
                mstPermissionToSave.ContainerNo = inspectionContainer.ContainerNo;
                mstPermissionToSave.DeleteFlg = 0;
                mstPermissionToSave.CreateDt = DateTime.Now;
                mstPermissionToSave.GateInDate = DateTime.Now;
                //mstPermissionToUpdate.LastUpdatedByCd = emptyVanContainer.LastUpdatedByCd;
                _context.Entry(mstPermissionToSave).State = EntityState.Added;
            }
            else
            {
                mstPermissionToUpdate.GateInDate = DateTime.Now;
                //mstPermissionToUpdate.LastUpdatedByCd = emptyVanContainer.LastUpdatedByCd;
                mstPermissionToUpdate.UpdateDt = DateTime.Now;
                _context.Entry(mstPermissionToUpdate).State = EntityState.Modified;
            }

            if (msmContainer == null)
            {
                var msmCntr = new MsmContainer()
                {
                    ContainerNo = inspectionContainer.ContainerNo,
                    ContainerSizeCd = inspectionContainer.ContainerSize,
                    ContainerTypeCd = inspectionContainer.ContainerType,
                    ContainerHeightCd = inspectionContainer.ContainerHeight,
                    DeleteFlg = 0,
                    CreateDt = DateTime.Now,
                    UpdateDt = DateTime.Now,
                    LastUpdatedByCd = inspectionContainer.LastUpdatedByCd
                };
                _context.Entry(msmCntr).State = EntityState.Added;
            }

            var newYotYard = new YotYard()
            {
                YardBlockId = yardBlockId,
                FreightformCd = fregihtFormCd,
                ContainerInfoId = inspectionContainer.ContainerInfoId,
                ContainerNo = inspectionContainer.ContainerNo,
                ContainerSize = inspectionContainer.ContainerSize,
                ContainerType = inspectionContainer.ContainerType,
                StackStatus = "R",
                DeleteFlg = 0,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = inspectionContainer.LastUpdatedByCd
            };
            _context.Entry(newYotYard).State = EntityState.Added;

            var yotEir = new YotEir();
            yotEir.EirNo = await GetEirNo();
            yotEir.InOrOut = "IN";
            yotEir.ContainerState = "EXPORT FULL";
            yotEir.VesselCd = mstContainer.VesselCd;
            yotEir.CarrierJp = inspectionContainer.CarrierJp;
            yotEir.MovementPlaceNm = (msmTerminal == null ? "" : msmTerminal.TerminalNmEng);
            yotEir.GateInOutDt = DateTime.Now;
            yotEir.ContainerNo = inspectionContainer.ContainerNo;
            yotEir.ContainerType = inspectionContainer.ContainerType;
            yotEir.ContainerSize = inspectionContainer.ContainerSize;
            yotEir.ContainerHeight = inspectionContainer.ContainerHeight;
            yotEir.GrossWeight = inspectionContainer.GrossWeight;
            yotEir.Seal1 = inspectionContainer.Seal1;
            yotEir.Seal2 = inspectionContainer.Seal2;
            yotEir.Seal3 = inspectionContainer.Seal3;
            yotEir.Reseal1 = inspectionContainer.Reseal1;
            yotEir.Reseal2 = inspectionContainer.Reseal2;
            yotEir.Reseal3 = inspectionContainer.Reseal3;
            yotEir.ImoNo = msmVessles.ImoNo;
            yotEir.SetReeferTemp = mstContainer.SetReeferTemp;
            yotEir.VoyageNo = mstContainer.VoyageNo;
            yotEir.BookingNo = bookingNo;
            yotEir.BlNo = blNo;
            yotEir.ConsigneeNm = mstContainer.ImpOrExp == 1 ? mstBl.ConsigneeNm : (mstContainer.ImpOrExp == 2 ? mstBooking.ConsigneeNm : null);
            yotEir.Por = por;
            yotEir.Pol = pol;
            yotEir.Pod = pod;
            yotEir.FinalDestinationCd = finalDestCd;
            yotEir.TransportationDestination = mstContainer.TransportationDestination;
            yotEir.ReturnPreplace = mstContainer.ReturnPreplace;
            yotEir.RemarksGate = inspectionContainer.Remarks;
            yotEir.RemarksDamage01 = damageRemark[0];
            yotEir.RemarksDamage02 = damageRemark[1];
            yotEir.RemarksDamage03 = damageRemark[2];
            yotEir.RemarksDamage04 = damageRemark[3];
            yotEir.RemarksDamage05 = damageRemark[4];
            yotEir.RemarksDamage06 = damageRemark[5];
            yotEir.RemarksDamage07 = damageRemark[6];
            yotEir.RemarksDamage08 = damageRemark[7];
            yotEir.RemarksDamage09 = damageRemark[8];
            yotEir.RemarksDamage10 = damageRemark[9];
            yotEir.BerthCd = " ";
            yotEir.YardLocation = newYotYard.YardBlockId;
            yotEir.UserNm = inspectionContainer.UserNm;
            yotEir.LastUpdatedByCd = inspectionContainer.LastUpdatedByCd;
            yotEir.DeleteFlg = 0;
            yotEir.CreateDt = DateTime.Now;
            _context.Entry(yotEir).State = EntityState.Added;

            if (mstContainer != null)
            {
                mstContainer.ContainerInfoId = Convert.ToInt32(inspectionContainer.ContainerInfoId);
                mstContainer.ContainerNo = inspectionContainer.ContainerNo;
                mstContainer.CarrierJp = inspectionContainer.CarrierJp;
                mstContainer.GrossWeight = inspectionContainer.GrossWeight;
                mstContainer.DangerImdg1 = inspectionContainer.DangerImdg1;
                mstContainer.DangerImdg2 = inspectionContainer.DangerImdg2;
                mstContainer.DangerImdg3 = inspectionContainer.DangerImdg3;
                mstContainer.DangerImdg4 = inspectionContainer.DangerImdg4;
                mstContainer.DangerImdg5 = inspectionContainer.DangerImdg5;
                mstContainer.DangerUn1 = inspectionContainer.DangerUn1;
                mstContainer.DangerUn2 = inspectionContainer.DangerUn2;
                mstContainer.DangerUn3 = inspectionContainer.DangerUn3;
                mstContainer.DangerUn4 = inspectionContainer.DangerUn4;
                mstContainer.DangerUn5 = inspectionContainer.DangerUn5;
                mstContainer.Seal1 = inspectionContainer.Seal1;
                mstContainer.Seal2 = inspectionContainer.Seal2;
                mstContainer.Seal3 = inspectionContainer.Seal3;
                mstContainer.Reseal1 = inspectionContainer.Reseal1;
                mstContainer.Reseal2 = inspectionContainer.Reseal2;
                mstContainer.Reseal3 = inspectionContainer.Reseal3;
                mstContainer.UpdateDt = DateTime.Now;
                mstContainer.LastUpdatedByCd = inspectionContainer.LastUpdatedByCd;
                mstContainer.DeleteFlg = 0;
                _context.Entry(mstContainer).State = EntityState.Modified;
            }

            var newYotWorkSchedule = new YotWorkSchedule()
            {
                ContainerInfoId = inspectionContainer.ContainerInfoId,
                EirNo = yotEir.EirNo,
                ContainerNo = inspectionContainer.ContainerNo,
                ContainerSize = inspectionContainer.ContainerSize,
                ContainerType = inspectionContainer.ContainerType,
                ContainerHeight = inspectionContainer.ContainerHeight,
                GrossWeight = inspectionContainer.GrossWeight,
                FreightformCd = fregihtFormCd,
                RequestingAgencyCd = "GT",
                OperationCd = "CI",
                WorkPriority = "3",
                LocationFrom = " ",
                LocationTo = newYotYard.YardBlockId,
                BerthCd = " ",
                VesselCd = mstContainer.VesselCd,
                BookingNo = bookingNo,
                BlNo = blNo,
                Pod = pod,
                DsVoyageNo = mstContainer.ImpOrExp == 1 ? mstContainer.VoyageNo : null,
                LdVoyageNo = mstContainer.ImpOrExp == 2 ? mstContainer.VoyageNo : null,
                SetReeferTemp = mstContainer.SetReeferTemp,
                PowersupplyToSw = mstContainer.RefFlg,
                WorkStateCd = "1",
                InventoryStatusFrom = mstContainer.InventoryStatus,
                InventoryStatusTo = InventoryStatus.GetStatusGateInWorkEnd("CI", mstContainer.FreightformCd),
                TerminalCd = yardBlockId,
                DamageSoundDiv = mstDamageList.Count == 0 ? "S" : "D",
                DeleteFlg = 0,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = inspectionContainer.LastUpdatedByCd
            };
            _context.Entry(newYotWorkSchedule).State = EntityState.Added;

            await _context.SaveChangesAsync();
        }

        private async ValueTask<MstPermission> FetchPermissionByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstPermissions
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<YotWorkSchedule> FetchByContainerInfoIdAndOperationCdAsync(int containerInfoId, string operationCd)
        {
            return await _context.YotWorkSchedules
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.OperationCd == operationCd
                    && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<YotYard> FetchYotYardByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.YotYards
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<MstContainer> FetchByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstContainers
                .Include(x => x.Bls)
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<MstBooking> FetchByBookingIdAsync(int bookingId)
        {
            return await _context.MstBookings
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.BookingId == bookingId);
        }

        private async ValueTask<MsmContainer> FetchByContainerNoAsync(string? containerNo)
        {
            return await _context.MsmContainers
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo);
        }

        private async ValueTask<MsmVessel> FetchByVesselCdAysnc(string? vesselCd)
        {
            return await _context.MsmVessels
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.VesselCd == vesselCd);
        }

        private async ValueTask<MsmTerminal> FetchByTerminalCdAsync(string? movementPlaceCd)
        {
            return await _context.MsmTerminals
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.TerminalCd == movementPlaceCd);
        }

        private async ValueTask<List<MstDamage>> FetchDamageByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstDamages
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId)
                .ToListAsync();
        }

        private async ValueTask<MsmCommon> FetchByDamagePointDtlCdAsync(string damagePointDtlCd)
        {
            var sideCommonDiv = "MS0067";

            return await _context.MsmCommons
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.CommonCd == damagePointDtlCd
                    && x.CommonDiv == sideCommonDiv);
        }

        private async ValueTask<MsmDamage> FetchByDamagePartsCdAsync(string damagePartsCd)
        {
            return await _context.MsmDamages
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.DamagePartsContentsCd == damagePartsCd
                    && x.DamagePartsContentsDiv == 1);
        }

        private async ValueTask<MsmDamage> FetchByDamageContentsCdAsync(string damageContentsCd)
        {
            return await _context.MsmDamages
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.DamagePartsContentsCd == damageContentsCd
                    && x.DamagePartsContentsDiv == 2);
        }
    }
}
