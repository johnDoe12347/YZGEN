using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS137;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;

namespace MS_WEB.Services.Transactions
{
    public class GateOutWorkConfirmTransactionService : IGateOutWorkConfirmTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public GateOutWorkConfirmTransactionService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        private async ValueTask<MstContainer> FetchByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstContainers
                .Include(x => x.Bls)
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<MstBl> FetchByBlIdAsync(int blId)
        {
            return await _context.MstBls
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.BlId == blId);
        }

        private async ValueTask<MstBooking> FetchByBookingIdAsync(int bookingId)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.BookingId == bookingId);
        }

        private async ValueTask<MsmVessel> FetchByVesselCdAsync(string vesselCd)
        {
            return await _context.MsmVessels
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.VesselCd == vesselCd);
        }

        private async ValueTask<MsmTerminal> FetchByReturnPlacedCdAsync(string returnPlaceCd)
        {
            return await _context.MsmTerminals
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.TerminalCd == returnPlaceCd);
        }

        private async ValueTask<MsmOperator> FetchByOperatorCdAsync(string operatorCd)
        {
            return await _context.MsmOperators
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.OperatorCd == operatorCd);
        }

        private async ValueTask<MsmShippingLine> FetchByShippingCdAsync(string shippingCd)
        {
            return await _context.MsmShippingLines
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ShippingCd == shippingCd);
        }

        private async ValueTask<MsmTerminal> FetchByTerminalCdAsync(string terminalCd)
        {
            return await _context.MsmTerminals
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.OwnershipFlg == 1
                    && x.TerminalCd == terminalCd);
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
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.CommonCd == damagePointDtlCd
                    && x.CommonDiv == sideCommonDiv);
        }

        private async ValueTask<MsmDamage> FetchByDamagePartsCdAsync(string damagePartsCd)
        {
            return await _context.MsmDamages
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.DamagePartsContentsCd == damagePartsCd
                    && x.DamagePartsContentsDiv == 1);
        }

        private async ValueTask<MsmDamage> FetchByDamageContentsCdAsync(string damageContentsCd)
        {
            return await _context.MsmDamages
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.DamagePartsContentsCd == damageContentsCd
                    && x.DamagePartsContentsDiv == 2);
        }

        private async ValueTask<YotWorkResult> FetchByContainerInfoIdAndOperationCdAsync(int containerInfoId, string operationCd)
        {
            return await _context.YotWorkResults
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.OperationCd == operationCd
                    && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<MstPermission> FetchPermissionByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstPermissions
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<bool> HasSameYotYardAsync(int containerInfoId)
        {
            return await _context.YotYards
                .AnyAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<YotWorkSchedule> FetchYotWorkScheduleByContainerInfoIdAndOperationCdAsync(int containerInfoId, string operationCd)
        {
            return await _context.YotWorkSchedules
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.OperationCd == operationCd
                    && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<List<MstContainer>> FetchByContainerNoAsync(string containerNo)
        {
            var codeList = InventoryStatus.OutOfManageCodeList();
            return await _context.MstContainers
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo
                    && codeList.Any(code => code == x.InventoryStatus)
                    && x.ManagementFlg != 1)
                .ToListAsync();
        }

        public async ValueTask GateOutWorkConfirmImportOutAsync(FgImportContainer importContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var mstContainer = await FetchByContainerInfoIdAsync(Convert.ToInt32(importContainer.ContainerInfoId));
            var mstBl = mstContainer.Bls.FirstOrDefault();
            var msmVessel = await FetchByVesselCdAsync(mstContainer.VesselCd);
            var msmTerminal = await FetchByReturnPlacedCdAsync(mstContainer.ReturnPlaceCd);
            var msmOperator = await FetchByOperatorCdAsync(mstBl.OperatorCd);
            var msmShippingLine = await FetchByShippingCdAsync(mstBl.ShippingCd);

            var inventoryStatus = "";

            if (msmTerminal != null && msmTerminal.TerminalCd != null)
            {
                var terminal = await FetchByTerminalCdAsync(msmTerminal.TerminalCd);
                if (terminal == null)
                {
                    inventoryStatus = InventoryStatus.GetStatusGateOutToOutOfManage(mstContainer.InventoryStatus);
                }
                else
                {
                    inventoryStatus = InventoryStatus.GetStatusGateOutToManage(mstContainer.InventoryStatus);
                }
            }
            else
            { //返却先が不明な場合は管理切れ
                inventoryStatus = InventoryStatus.GetStatusGateOutToOutOfManage(mstContainer.InventoryStatus);
            }

            var damageRemark = new string[10] { "", "", "", "", "", "", "", "", "", "" };

            var mstDamageList = await FetchDamageByContainerInfoIdAsync(Convert.ToInt32(importContainer.ContainerInfoId));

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

            var operationCd = "IO";
            var yotWorkResult = await FetchByContainerInfoIdAndOperationCdAsync(Convert.ToInt32(importContainer.ContainerInfoId), operationCd);

            if (yotWorkResult == null)
                throw new InvalidOperationException("指定コンテナの作業実績データが存在しない");

            var mstPermissionToUpdate = await FetchPermissionByContainerInfoIdAsync(Convert.ToInt32(importContainer.ContainerInfoId));

            if (mstPermissionToUpdate == null)
                throw new InvalidOperationException("指定コンテナの搬入出許可情報データが存在しないため、保存できません。");

            mstPermissionToUpdate.GateOutDate = DateTime.Now;
            //mstPermissionToUpdate.LastUpdatedByCd = importContainer.LastUpdatedByCd;
            mstPermissionToUpdate.UpdateDt = DateTime.Now;

            _context.Entry(mstPermissionToUpdate).State = EntityState.Modified;

            var yotEir = new YotEir();

            yotEir.EirNo = await GetEirNo();
            yotEir.InOrOut = "OUT";
            yotEir.ContainerState = "IMPORT FULL";
            yotEir.ShippingCd = mstBl.ShippingCd;
            yotEir.ShippingNmJpn = msmShippingLine.ShippingNmJpn;
            yotEir.VesselCd = mstContainer.VesselCd;
            yotEir.VesselNmJpn = msmVessel.VesselNmJpn;
            yotEir.CarrierJp = importContainer.CarrierJp;
            yotEir.MovementPlaceNm = string.Format("〇〇ターミナル（{0}）", msmOperator == null ? "" : msmOperator.OperatorNmJpn);
            yotEir.GateInOutDt = DateTime.Now;
            yotEir.ContainerNo = importContainer.ContainerNo;
            yotEir.ContainerType = importContainer.ContainerType;
            yotEir.ContainerSize = importContainer.ContainerSize;
            yotEir.ContainerHeight = importContainer.ContainerHeight;
            yotEir.Seal1 = importContainer.Seal1;
            yotEir.Seal2 = importContainer.Seal2;
            yotEir.Seal3 = importContainer.Seal3;
            yotEir.Reseal1 = importContainer.Reseal1;
            yotEir.Reseal2 = importContainer.Reseal2;
            yotEir.Reseal3 = importContainer.Reseal3;
            yotEir.ImoNo = msmVessel.ImoNo;
            yotEir.SetReeferTemp = mstContainer.SetReeferTemp;
            yotEir.VoyageNo = mstContainer.VoyageNo;
            yotEir.ConsigneeNm = mstBl.ConsigneeNm;
            yotEir.Por = mstBl.Por;
            yotEir.Pol = mstBl.Pol;
            yotEir.Pod = mstBl.Pod;
            yotEir.FinalDestinationCd = mstBl.FinalDestinationCd;
            yotEir.TransportationDestination = mstContainer.TransportationDestination;
            yotEir.ReturnPreplace = mstContainer.ReturnPreplace;
            yotEir.RemarksGate = importContainer.Remarks;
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
            yotEir.YardLocation = yotWorkResult.LocationFrom;
            yotEir.DeleteFlg = 0;
            yotEir.UserNm = importContainer.UserNm;
            yotEir.CreateDt = DateTime.Now;

            _context.Entry(yotEir).State = EntityState.Added;

            var mstContainerToUpdate = await FetchByContainerInfoIdAsync(Convert.ToInt32(importContainer.ContainerInfoId));

            if (mstContainerToUpdate != null)
            {
                mstContainerToUpdate.InventoryStatus = inventoryStatus;
                mstContainerToUpdate.ManagementFlg = InventoryStatus.IsOutOfManage(inventoryStatus) ? (int?)1 : null;
                mstContainerToUpdate.ContainerInfoId = Convert.ToInt32(importContainer.ContainerInfoId);
                mstContainerToUpdate.ContainerNo = importContainer.ContainerNo;
                mstContainerToUpdate.CarrierJp = importContainer.CarrierJp;
                mstContainerToUpdate.OverLengthAfter = importContainer.OverLengthAfter;
                mstContainerToUpdate.OverLengthFront = importContainer.OverLengthFront;
                mstContainerToUpdate.OverTop = importContainer.OverTop;
                mstContainerToUpdate.OverWideLeft = importContainer.OverWideLeft;
                mstContainerToUpdate.OverWideRight = importContainer.OverWideRight;
                mstContainerToUpdate.DangerImdg1 = importContainer.DangerImdg1;
                mstContainerToUpdate.DangerImdg2 = importContainer.DangerImdg2;
                mstContainerToUpdate.DangerImdg3 = importContainer.DangerImdg3;
                mstContainerToUpdate.DangerImdg4 = importContainer.DangerImdg4;
                mstContainerToUpdate.DangerImdg5 = importContainer.DangerImdg5;
                mstContainerToUpdate.DangerUn1 = importContainer.DangerUn1;
                mstContainerToUpdate.DangerUn2 = importContainer.DangerUn2;
                mstContainerToUpdate.DangerUn3 = importContainer.DangerUn3;
                mstContainerToUpdate.DangerUn4 = importContainer.DangerUn4;
                mstContainerToUpdate.DangerUn5 = importContainer.DangerUn5;
                mstContainerToUpdate.GateRemark = importContainer.GateRemark;
                mstContainerToUpdate.Movement = importContainer.Movement;
                mstContainerToUpdate.Seal1 = importContainer.Seal1;
                mstContainerToUpdate.Seal2 = importContainer.Seal2;
                mstContainerToUpdate.Seal3 = importContainer.Seal3;
                mstContainerToUpdate.Reseal1 = importContainer.Reseal1;
                mstContainerToUpdate.Reseal2 = importContainer.Reseal2;
                mstContainerToUpdate.Reseal3 = importContainer.Reseal3;
                //mstContainerToUpdate.LastUpdatedByCd = importContainer.LastUpdatedByCd;
                mstContainerToUpdate.UpdateDt = DateTime.Now;

                _context.Entry(mstContainerToUpdate).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        public async ValueTask GateOutWorkConfirmEmptyVanOutAsync(FgEmptyVanContainer emptyVanContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var mstContainer = await FetchByContainerInfoIdAsync(Convert.ToInt32(emptyVanContainer.ContainerInfoId));
            var mstBooking = await FetchByBookingIdAsync(Convert.ToInt32(mstContainer.BookingId));
            var msmVessel = await FetchByVesselCdAsync(emptyVanContainer.VesselCd);
            var msmTerminal = await FetchByReturnPlacedCdAsync(mstContainer.ReturnPlaceCd);
            var msmOperator = await FetchByOperatorCdAsync(mstBooking.OperatorCd);
            var msmShippingLine = await FetchByShippingCdAsync(mstBooking.ShippingCd);

            var inventoryStatus = "";

            if (msmTerminal != null && msmTerminal.TerminalCd != null)
            {
                var terminal = await FetchByTerminalCdAsync(msmTerminal.TerminalCd);
                if (terminal == null)
                {
                    inventoryStatus = InventoryStatus.GetStatusGateOutToOutOfManage(mstContainer.InventoryStatus);
                }
                else
                {
                    inventoryStatus = InventoryStatus.GetStatusGateOutToManage(mstContainer.InventoryStatus);
                }
            }
            else
            { //返却先が不明な場合は管理切れ
                inventoryStatus = InventoryStatus.GetStatusGateOutToOutOfManage(mstContainer.InventoryStatus);
            }

            var damageRemark = new string[10] { "", "", "", "", "", "", "", "", "", "" };

            var mstDamageList = await FetchDamageByContainerInfoIdAsync(Convert.ToInt32(emptyVanContainer.ContainerInfoId));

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

            var operationCd = "VO";
            var yotWorkResult = await FetchByContainerInfoIdAndOperationCdAsync(Convert.ToInt32(emptyVanContainer.ContainerInfoId), operationCd);

            if (yotWorkResult == null)
                throw new InvalidOperationException("指定コンテナの作業実績データが存在しない");

            var mstPermissionToUpdate = await FetchPermissionByContainerInfoIdAsync(Convert.ToInt32(emptyVanContainer.ContainerInfoId));

            if (mstPermissionToUpdate == null)
            {
                var mstPermissionToSave = new MstPermission();
                mstPermissionToSave.DeleteFlg = 0;
                mstPermissionToSave.CreateDt = DateTime.Now;
                mstPermissionToSave.GateOutDate = DateTime.Now;
                //mstPermissionToUpdate.LastUpdatedByCd = emptyVanContainer.LastUpdatedByCd;
                _context.Entry(mstPermissionToSave).State = EntityState.Added;
            }
            else
            {
                mstPermissionToUpdate.GateOutDate = DateTime.Now;
                //mstPermissionToUpdate.LastUpdatedByCd = emptyVanContainer.LastUpdatedByCd;
                mstPermissionToUpdate.UpdateDt = DateTime.Now;
                _context.Entry(mstPermissionToUpdate).State = EntityState.Modified;
            }

            var yotEir = new YotEir();

            yotEir.EirNo = await GetEirNo();
            yotEir.InOrOut = "OUT";
            yotEir.ContainerState = "EMPTY";
            yotEir.VesselCd = mstContainer.VesselCd;
            yotEir.VesselNmJpn = msmVessel.VesselNmJpn;
            yotEir.ShippingCd = mstBooking.ShippingCd;
            yotEir.ShippingNmJpn = msmShippingLine.ShippingNmJpn;
            yotEir.CarrierJp = emptyVanContainer.CarrierJp;
            yotEir.MovementPlaceNm = string.Format("〇〇ターミナル（{0}）", msmOperator == null ? "" : msmOperator.OperatorNmJpn);
            yotEir.GateInOutDt = DateTime.Now;
            yotEir.ContainerNo = emptyVanContainer.ContainerNo;
            yotEir.ContainerType = emptyVanContainer.ContainerType;
            yotEir.ContainerSize = emptyVanContainer.ContainerSize;
            yotEir.ContainerHeight = emptyVanContainer.ContainerHeight;
            yotEir.Seal1 = emptyVanContainer.Seal1;
            yotEir.Seal2 = emptyVanContainer.Seal2;
            yotEir.Seal3 = emptyVanContainer.Seal3;
            yotEir.ImoNo = msmVessel.ImoNo;
            yotEir.SetReeferTemp = mstContainer.SetReeferTemp;
            yotEir.VoyageNo = mstContainer.VoyageNo;
            yotEir.BookingNo = mstBooking.BookingNo;
            yotEir.ConsigneeNm = mstBooking.ConsigneeNm;
            yotEir.Por = mstBooking.Por;
            yotEir.Pol = mstBooking.Pol;
            yotEir.Pod = mstBooking.Pod;
            yotEir.FinalDestinationCd = mstBooking.FinalDestinationCd;
            yotEir.TransportationDestination = mstContainer.TransportationDestination;
            yotEir.ReturnPreplace = mstContainer.ReturnPreplace;
            yotEir.RemarksGate = emptyVanContainer.Remarks;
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
            yotEir.YardLocation = yotWorkResult.LocationFrom;
            yotEir.DeleteFlg = 0;
            yotEir.UserNm = emptyVanContainer.UserNm;
            yotEir.CreateDt = DateTime.Now;

            _context.Entry(yotEir).State = EntityState.Added;

            var mstContainerToUpdate = await FetchByContainerInfoIdAsync(Convert.ToInt32(emptyVanContainer.ContainerInfoId));

            if (mstContainerToUpdate != null)
            {
                mstContainerToUpdate.InventoryStatus = inventoryStatus;
                mstContainerToUpdate.ManagementFlg = InventoryStatus.IsOutOfManage(inventoryStatus) ? (int?)1 : null;
                mstContainerToUpdate.ContainerInfoId = Convert.ToInt32(emptyVanContainer.ContainerInfoId);
                mstContainerToUpdate.ContainerNo = emptyVanContainer.ContainerNo;
                mstContainerToUpdate.CarrierJp = emptyVanContainer.CarrierJp;
                mstContainerToUpdate.OverLengthAfter = emptyVanContainer.OverLengthAfter;
                mstContainerToUpdate.OverLengthFront = emptyVanContainer.OverLengthFront;
                mstContainerToUpdate.OverTop = emptyVanContainer.OverTop;
                mstContainerToUpdate.OverWideLeft = emptyVanContainer.OverWideLeft;
                mstContainerToUpdate.OverWideRight = emptyVanContainer.OverWideRight;
                mstContainerToUpdate.GateRemark = emptyVanContainer.GateRemark;
                mstContainerToUpdate.Movement = emptyVanContainer.Movement;
                mstContainerToUpdate.Seal1 = emptyVanContainer.Seal1;
                mstContainerToUpdate.Seal2 = emptyVanContainer.Seal2;
                mstContainerToUpdate.Seal3 = emptyVanContainer.Seal3;
                //mstContainerToUpdate.LastUpdatedByCd = emptyVanContainer.LastUpdatedByCd;
                mstContainerToUpdate.UpdateDt = DateTime.Now;

                _context.Entry(mstContainerToUpdate).State = EntityState.Modified;
            }

            await UpdateOutManagementContainers(emptyVanContainer.ContainerNo);

            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateOutManagementContainers(string containerNo)
        {
            var outManagementContainerList = await FetchByContainerNoAsync(containerNo);

            foreach (var contaienr in outManagementContainerList)
            {
                contaienr.ManagementFlg = 1;
                _context.Entry(contaienr).State = EntityState.Modified;
            }
        }

        public async ValueTask GateOutWorkConfirmChangeEmptyVanOutAsync(FgChangeEmptyVanContainer changeEmptyVan)
        {
            _context = await _factory.CreateDbContextAsync();

            var mstContainer = await FetchByContainerInfoIdAsync(Convert.ToInt32(changeEmptyVan.ContainerInfoId));
            var mstBooking = await FetchByBookingIdAsync(Convert.ToInt32(mstContainer.BookingId));
            var msmVessel = await FetchByVesselCdAsync(mstContainer.VesselCd);
            var msmTerminal = await FetchByReturnPlacedCdAsync(mstContainer.ReturnPlaceCd);

            var damageRemark = new string[10] { "", "", "", "", "", "", "", "", "", "" };

            var mstDamageList = await FetchDamageByContainerInfoIdAsync(Convert.ToInt32(changeEmptyVan.ContainerInfoId));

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

            var yardBlockId = "";
            if (string.IsNullOrEmpty(changeEmptyVan.LocationTo))
            {
                yardBlockId = "AUTO ";
            }
            else
            {
                if (changeEmptyVan.LocationTo.Length < 5)
                    changeEmptyVan.LocationTo = changeEmptyVan.LocationTo.PadRight(5, char.Parse(" "));
                yardBlockId = changeEmptyVan.LocationTo.Substring(0, 5);
            }

            if (!await HasSameYotYardAsync(Convert.ToInt32(changeEmptyVan.ContainerInfoId)))
                throw new InvalidOperationException("指定コンテナの在庫データが既に存在するため、保存できません。");

            var operationCd = "VI";
            var yotWorkSchedule = await FetchYotWorkScheduleByContainerInfoIdAndOperationCdAsync(Convert.ToInt32(changeEmptyVan.ContainerInfoId), operationCd);

            if (yotWorkSchedule == null)
                throw new InvalidOperationException("指定コンテナの作業予定データが既に存在するため、保存できません。");

            var yotYard = await GetNewYard(changeEmptyVan.LastUpdatedByCd, mstBooking.FreightformCd);
            yotYard.YardBlockId = yardBlockId;
            yotYard.ContainerInfoId = changeEmptyVan.ContainerInfoId;
            yotYard.ContainerSize = changeEmptyVan.ContainerSize;
            yotYard.ContainerType = changeEmptyVan.ContainerType;
            yotYard.StackStatus = "R";

            _context.Entry(yotYard).State = EntityState.Modified;

            var yotEir = new YotEir();

            yotEir.EirNo = await GetEirNo();
            yotEir.InOrOut = "IN";
            yotEir.ContainerState = "EMPTY";
            yotEir.VesselCd = mstContainer.VesselCd;
            yotEir.VesselNmJpn = msmVessel.VesselNmJpn;
            yotEir.ShippingCd = mstBooking.ShippingCd;
            yotEir.MovementPlaceNm = msmTerminal == null ? "" : msmTerminal.TerminalNmJpn;
            yotEir.GateInOutDt = DateTime.Now;
            yotEir.ContainerNo = changeEmptyVan.ContainerNo;
            yotEir.ContainerType = changeEmptyVan.ContainerType;
            yotEir.ContainerSize = changeEmptyVan.ContainerSize;
            yotEir.ContainerHeight = changeEmptyVan.ContainerHeight;
            yotEir.ImoNo = msmVessel.ImoNo;
            yotEir.SetReeferTemp = mstContainer.SetReeferTemp;
            yotEir.VesselCd = mstContainer.VesselCd;
            yotEir.VoyageNo = mstContainer.VoyageNo;
            yotEir.BookingNo = mstBooking.BookingNo;
            yotEir.ConsigneeNm = mstBooking.ConsigneeNm;
            yotEir.Por = mstBooking.Por;
            yotEir.Pol = mstBooking.Pol;
            yotEir.Pod = mstBooking.Pod;
            yotEir.FinalDestinationCd = mstBooking.FinalDestinationCd;
            yotEir.TransportationDestination = mstContainer.TransportationDestination;
            yotEir.ReturnPreplace = mstContainer.ReturnPreplace;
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
            yotEir.YardLocation = yotYard.YardBlockId;
            yotEir.DeleteFlg = 0;
            yotEir.UserNm = changeEmptyVan.UserNm;
            yotEir.CreateDt = DateTime.Now;

            _context.Entry(yotEir).State = EntityState.Added;

            var mstContainerToUpdate = await FetchByContainerInfoIdAsync(Convert.ToInt32(changeEmptyVan.ContainerInfoId));

            if (mstContainerToUpdate != null)
            {
                mstContainerToUpdate.ContainerInfoId = Convert.ToInt32(changeEmptyVan.ContainerInfoId);
                mstContainerToUpdate.ContainerNo = changeEmptyVan.ContainerNo;
                //mstContainerToUpdate.LastUpdatedByCd = emptyVanContainer.LastUpdatedByCd;
                mstContainerToUpdate.UpdateDt = DateTime.Now;

                _context.Entry(mstContainerToUpdate).State = EntityState.Modified;
            }

            var yotWorkScheduleToSave = new YotWorkSchedule()
            {
                ContainerInfoId = mstContainer.ContainerInfoId,
                EirNo = yotEir.EirNo,
                PlacardNo = changeEmptyVan.PlacardNo,
                ContainerNo = changeEmptyVan.ContainerNo,
                ContainerSize = changeEmptyVan.ContainerSize,
                ContainerType = changeEmptyVan.ContainerType,
                ContainerHeight = changeEmptyVan.ContainerHeight,
                FreightformCd = "E",
                RequestingAgencyCd = "GT",
                OperationCd = "VI",
                WorkPriority = "3",
                LocationFrom = " ",
                LocationTo = yotYard.YardBlockId,
                BerthCd = " ",
                VesselCd = mstContainer.VesselCd,
                BookingNo = mstBooking.BookingNo,
                Pod = mstBooking.Pod,
                LdVoyageNo = mstContainer.VoyageNo,
                SetReeferTemp = mstContainer.SetReeferTemp,
                PowersupplyToSw = mstContainer.RefFlg,
                WorkStateCd = "1",
                DeleteFlg = 0,
                //LastUpdatedByCd = changeEmptyVan.LastUpdatedByCd,
                CreateDt = DateTime.Now
            };

            _context.Entry(yotWorkScheduleToSave).State = EntityState.Added;

            await _context.SaveChangesAsync();
        }

        private async ValueTask<YotYard> GetNewYard(string lastUpdatedByCd, string freightFormCd, bool manualSave = false)
        {
            var now = DateTime.Now;

            var yotYard = await _context.YotYards
                .OrderByDescending(yotYard => yotYard.YardId)
                .FirstOrDefaultAsync(yotYard =>
                    yotYard.DeleteFlg == 0);

            //var yardId = 1;
            //if (yotYard != null)
            //    yardId = yotYard.YardId + 1;

            var yard = new YotYard()
            {
                //YardId = yardId,
                FreightformCd = freightFormCd,
                DeleteFlg = 0,
                CreateDt = DateTime.Now,
                //LastUpdatedByCd = lastUpdatedByCd
            };

            _context.Entry(yard).State = EntityState.Added;
            await _context.SaveChangesAsync();

            return yard;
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

        public async ValueTask CreateWorkOutInspectionInAsync(FgInspectionContainer inspectionContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var mstContainer = await FetchByContainerInfoIdAsync(Convert.ToInt32(inspectionContainer.ContainerInfoId));
            var msmVessles = await FetchByVesselCdAsync(mstContainer.VesselCd);
            var mstBooking = await FetchByBookingIdAsync(Convert.ToInt32(mstContainer.BookingId));
            var mstBl = mstContainer.Bls.FirstOrDefault();
            var msmOperator = await FetchByOperatorCdAsync(mstContainer.OperatorCd);
            var msmShippingLine = await FetchByShippingCdAsync(mstContainer.ShippingCd);

            if (mstBooking == null)
                mstBooking = new MstBooking();

            if (msmVessles == null)
                msmVessles = new MsmVessel();

            if (mstBl == null)
                mstBl = new MstBl();

            if (msmOperator == null)
                msmOperator = new MsmOperator();

            if (msmShippingLine == null)
                msmShippingLine = new MsmShippingLine();

            var exportFlg = mstContainer.BookingId == null ? false : true;
            var finalDestCd = exportFlg ? mstBooking.FinalDestinationCd : mstBl.FinalDestinationCd;
            var por = exportFlg ? mstBooking.Por : mstBl.Por;
            var pol = exportFlg ? mstBooking.Pol : mstBl.Pol;
            var pod = exportFlg ? mstBooking.Pod : mstBl.Pod;
            var bookingNo = exportFlg ? mstBooking.BookingNo : "";
            var damageRemark = new string[10] { "", "", "", "", "", "", "", "", "", "" };
            var index = 0;

            var mstDamageList = await FetchDamageByContainerInfoIdAsync(Convert.ToInt32(inspectionContainer.ContainerInfoId));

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

            var operationCd = "CO";
            var existWorkResut = await FetchByContainerInfoIdAndOperationCdAsync(Convert.ToInt32(inspectionContainer.ContainerInfoId), operationCd);

            if (existWorkResut == null)
                throw new InvalidOperationException("指定コンテナの作業実績データが存在しない");

            var existPermission = await FetchPermissionByContainerInfoIdAsync(Convert.ToInt32(inspectionContainer.ContainerInfoId));

            if (existPermission == null)
                throw new InvalidOperationException("指定コンテナの搬入出許可情報データが存在しない");

            existPermission.GateOutDate = DateTime.Now;
            existPermission.LastUpdatedByCd = inspectionContainer.LastUpdatedByCd;
            existPermission.UpdateDt = DateTime.Now;

            _context.Entry(existPermission).State = EntityState.Modified;
           
            var yotEir = new YotEir();
            yotEir.EirNo = await GetEirNo();
            yotEir.InOrOut = "OUT";
            yotEir.ContainerState = "CUSTOM FULL";
            yotEir.VesselCd = mstContainer.VesselCd;
            yotEir.VesselNmJpn = msmVessles.VesselNmJpn;
            yotEir.ShippingCd = msmShippingLine.ShippingCd;
            yotEir.ShippingNmJpn = msmShippingLine.ShippingNmJpn;
            yotEir.CarrierJp = inspectionContainer.CarrierJp;
            yotEir.MovementPlaceNm = string.Format("〇〇ターミナル（{0}）", msmOperator.OperatorNmJpn);
            yotEir.GateInOutDt = DateTime.Now;
            yotEir.ContainerNo = inspectionContainer.ContainerNo;
            yotEir.ContainerType = inspectionContainer.ContainerType;
            yotEir.ContainerSize = inspectionContainer.ContainerSize;
            yotEir.ContainerHeight = inspectionContainer.ContainerHeight;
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
            yotEir.ConsigneeNm = mstBooking.ConsigneeNm;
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
            yotEir.YardLocation = existWorkResut.LocationTo;
            yotEir.UserNm = inspectionContainer.UserNm;
            yotEir.DeleteFlg = 0;
            yotEir.CreateDt = DateTime.Now;
            yotEir.LastUpdatedByCd = inspectionContainer.LastUpdatedByCd;

            _context.Entry(yotEir).State = EntityState.Added;

            if (mstContainer != null)
            {
                mstContainer.InventoryStatus = InventoryStatus.GetStatusGateOutForCustom(mstContainer);
                mstContainer.ContainerInfoId = Convert.ToInt32(inspectionContainer.ContainerInfoId);
                mstContainer.ContainerNo = inspectionContainer.ContainerNo;
                mstContainer.CarrierJp = inspectionContainer.CarrierJp;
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
                mstContainer.LastUpdatedByCd = inspectionContainer.LastUpdatedByCd;
                mstContainer.UpdateDt = DateTime.Now;
                _context.Entry(mstContainer).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        public async ValueTask CreateWorkOutForwardingAsync(FgForwardingContainer forwardingContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var mstContainer = await FetchByContainerInfoIdAsync(Convert.ToInt32(forwardingContainer.ContainerInfoId));

            if (mstContainer == null)
                throw new InvalidOperationException("データが見つかりません。(コンテナ情報)");

            var mstForwarding = await FetchByForwardingIdAsync(Convert.ToInt32(mstContainer.ForwardingId));

            if (mstForwarding == null)
                throw new InvalidOperationException("データが見つかりません。(回送情報)");

            var msmVessles = await FetchByVesselCdAsync(mstContainer.VesselCd);
            var msmTerminal = await FetchByReturnPlacedCdAsync(mstContainer.ReturnPlaceCd);
            var msmOperator = await FetchByOperatorCdAsync(mstForwarding.OperatorCd);
            var msmShippingLine = await FetchByShippingCdAsync(mstForwarding.ShippingCd);

            if (msmVessles == null)
                msmVessles = new MsmVessel();

            if (msmTerminal == null)
                msmTerminal = new MsmTerminal();

            if (msmOperator == null)
                msmOperator = new MsmOperator();

            if (msmShippingLine == null)
                msmShippingLine = new MsmShippingLine();

            var damageRemark = new string[10] { "", "", "", "", "", "", "", "", "", "" };
            var index = 0;

            var mstDamageList = await FetchDamageByContainerInfoIdAsync(Convert.ToInt32(forwardingContainer.ContainerInfoId));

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

            var operationCd = "PO";
            var existWorkResut = await FetchByContainerInfoIdAndOperationCdAsync(Convert.ToInt32(forwardingContainer.ContainerInfoId), operationCd);

            if (existWorkResut == null)
                throw new InvalidOperationException("指定コンテナの作業実績データが存在しないため、保存できません。");

            var existPermission = await FetchPermissionByContainerInfoIdAsync(Convert.ToInt32(forwardingContainer.ContainerInfoId));

            if (existPermission == null)
                throw new InvalidOperationException("指定コンテナの搬入出許可情報データが存在しないため、保存できません。");

            existPermission.GateOutDate = DateTime.Now;
            existPermission.LastUpdatedByCd = forwardingContainer.LastUpdatedByCd;
            existPermission.UpdateDt = DateTime.Now;

            _context.Entry(existPermission).State = EntityState.Modified;

            var yotEir = new YotEir();
            yotEir.EirNo = await GetEirNo();
            yotEir.InOrOut = "OUT";
            yotEir.ContainerState = "CUSTOM FULL";
            yotEir.VesselCd = mstContainer.VesselCd;
            yotEir.VesselNmJpn = msmVessles.VesselNmJpn;
            yotEir.ShippingCd = msmShippingLine.ShippingCd;
            yotEir.ShippingNmJpn = msmShippingLine.ShippingNmJpn;
            yotEir.CarrierJp = forwardingContainer.CarrierJp;
            yotEir.MovementPlaceNm = string.Format("〇〇ターミナル（{0}）", msmOperator.OperatorNmJpn);
            yotEir.GateInOutDt = DateTime.Now;
            yotEir.ContainerNo = forwardingContainer.ContainerNo;
            yotEir.ContainerType = forwardingContainer.ContainerType;
            yotEir.ContainerSize = forwardingContainer.ContainerSize;
            yotEir.ContainerHeight = forwardingContainer.ContainerHeight;
            yotEir.ImoNo = msmVessles.ImoNo;
            yotEir.SetReeferTemp = mstContainer.SetReeferTemp;
            yotEir.VoyageNo = mstContainer.VoyageNo;
            yotEir.TransportationDestination = mstContainer.TransportationDestination;
            yotEir.ReturnPreplace = mstContainer.ReturnPreplace;
            yotEir.RemarksGate = forwardingContainer.Remarks;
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
            yotEir.YardLocation = existWorkResut.LocationTo;
            yotEir.UserNm = forwardingContainer.LastUpdatedByCd;
            yotEir.DeleteFlg = 0;
            yotEir.CreateDt = DateTime.Now;
            yotEir.LastUpdatedByCd = forwardingContainer.LastUpdatedByCd;

            _context.Entry(yotEir).State = EntityState.Added;

            if (mstContainer != null)
            {
                mstContainer.InventoryStatus = InventoryStatus.GetStatusGateOutToOutOfManage(mstContainer.InventoryStatus);
                mstContainer.ContainerInfoId = Convert.ToInt32(forwardingContainer.ContainerInfoId);
                mstContainer.ContainerNo = forwardingContainer.ContainerNo;
                mstContainer.GateRemark = forwardingContainer.GateRemark;
                mstContainer.CarrierJp = forwardingContainer.CarrierJp;
                mstContainer.OverTop = forwardingContainer.OverTop;
                mstContainer.OverLengthAfter = forwardingContainer.OverLengthAfter;
                mstContainer.OverLengthFront = forwardingContainer.OverLengthFront;
                mstContainer.OverWideLeft = forwardingContainer.OverWideLeft;
                mstContainer.OverWideRight = forwardingContainer.OverWideRight;
                mstContainer.LastUpdatedByCd = forwardingContainer.LastUpdatedByCd;
                mstContainer.UpdateDt = DateTime.Now;
                _context.Entry(mstContainer).State = EntityState.Modified;
            }

            await UpdateOutManagementContainers(forwardingContainer.ContainerNo);

            await _context.SaveChangesAsync();
        }

        private async ValueTask<MstForwarding> FetchByForwardingIdAsync(int forwardingId)
        {
            return await _context.MstForwardings
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ForwardingId == forwardingId
                    && x.ForwardingDiv == 2);
        }

    }
}
