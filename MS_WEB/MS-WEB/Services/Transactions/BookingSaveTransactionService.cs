using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Pages.MS017;
using MS_WEB.Pages.MS019;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.User.OperatorCodes;

namespace MS_WEB.Services.Transactions
{
    public class BookingSaveTransactionService : IBookingSaveTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private readonly IDbContextFactory<AOMICTSContext> _factoryAomiCTST;
        private AomiMsContext _context;
        private AOMICTSContext _contextAomiCts;

        public BookingSaveTransactionService(IDbContextFactory<AomiMsContext> factory, IDbContextFactory<AOMICTSContext> factory2)
        {
            _factory = factory;
            _factoryAomiCTST = factory2;
        }

        public async ValueTask<int?> BookingInformationAsync(MstBooking booking, ContainerChanges containerChanges, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            int? bookingId = booking.BookingId;
            var originalBooking = await _context.MstBookings.FindAsync(bookingId);//TODO  2件以上はエラー？

            if (originalBooking is not null)
                await UpdateAsync(originalBooking, booking, userName);
            else
                bookingId = await CreateAsync(booking, userName);

            if (bookingId is not null)
                containerChanges.bookingId = bookingId;

            await SaveContainersChangesSync(containerChanges, userName);

            return bookingId;
        }

        private async ValueTask<int?> CreateAsync(MstBooking booking, string userName)
        {
            booking.DeleteFlg = 0;
            booking.LastUpdatedByCd = userName;
            booking.CreateDt = DateTime.Now;
            booking.UpdateDt = DateTime.Now;

            _context.Entry(booking).State = EntityState.Added;
            var count = await _context.SaveChangesAsync();
            if (count > 0)
                return booking.BookingId;

            return null;
        }

        private async ValueTask UpdateAsync(MstBooking originalBooking, MstBooking booking, string userName)
        {
            originalBooking.OperatorCd = booking.OperatorCd;
            originalBooking.OperatorNmJpn = booking.OperatorNmJpn;
            originalBooking.BookingNo = booking.BookingNo;
            originalBooking.PortScheduleId = booking.PortScheduleId;
            originalBooking.ShippingCd = booking.ShippingCd;
            originalBooking.ShippingNmJpn = booking.ShippingNmJpn;
            originalBooking.VesselCd = booking.VesselCd;
            originalBooking.VesselNmJpn = booking.VesselNmJpn;
            originalBooking.VoyageNo = booking.VoyageNo;
            originalBooking.Por = booking.Por;
            originalBooking.Pot = booking.Pot;
            originalBooking.Pol = booking.Pol;
            originalBooking.Pod = booking.Pod;
            originalBooking.FinalDestinationCd = booking.FinalDestinationCd;
            originalBooking.ShipperNm = booking.ShipperNm;
            originalBooking.HsCd = booking.HsCd;
            originalBooking.CommodityNmJpn = booking.CommodityNmJpn;
            originalBooking.PackageCd = booking.PackageCd;
            originalBooking.DsServiceCd = booking.DsServiceCd;
            originalBooking.LdServiceCd = booking.LdServiceCd;
            originalBooking.ForwarderNm = booking.ForwarderNm;
            originalBooking.ForwarderAddress = booking.ForwarderAddress;
            originalBooking.FreightformCd = booking.FreightformCd;
            originalBooking.CyoOrCyaFlg = booking.CyoOrCyaFlg;
            originalBooking.OnceLandFlg = booking.OnceLandFlg;
            originalBooking.CoastalTransportFlg = booking.CoastalTransportFlg;
            originalBooking.Remarks = booking.Remarks;
            originalBooking.RemarksAdd = booking.RemarksAdd;
            originalBooking.IsDummy = booking.IsDummy;
            originalBooking.CyOpenDate = booking.CyOpenDate;
            originalBooking.LastUpdatedByCd = userName;
            originalBooking.UpdateDt = DateTime.Now;
            originalBooking.ShipperAddr = booking.ShipperAddr;
            originalBooking.ConsigneeNm = booking.ConsigneeNm;
            originalBooking.ConsigneeAddr = booking.ConsigneeAddr;
            originalBooking.Quantity = booking.Quantity;
            originalBooking.CargoWeight = booking.CargoWeight;
            originalBooking.CargoWeightUnit = booking.CargoWeightUnit;
            originalBooking.FreightformCd = booking.FreightformCd;
            originalBooking.ShippingNmEng = booking.ShippingNmEng;
            originalBooking.Measurement = booking.Measurement;
            originalBooking.MeasurementUnit = booking.MeasurementUnit;
            originalBooking.DrayCd = booking.DrayCd;
            originalBooking.DrayNmJpn = booking.DrayNmJpn;

            _context.Entry(originalBooking).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask SaveContainersChangesSync(ContainerChanges containerChanges, string userName)
        {
            var editMsmContainerList = new List<MsmContainer>();
            var editMstContainerList = new List<MstContainer>();
            var editMstPermissionList = new List<MstPermission>();
            var beforeMsmContainers = await FetchAllBeforeMsmContainersAsync();
            var beforeMstContainers = await FetchByOperatorCdAsync(containerChanges._operatorCd);
            var beforeMstPermissions = await FetchAllBeforeMstPermissionsAsync();
            var deleteMstContainerList = beforeMstContainers.Where(c => c.BookingId == containerChanges.bookingId && c.DeleteFlg == 0).ToList();
            var deleteMstPermissionList = beforeMstPermissions.Where(p => p.BookingId == containerChanges.bookingId && p.DeleteFlg == 0).ToList();

            foreach (var editItem in containerChanges._containerDetailsList)
            {
                string? height = containerChanges._containerHeights.FirstOrDefault(c => c.CommonCd == editItem.ContainerType)?.Value2; // change value1 to value2
                #region MsmContainer ADD
                if (editItem.ContainerNo != null &&
                    false == beforeMsmContainers.Any(c => c.ContainerNo == editItem.ContainerNo && c.DeleteFlg == 0))
                {
                    MsmCommon? weight = containerChanges._containerWeights.FirstOrDefault(c => c.Value1 == editItem.ContainerSize && c.Value2 == editItem.ContainerType && c.Value3 == height);
                    var msmContainer = new MsmContainer
                    {
                        ContainerNo = editItem.ContainerNo,
                        ContainerSizeCd = editItem.ContainerSize,
                        ContainerTypeCd = editItem.ContainerType,
                        ContainerHeightCd = height,
                        TareWeight = decimal.TryParse(weight?.Value4, out var tw) ? tw : null,
                        MaxGrossWeight = decimal.TryParse(weight?.Value5, out var mgw) ? mgw : null,
                        ShippingCd = containerChanges._selectedShippingLine.ShippingCd,
                        LastUpdatedByCd = userName
                    };
                    editMsmContainerList.Add(msmContainer);
                }
                #endregion
                #region MstContainer ADD or MODIFY
                MstContainer? validatedContainer = beforeMstContainers.FirstOrDefault(c => c.ContainerInfoId == editItem.ContainerInfoId && c.DeleteFlg == 0);
                if (validatedContainer != null)
                {
                    if (validatedContainer.UpdateDt != editItem.UpdateDt)
                    {
                        //ERROR: 他のユーザにデータを更新された可能性があります。最新データを再取得してください。
                    }
                    await UpdateOMtoVY(validatedContainer.ContainerNo);
                }
                await UpdateVYtoOM(editItem.ContainerNo);

                string fullEmpty;//自社ピックでなく、Bookingが実入りの場合は実入り。それ以外は空として登録。
                if (containerChanges._selectValueFreightformCd == MS_WEB.Pages.MS019.EnumFreightformCd.E.ToString() ||
                    containerChanges._msmTerminals.Any(t => t.TerminalCd == editItem.PickupPlaceCd && t.OwnershipFlg == 1))
                {
                    fullEmpty = MS_WEB.Pages.MS019.EnumFreightformCd.E.ToString();
                }
                else
                {
                    fullEmpty = MS_WEB.Pages.MS019.EnumFreightformCd.F.ToString();
                }
                string inventoryStatus;
                if (containerChanges._msmTerminals.Any(t => t.TerminalCd == editItem.PickupPlaceCd && t.OwnershipFlg == 1))
                {
                    //自社ピック → ヤード内の空バン
                    inventoryStatus = InventoryStatus.ExportEmptyContainer.Code;
                }
                else
                {
                    //他社ピック → 搬入予定
                    inventoryStatus = InventoryStatus.ExportSchedule.Code;
                }
                var recordMstContainer = new MstContainer
                {
                    OperatorCd = containerChanges._operatorCd,
                    OperatorNmJpn = containerChanges._msmOperator.OperatorNmJpn,
                    ImpOrExp = 2,   // 輸出
                    VesselCd = containerChanges._selectedVessel.VesselCd,
                    VesselNmJpn = containerChanges._selectedVessel.VesselNmJpn,
                    VoyageNo = containerChanges._editValueVoyageNo,
                    PortScheduleId = containerChanges._mstPortschedule.PortScheduleId,
                    ShippingCd = containerChanges._selectedShippingLine.ShippingCd,
                    ShippingNmJpn = containerChanges._selectedShippingLine.ShippingNmJpn,
                    BookingId = containerChanges.bookingId,
                    FreightformCd = fullEmpty,
                    HsCd = containerChanges._selectedHsItem.HsCd,
                    PackageCd = containerChanges._selectValuePackageCd,
                    ContainerInfoId = editItem.ContainerInfoId,
                    ContainerSize = editItem.ContainerSize,
                    ContainerType = editItem.ContainerType,
                    ContainerHeight = height,
                    ContainerNo = editItem.ContainerNo,
                    DangerFlg = editItem.DangerFlg,
                    DangerImdg1 = editItem.DangerImdg1,
                    DangerImdg2 = editItem.DangerImdg2,
                    DangerImdg3 = editItem.DangerImdg3,
                    DangerImdg4 = editItem.DangerImdg4,
                    DangerImdg5 = editItem.DangerImdg5,
                    RankCd = editItem.RankCd,
                    DangerUn1 = editItem.DangerUn1,
                    DangerUn2 = editItem.DangerUn2,
                    DangerUn3 = editItem.DangerUn3,
                    DangerUn4 = editItem.DangerUn4,
                    DangerUn5 = editItem.DangerUn5,
                    SpecialRemarksCd = editItem.SpecialRemarksCd,
                    VentOpenRate = containerChanges._selectVentOpenRate,
                    AmountOfVentilation = containerChanges._selectAmountOfVentilation,
                    GrossWeight = editItem.GrossWeight,
                    RefFlg = editItem.RefFlg,
                    CurrentReeferTemp = editItem.CurrentReeferTemp,
                    CurrentReeferUnit = editItem.CurrentReeferUnit,
                    Precool = editItem.Precool,
                    AsDryFlg = editItem.AsDryFlg,
                    OverSizeFlg = editItem.OverSizeFlg,
                    OverTop = editItem.OverTop,
                    OverLengthFront = editItem.OverLengthFront,
                    OverLengthAfter = editItem.OverLengthAfter,
                    OverWideLeft = editItem.OverWideLeft,
                    OverWideRight = editItem.OverWideRight,
                    CarrierJp = editItem.CarrierJp,
                    ReturnPlaceCd = editItem.ReturnPlaceCd,
                    PickupPlaceCd = editItem.PickupPlaceCd,
                    Movement = editItem.Movement,
                    PreEmplacementDate = editItem.PreEmplacementDate,
                    VanFlg = editItem.VanFlg,
                    AdministratorChange = 0,
                    InventoryStatus = inventoryStatus,
                    LastUpdatedByCd = userName,
                };
                editMstContainerList.Add(recordMstContainer);
                deleteMstContainerList.RemoveAll(c => c.ContainerInfoId == recordMstContainer.ContainerInfoId);
                #endregion
                #region MstPermission ADD or MODIFY
                MstPermission? updatePermission = beforeMstPermissions.FirstOrDefault(p => p.ContainerInfoId == editItem.ContainerInfoId);

                var saveMstPermission = new MstPermission
                {
                    ContainerNo = editItem.ContainerNo,
                    ContainerInfoId = editItem.ContainerInfoId,
                    BookingId = containerChanges.bookingId,
                    BookingNo = containerChanges._editValueBookingNo,
                    PortScheduleId = containerChanges._mstPortschedule.PortScheduleId,
                    ImpOrExp = 2,   // 輸出
                    PickDt = editItem.PickDt,
                    GateInDate = editItem.GateInDate,
                    LastUpdatedByCd = userName
                };

                if (updatePermission is not null)
                {
                    saveMstPermission.PermitId = updatePermission.PermitId;
                    saveMstPermission.UpdateDt = updatePermission.UpdateDt;
                }

                editMstPermissionList.Add(saveMstPermission);
                deleteMstPermissionList.RemoveAll(p => p.ContainerInfoId == saveMstPermission.ContainerInfoId);
                #endregion
            }

            List<int> containerInfoIdList = new List<int>();

            var containerInfoIdForPermission = deleteMstPermissionList.FindContainerInfoId();
            var containerInfoIdForContainer = deleteMstContainerList.CreateContainerInfoIdList();

            containerInfoIdList.AddRange(containerInfoIdForContainer);
            containerInfoIdList.AddRange(containerInfoIdForPermission);

            var yotResult = await FetchYotWorkResultByContainerInfoIdAsync(containerInfoIdList);

            await SaveMstPermissionAsync(editMstPermissionList);
            #region MstPermission DELETE
            foreach (var deleteMstPermission in deleteMstPermissionList)
            {
                if (yotResult.Any(r => r.ContainerInfoId == deleteMstPermission.ContainerInfoId)) continue;
                deleteMstPermission.UpdateDt = DateTime.Now;
                await DeleteMstPermissionAsync(deleteMstPermission);
            }
            #endregion

            await SaveMsmContainerAsync(editMsmContainerList);
            await MS019SaveAsync(editMstContainerList);
            #region Yot Yard Modify
            //await UpdateYotYard(editMstContainerList);
            #endregion
            #region MstContainer DELETE
            foreach (var deleteMstContainer in deleteMstContainerList)
            {
                if (yotResult.Any(r => r.ContainerInfoId == deleteMstContainer.ContainerInfoId)) continue;
                //await UpdateYotYardByYorWorkResult(deleteMstContainer, yotResult);
                deleteMstContainer.UpdateDt = DateTime.Now;
                await UpdateOMtoVY(deleteMstContainer.ContainerNo);
                await DeleteMstContainersAsync(deleteMstContainer);
            }
            #endregion
        }

        //private async ValueTask UpdateYotYardByYorWorkResult(MstContainer mstContainer, List<YotWorkResult> yotResult)
        //{
        //    var yotYard = await FetchYotYardByContainerInfoId(mstContainer.ContainerInfoId);
        //    if (yotYard != null)
        //    {
        //        var yotWorkResult = yotResult.Where(x => x.ContainerNo == mstContainer.ContainerNo).OrderByDescending(x => x.WorkEndDt).FirstOrDefault();
        //        if (yotWorkResult != null)
        //        {
        //            yotYard.ContainerInfoId = yotWorkResult.ContainerInfoId;
        //            yotYard.UpdateDt = DateTime.Now;

        //            _context.Entry(yotYard).State = EntityState.Modified;
        //        }
        //    }
        //    await _context.SaveChangesAsync();
        //}

        //private async ValueTask<YotYard> FetchYotYardByContainerInfoId(int containerInfoId)
        //{
        //    return await _context.YotYards
        //        .AsNoTracking()
        //        .SingleOrDefaultAsync(x =>
        //            x.DeleteFlg == 0
        //            && x.ContainerInfoId == containerInfoId);
        //}

        //private async ValueTask<YotYard?> FetchByStockContainerInfoId(int containerInfoId)
        //{
        //    var status = "S";

        //    return await _context.YotYards
        //        .AsNoTracking()
        //        .SingleOrDefaultAsync(y =>
        //            y.DeleteFlg == 0
        //            && y.ContainerInfoId == containerInfoId
        //            && y.StackStatus == status);
        //}

        private async ValueTask DeleteMstPermissionAsync(MstPermission permission)
        {
            var originalPermission = await _context.MstPermissions
                .FirstOrDefaultAsync(c => c.ContainerInfoId == permission.ContainerInfoId
                && c.DeleteFlg == 0);
            if (originalPermission is null) return;

            originalPermission.DeleteFlg = 1;
            originalPermission.UpdateDt = DateTime.Now;
            _context.Entry(originalPermission).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask DeleteMstContainersAsync(MstContainer container)
        {
            var result = await TryGetMstContainerAsync(container);
            if (!result.sameDataExists)
                return;

            var deletedContainer = result.currentContainer;
            //var yotYard = await FetchByStockContainerInfoId(deletedContainer.ContainerInfoId);
            var ctstWorkResults = await FetchCtstWorkResultByContainerNoAsync(deletedContainer.ContainerNo, deletedContainer.VesselCd, deletedContainer.VoyageNo);
            var ctstWorkSchedules = await FetchCtstWorkScheduleByContainerNoAsync(deletedContainer.ContainerNo, deletedContainer.VesselCd, deletedContainer.VoyageNo);

            //在庫コンテナの場合のみ
            if (ctstWorkResults.Any() || ctstWorkSchedules.Any())
            {
                deletedContainer.PortScheduleId = 0;
                deletedContainer.BookingId = 0;
                deletedContainer.InventoryStatus = InventoryStatus.VanpoolStockContainer.Code;
            }

            deletedContainer.DeleteFlg = 1;
            deletedContainer.UpdateDt = DateTime.Now;

            _context.Entry(deletedContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstContainer? currentContainer)> TryGetMstContainerAsync(MstContainer container)
        {
            var targetContainer = await _context.MstContainers.FindAsync(container.ContainerInfoId);
            return (targetContainer is not null, targetContainer);
        }

        private async ValueTask SaveMstPermissionAsync(List<MstPermission> permissions)
        {
            foreach (var permission in permissions)
                await SaveMstPermissionAsync(permission);
        }

        private async ValueTask SaveMstPermissionAsync(MstPermission permission)
        {
            var result = await TryGetPermissionAsync(permission);
            if (result.sameDataExists)
                await UpdateMstPermissionAsync(result.currentPermission, permission);
            else
                await CreateMstPermissionAsync(permission);
        }

        private async ValueTask CreateMstPermissionAsync(MstPermission permission)
        {
            permission.DeleteFlg = 0;
            permission.CreateDt = DateTime.Now;
            permission.UpdateDt = DateTime.Now;

            _context.Entry(permission).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstPermissionAsync(MstPermission? currentPermission, MstPermission editedPermission)
        {
            await ValidatePermissionAsync(editedPermission);

            currentPermission.ContainerNo = editedPermission.ContainerNo;
            currentPermission.ContainerInfoId = editedPermission.ContainerInfoId;
            currentPermission.BookingId = editedPermission.BookingId;
            currentPermission.BookingNo = editedPermission.BookingNo;
            currentPermission.ImpOrExp = editedPermission.ImpOrExp;
            currentPermission.PickDt = editedPermission.PickDt;
            currentPermission.GateInDate = editedPermission.GateInDate;
            currentPermission.LastUpdatedByCd = editedPermission.LastUpdatedByCd;
            currentPermission.UpdateDt = DateTime.Now;

            _context.Entry(currentPermission).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask ValidatePermissionAsync(MstPermission mstPermission)
        {
            if (!await HasSamePermissionAsync(mstPermission.PermitId, mstPermission.UpdateDt))
                throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
        }

        private async ValueTask<bool> HasSamePermissionAsync(int permitId, DateTime? updateDt)
        {
            bool result = await _context.MstPermissions
                .AsNoTracking()
                .AnyAsync(x =>
                    x.PermitId == permitId
                    && x.UpdateDt == updateDt);
            return result;
        }

        private async ValueTask<(bool sameDataExists, MstPermission? currentPermission)> TryGetPermissionAsync(MstPermission permission)
        {
            var targetPermission = await _context.MstPermissions.FindAsync(permission.PermitId);
            return (targetPermission is not null, targetPermission);
        }

        private async ValueTask MS019SaveAsync(List<MstContainer> containers)
        {
            var updateContainers = new Dictionary<MstContainer, MstContainer>();
            var createContainers = new List<MstContainer>();
            var saveConatinersList = new List<MstContainer>();
            foreach (var container in containers)
            {
                var originalContainer = _context.MstContainers
                    .Where(c => c.ContainerInfoId == container.ContainerInfoId
                    && c.DeleteFlg == 0);

                if (User.CannotQueryAcrossOperators(container.OperatorCd))
                    originalContainer = originalContainer.Where(x => x.OperatorCd == container.OperatorCd);

                var containerInfo = await originalContainer.FirstOrDefaultAsync();

                if (containerInfo is not null)
                    updateContainers.Add(containerInfo, container);
                else
                    createContainers.Add(container);
            }
            await MS019UpdateAsync(updateContainers);
            await MS019CreateAsync(createContainers);
        }

        private async ValueTask MS019CreateAsync(List<MstContainer> containers)
        {
            foreach (var container in containers)
            {
                container.LastUpdatedByCd = container.LastUpdatedByCd;
                container.CreateDt = DateTime.Now;
                container.UpdateDt = DateTime.Now;
                container.DeleteFlg = 0;

                _context.Entry(container).State = EntityState.Added;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask MS019UpdateAsync(Dictionary<MstContainer, MstContainer> ContainerPairs)
        {
            foreach (var item in ContainerPairs)
            {
                MstContainer currentContainer = item.Key;
                MstContainer editedContainer = item.Value;
                //TODO:
                currentContainer.LastUpdatedByCd = editedContainer.LastUpdatedByCd;
                currentContainer.OperatorCd = editedContainer.OperatorCd;
                currentContainer.OperatorNmJpn = editedContainer.OperatorNmJpn;
                currentContainer.ImpOrExp = editedContainer.ImpOrExp;
                currentContainer.VesselCd = editedContainer.VesselCd;
                currentContainer.VesselNmJpn = editedContainer.VesselNmJpn;
                currentContainer.VoyageNo = editedContainer.VoyageNo;
                currentContainer.PortScheduleId = editedContainer.PortScheduleId;
                currentContainer.ShippingCd = editedContainer.ShippingCd;
                currentContainer.ShippingNmJpn = editedContainer.ShippingNmJpn;
                currentContainer.BookingId = editedContainer.BookingId;
                currentContainer.FreightformCd = editedContainer.FreightformCd;
                currentContainer.HsCd = editedContainer.HsCd;
                currentContainer.PackageCd = editedContainer.PackageCd;
                currentContainer.ContainerInfoId = editedContainer.ContainerInfoId;
                currentContainer.ContainerSize = editedContainer.ContainerSize;
                currentContainer.ContainerType = editedContainer.ContainerType;
                currentContainer.ContainerHeight = editedContainer.ContainerHeight;
                currentContainer.ContainerNo = editedContainer.ContainerNo;
                currentContainer.DangerFlg = editedContainer.DangerFlg;
                currentContainer.DangerImdg1 = editedContainer.DangerImdg1;
                currentContainer.DangerImdg2 = editedContainer.DangerImdg2;
                currentContainer.DangerImdg3 = editedContainer.DangerImdg3;
                currentContainer.DangerImdg4 = editedContainer.DangerImdg4;
                currentContainer.DangerImdg5 = editedContainer.DangerImdg5;
                currentContainer.RankCd = editedContainer.RankCd;
                currentContainer.DangerUn1 = editedContainer.DangerUn1;
                currentContainer.DangerUn2 = editedContainer.DangerUn2;
                currentContainer.DangerUn3 = editedContainer.DangerUn3;
                currentContainer.DangerUn4 = editedContainer.DangerUn4;
                currentContainer.DangerUn5 = editedContainer.DangerUn5;
                currentContainer.SpecialRemarksCd = editedContainer.SpecialRemarksCd;
                currentContainer.VentOpenRate = editedContainer.VentOpenRate;
                currentContainer.AmountOfVentilation = editedContainer.AmountOfVentilation;
                currentContainer.VentilatorOpeningDiv = editedContainer.VentilatorOpeningDiv;
                currentContainer.GrossWeight = editedContainer.GrossWeight;
                currentContainer.RefFlg = editedContainer.RefFlg;
                currentContainer.CurrentReeferTemp = editedContainer.CurrentReeferTemp;
                currentContainer.CurrentReeferUnit = editedContainer.CurrentReeferUnit;
                currentContainer.Precool = editedContainer.Precool;
                currentContainer.AsDryFlg = editedContainer.AsDryFlg;
                currentContainer.OverSizeFlg = editedContainer.OverSizeFlg;
                currentContainer.OverTop = editedContainer.OverTop;
                currentContainer.OverLengthFront = editedContainer.OverLengthFront;
                currentContainer.OverLengthAfter = editedContainer.OverLengthAfter;
                currentContainer.OverWideLeft = editedContainer.OverWideLeft;
                currentContainer.OverWideRight = editedContainer.OverWideRight;
                currentContainer.CarrierJp = editedContainer.CarrierJp;
                currentContainer.ReturnPlaceCd = editedContainer.ReturnPlaceCd;
                currentContainer.PickupPlaceCd = editedContainer.PickupPlaceCd;
                currentContainer.Movement = editedContainer.Movement;
                currentContainer.PreEmplacementDate = editedContainer.PreEmplacementDate;
                currentContainer.VanFlg = editedContainer.VanFlg;
                currentContainer.AdministratorChange = editedContainer.AdministratorChange;
                currentContainer.InventoryStatus = editedContainer.InventoryStatus;
                currentContainer.StowReqCd = editedContainer.StowReqCd;
                currentContainer.DeleteFlg = 0;
                currentContainer.UpdateDt = DateTime.Now;

                _context.Entry(currentContainer).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask SaveMsmContainerAsync(List<MsmContainer> containers)
        {
            var updateContainers = new Dictionary<MsmContainer, MsmContainer>();
            var createContainers = new List<MsmContainer>();
            foreach (var container in containers)
            {
                var result = await TryGetContainerAsync(container);
                if (result.sameDataExists)
                    updateContainers.Add(result.currentContainer, container);
                else
                    createContainers.Add(container);
            }
            await UpdateMsmContainersAsync(updateContainers);
            await CreateMsmContainerAsync(createContainers);
        }

        private async ValueTask CreateMsmContainerAsync(List<MsmContainer> containers)
        {
            foreach (var container in containers)
            {
                //TODO:
                container.LastUpdatedByCd = container.LastUpdatedByCd;
                container.DeleteFlg = 0;
                container.CreateDt = DateTime.Now;
                container.UpdateDt = DateTime.Now;

                _context.Entry(container).State = EntityState.Added;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMsmContainersAsync(Dictionary<MsmContainer, MsmContainer> ContainerPairs)
        {
            foreach (var item in ContainerPairs)
            {
                MsmContainer currentContainer = item.Key;
                MsmContainer editedContainer = item.Value;
                //TODO:
                currentContainer.LastUpdatedByCd = editedContainer.LastUpdatedByCd;
                currentContainer.ContainerNo = editedContainer.ContainerNo;
                currentContainer.ContainerSizeCd = editedContainer.ContainerSizeCd;
                currentContainer.ContainerTypeCd = editedContainer.ContainerTypeCd;
                currentContainer.ContainerHeightCd = editedContainer.ContainerHeightCd;
                currentContainer.TareWeight = editedContainer.TareWeight;
                currentContainer.MaxGrossWeight = editedContainer.MaxGrossWeight;
                currentContainer.ShippingCd = editedContainer.ShippingCd;
                currentContainer.DeleteFlg = 0;
                currentContainer.CreateDt = DateTime.Now;
                currentContainer.UpdateDt = DateTime.Now;

                _context.Entry(currentContainer).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmContainer? currentContainer)> TryGetContainerAsync(MsmContainer container)
        {
            var targetContainer = await _context.MsmContainers.FindAsync(container.ContainerNo);
            return (targetContainer is not null, targetContainer);
        }

        //private async ValueTask UpdateYotYard(List<MstContainer> mstContainersList)
        //{
        //    if (mstContainersList.Count == 0 || mstContainersList == null) return;
        //    var yotYard = new YotYard();
        //    foreach (var item in mstContainersList)
        //    {
        //        yotYard = await _context.YotYards
        //            .Where(y =>
        //                y.DeleteFlg == 0
        //                && y.ContainerNo == item.ContainerNo)
        //            .OrderByDescending(y => y.ContainerInfoId)
        //            .FirstOrDefaultAsync();

        //        if (yotYard != null)
        //        {
        //            yotYard.ContainerInfoId = item.ContainerInfoId;
        //            yotYard.UpdateDt = DateTime.Now;
        //            _context.Entry(yotYard).State = EntityState.Modified;
        //        }
        //    }
        //    await _context.SaveChangesAsync();
        //}

        private async ValueTask UpdateOMtoVY(string? containerNo)
        {
            if (string.IsNullOrEmpty(containerNo)) return;

            var codeList = InventoryStatus.OutOfManageCodeList();
            var mstContainers = _context.MstContainers
                .Where(c => c.DeleteFlg == 0
                && c.ContainerNo == containerNo
                && codeList.Any(code => code == c.InventoryStatus)
                && c.ManagementFlg != 1);
            foreach (var container in mstContainers)
            {
                container.InventoryStatus = InventoryStatus.ExportEmptyContainer.Code;
                container.ManagementFlg = null;
                _context.Entry(container).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateVYtoOM(string? containerNo)
        {
            if (string.IsNullOrEmpty(containerNo)) return;

            var codeList = InventoryStatus.EmptyInYardCodeList();
            var mstContainers = _context.MstContainers
                .Where(c => c.DeleteFlg == 0
                && c.ContainerNo == containerNo
                && codeList.Any(code => code == c.InventoryStatus));
            foreach (var container in mstContainers)
            {
                container.InventoryStatus = InventoryStatus.GetStatusGateOutToOutOfManage(container.InventoryStatus);
                container.ManagementFlg = null;
                _context.Entry(container).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask<List<MsmContainer>> FetchAllBeforeMsmContainersAsync()
        {
            return await _context.MsmContainers
                .AsNoTracking()
                .Where(msmContainer => msmContainer.DeleteFlg == 0)
                .ToListAsync();
        }

        private async ValueTask<List<YotWorkResult>> FetchYotWorkResultByContainerInfoIdAsync(List<int> containerInfoIdList)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(r =>
                    r.DeleteFlg == 0
                    && containerInfoIdList.Contains(r.ContainerInfoId.GetValueOrDefault()))
                .ToListAsync();
        }

        private async ValueTask<List<MstPermission>> FetchAllBeforeMstPermissionsAsync()
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(mstPermission => mstPermission.DeleteFlg == 0)
                .ToListAsync();
        }

        private async ValueTask<List<MstContainer>> FetchByOperatorCdAsync(string operatorCd)
        {
            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer => mstContainer.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainers.ToListAsync();
        }

        private async ValueTask<List<MstContainer>> FetchByBookingIdAndOperatorCdAsync(int? bookingId, string operatorCd)
        {
            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer =>
                    mstContainer.BookingId == bookingId &&
                    mstContainer.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainers.ToListAsync();
        }

        private async ValueTask<List<MstPermission>> FetchMstPermissionsByBookingIdAsync(int? bookingId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(mstPermission =>
                    mstPermission.BookingId == bookingId &&
                    mstPermission.DeleteFlg == 0)
                .ToListAsync();
        }

        private async ValueTask<MstPermission> FetchMstPermissionByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(mstPermission =>
                    mstPermission.ContainerInfoId == containerInfoId &&
                    mstPermission.DeleteFlg == 0)
                .FirstOrDefaultAsync();
        }

        private async ValueTask<List<CtstWorkResult>> FetchCtstWorkResultByContainerNoAsync(string containerNo, string vesselCd, string voyageNo)
        {
            return _contextAomiCts.CtstWorkResults
                .AsNoTracking()
                .Where(c =>
                    c.ContainerNo == containerNo
                    && c.VesselId == vesselCd
                    && c.LdVoyageNo == voyageNo)
                .ToList();
        }

        private async ValueTask<List<CtstWorkSchedule>> FetchCtstWorkScheduleByContainerNoAsync(string containerNo, string vesselCd, string voyageNo)
        {
            return _contextAomiCts.CtstWorkSchedules
                .AsNoTracking()
                .Where(c =>
                    c.ContainerNo == containerNo
                    && c.VesselId == vesselCd
                    && c.LdVoyageNo == voyageNo)
                .ToList();
        }

        private async ValueTask SaveMstContainerAsync(MstContainer mstContainer)
        {
            var result = await TryGetMstContainerAsync(mstContainer);
            if (result.sameDataExists)
                await UpdateMstContainerAsync(result.currentContainer, mstContainer);
            else
                await CreateMstContainerAsync(mstContainer);
        }

        private async ValueTask CreateMstContainerAsync(MstContainer container)
        {
            container.LastUpdatedByCd = container.LastUpdatedByCd;
            container.CreateDt = DateTime.Now;
            container.UpdateDt = DateTime.Now;
            container.DeleteFlg = 0;

            _context.Entry(container).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerAsync(MstContainer currentContainer, MstContainer editedContainer)
        {
            currentContainer.LastUpdatedByCd = editedContainer.LastUpdatedByCd;
            currentContainer.OperatorCd = editedContainer.OperatorCd;
            currentContainer.OperatorNmJpn = editedContainer.OperatorNmJpn;
            currentContainer.ImpOrExp = editedContainer.ImpOrExp;
            currentContainer.VesselCd = editedContainer.VesselCd;
            currentContainer.VesselNmJpn = editedContainer.VesselNmJpn;
            currentContainer.VoyageNo = editedContainer.VoyageNo;
            currentContainer.PortScheduleId = editedContainer.PortScheduleId;
            currentContainer.ShippingCd = editedContainer.ShippingCd;
            currentContainer.ShippingNmJpn = editedContainer.ShippingNmJpn;
            currentContainer.BookingId = editedContainer.BookingId;
            currentContainer.FreightformCd = editedContainer.FreightformCd;
            currentContainer.HsCd = editedContainer.HsCd;
            currentContainer.PackageCd = editedContainer.PackageCd;
            currentContainer.ContainerInfoId = editedContainer.ContainerInfoId;
            currentContainer.ContainerSize = editedContainer.ContainerSize;
            currentContainer.ContainerType = editedContainer.ContainerType;
            currentContainer.ContainerHeight = editedContainer.ContainerHeight;
            currentContainer.ContainerNo = editedContainer.ContainerNo;
            currentContainer.DangerFlg = editedContainer.DangerFlg;
            currentContainer.DangerImdg1 = editedContainer.DangerImdg1;
            currentContainer.DangerImdg2 = editedContainer.DangerImdg2;
            currentContainer.DangerImdg3 = editedContainer.DangerImdg3;
            currentContainer.DangerImdg4 = editedContainer.DangerImdg4;
            currentContainer.DangerImdg5 = editedContainer.DangerImdg5;
            currentContainer.DangerImdg6 = editedContainer.DangerImdg6;
            currentContainer.DangerImdg7 = editedContainer.DangerImdg7;
            currentContainer.DangerImdg8 = editedContainer.DangerImdg8;
            currentContainer.DangerImdg9 = editedContainer.DangerImdg9;
            currentContainer.DangerImdg10 = editedContainer.DangerImdg10;
            currentContainer.RankCd = editedContainer.RankCd;
            currentContainer.DangerUn1 = editedContainer.DangerUn1;
            currentContainer.DangerUn2 = editedContainer.DangerUn2;
            currentContainer.DangerUn3 = editedContainer.DangerUn3;
            currentContainer.DangerUn4 = editedContainer.DangerUn4;
            currentContainer.DangerUn5 = editedContainer.DangerUn5;
            currentContainer.DangerUn6 = editedContainer.DangerUn6;
            currentContainer.DangerUn7 = editedContainer.DangerUn7;
            currentContainer.DangerUn8 = editedContainer.DangerUn8;
            currentContainer.DangerUn9 = editedContainer.DangerUn9;
            currentContainer.DangerUn10 = editedContainer.DangerUn10;
            currentContainer.SpecialRemarksCd = editedContainer.SpecialRemarksCd;
            currentContainer.VentOpenRate = editedContainer.VentOpenRate;
            currentContainer.AmountOfVentilation = editedContainer.AmountOfVentilation;
            currentContainer.GrossWeight = editedContainer.GrossWeight;
            currentContainer.RefFlg = editedContainer.RefFlg;
            currentContainer.CurrentReeferTemp = editedContainer.CurrentReeferTemp;
            currentContainer.CurrentReeferUnit = editedContainer.CurrentReeferUnit;
            currentContainer.Precool = editedContainer.Precool;
            currentContainer.AsDryFlg = editedContainer.AsDryFlg;
            currentContainer.OverSizeFlg = editedContainer.OverSizeFlg;
            currentContainer.OverTop = editedContainer.OverTop;
            currentContainer.OverLengthFront = editedContainer.OverLengthFront;
            currentContainer.OverLengthAfter = editedContainer.OverLengthAfter;
            currentContainer.OverWideLeft = editedContainer.OverWideLeft;
            currentContainer.OverWideRight = editedContainer.OverWideRight;
            currentContainer.CarrierJp = editedContainer.CarrierJp;
            currentContainer.ReturnPlaceCd = editedContainer.ReturnPlaceCd;
            currentContainer.PickupPlaceCd = editedContainer.PickupPlaceCd;
            currentContainer.Movement = editedContainer.Movement;
            currentContainer.PreEmplacementDate = editedContainer.PreEmplacementDate;
            currentContainer.VanFlg = editedContainer.VanFlg;
            currentContainer.AdministratorChange = editedContainer.AdministratorChange;
            currentContainer.InventoryStatus = editedContainer.InventoryStatus;
            currentContainer.StowReqCd = editedContainer.StowReqCd;
            currentContainer.DeleteFlg = 0;
            currentContainer.UpdateDt = DateTime.Now;
            currentContainer.Pol = editedContainer.Pol;
            currentContainer.Pod = editedContainer.Pod;
            currentContainer.Pot = editedContainer.Pot;
            currentContainer.FinalDestinationCd = editedContainer.FinalDestinationCd;
            currentContainer.Remarks = editedContainer.Remarks;
            currentContainer.VanIsSeq = editedContainer.VanIsSeq;

            _context.Entry(currentContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask<int?> MS017BookingInformationAsync(MstBooking booking, BookingContainerChanges bookingContainerChanges, string userName)
        {
            _context = await _factory.CreateDbContextAsync();
            _contextAomiCts = await _factoryAomiCTST.CreateDbContextAsync();

            int? bookingId = booking.BookingId;
            var originalBooking = await _context.MstBookings.FindAsync(bookingId);//TODO  2件以上はエラー？

            if (originalBooking is not null)
                await UpdateAsync(originalBooking, booking, userName);
            else
                bookingId = await CreateAsync(booking, userName);

            if (bookingId is not null)
                bookingContainerChanges.BookingId = bookingId;

            await SaveBookingContainersChangeAsync(bookingContainerChanges, userName);

            return bookingId;
        }

        private async ValueTask SaveBookingContainersChangeAsync(BookingContainerChanges containerChanges, string userName)
        {
            //var editMsmContainerList = new List<MsmContainer>();
            var editMstContainerList = new List<MstContainer>();
            var editMstPermissionList = new List<MstPermission>();
            //var beforeMsmContainers = await FetchAllBeforeMsmContainersAsync();
            //var beforeMstContainers = await FetchByOperatorCdAsync(containerChanges.OperatorCd);
            //var beforeMstPermissions = await FetchAllBeforeMstPermissionsAsync();
            //var deleteMstContainerList = beforeMstContainers.Where(c => c.BookingId == containerChanges.BookingId && c.DeleteFlg == 0).ToList();
            //var deleteMstPermissionList = beforeMstPermissions.Where(p => p.BookingId == containerChanges.BookingId && p.DeleteFlg == 0).ToList();
            var deleteMstContainerList = await FetchByBookingIdAndOperatorCdAsync(containerChanges.BookingId, containerChanges.OperatorCd);
            var deleteMstPermissionList = await FetchMstPermissionsByBookingIdAsync(containerChanges.BookingId);

            foreach (var editItem in containerChanges.ContainerDetailsList)
            {
                string? height = containerChanges.ContainerHeightList.FirstOrDefault(c => c.CommonCd == editItem.ContainerType)?.Value2; // change value1 to value2
                #region MsmContainer ADD
                //if (editItem.ContainerNo != null &&
                //    false == beforeMsmContainers.Any(c => c.ContainerNo == editItem.ContainerNo && c.DeleteFlg == 0))
                //{
                //    MsmCommon? weight = containerChanges.ContainerWeightList.FirstOrDefault(c => c.Value1 == editItem.ContainerSize && c.Value2 == editItem.ContainerType && c.Value3 == height);
                //    var msmContainer = new MsmContainer
                //    {
                //        ContainerNo = editItem.ContainerNo,
                //        ContainerSizeCd = editItem.ContainerSize,
                //        ContainerTypeCd = editItem.ContainerType,
                //        ContainerHeightCd = height,
                //        TareWeight = decimal.TryParse(weight?.Value4, out var tw) ? tw : null,
                //        MaxGrossWeight = decimal.TryParse(weight?.Value5, out var mgw) ? mgw : null,
                //        ShippingCd = containerChanges.SelectedShippingLine.ShippingCd,
                //        LastUpdatedByCd = userName
                //    };
                //    editMsmContainerList.Add(msmContainer);
                //}
                #endregion
                #region MstContainer ADD or MODIFY
                //MstContainer? validatedContainer = beforeMstContainers.FirstOrDefault(c => c.ContainerInfoId == editItem.ContainerInfoId && c.DeleteFlg == 0);
                //if (validatedContainer != null)
                //{
                //    if (validatedContainer.UpdateDt != editItem.UpdateDt)
                //    {
                //        //ERROR: 他のユーザにデータを更新された可能性があります。最新データを再取得してください。
                //    }
                //    await UpdateOMtoVY(validatedContainer.ContainerNo);
                //}
                //await UpdateVYtoOM(editItem.ContainerNo);

                //string fullEmpty;//自社ピックでなく、Bookingが実入りの場合は実入り。それ以外は空として登録。
                //if (containerChanges.SelectValueFreightformCd == MS_WEB.Pages.MS017.EnumFreightformCd.E.ToString() ||
                //    containerChanges.MsmTerminalList.Any(t => t.TerminalCd == editItem.PickupPlaceCd && t.OwnershipFlg == 1))
                //{
                //    fullEmpty = MS_WEB.Pages.MS017.EnumFreightformCd.E.ToString();
                //}
                //else
                //{
                //    fullEmpty = MS_WEB.Pages.MS017.EnumFreightformCd.F.ToString();
                //}

                string inventoryStatus;
                if (containerChanges.MsmTerminalList.Any(t => t.TerminalCd == editItem.PickupPlaceCd && t.OwnershipFlg == 1))
                {
                    //自社ピック → ヤード内の空バン
                    inventoryStatus = InventoryStatus.ExportEmptyContainer.Code;
                }
                else
                {
                    //他社ピック → 搬入予定
                    inventoryStatus = InventoryStatus.ExportSchedule.Code;
                }
                var recordMstContainer = new MstContainer
                {
                    OperatorCd = containerChanges.OperatorCd,
                    OperatorNmJpn = containerChanges.MsmOperator.OperatorNmJpn,
                    ImpOrExp = 2,   // 輸出
                    VesselCd = containerChanges.SelectedVessel.VesselCd,
                    VesselNmJpn = containerChanges.SelectedVessel.VesselNmJpn,
                    VoyageNo = containerChanges.EditValueVoyageNo,
                    PortScheduleId = containerChanges.MstPortschedule.PortScheduleId,
                    ShippingCd = containerChanges.SelectedShippingLine.ShippingCd,
                    ShippingNmJpn = containerChanges.SelectedShippingLine.ShippingNmJpn,
                    BookingId = containerChanges.BookingId,
                    FreightformCd = editItem.FreightformCd,
                    HsCd = containerChanges.SelectedHsItem.HsCd,
                    PackageCd = containerChanges.SelectValuePackageCd,
                    ContainerInfoId = editItem.ContainerInfoId,
                    ContainerSize = editItem.ContainerSize,
                    ContainerType = editItem.ContainerType,
                    ContainerHeight = height,
                    ContainerNo = editItem.ContainerNo,
                    DangerFlg = editItem.DangerFlg,
                    DangerImdg1 = editItem.DangerImdg1,
                    DangerImdg2 = editItem.DangerImdg2,
                    DangerImdg3 = editItem.DangerImdg3,
                    DangerImdg4 = editItem.DangerImdg4,
                    DangerImdg5 = editItem.DangerImdg5,
                    DangerImdg6 = editItem.DangerImdg6,
                    DangerImdg7 = editItem.DangerImdg7,
                    DangerImdg8 = editItem.DangerImdg8,
                    DangerImdg9 = editItem.DangerImdg9,
                    DangerImdg10 = editItem.DangerImdg10,
                    RankCd = editItem.RankCd,
                    DangerUn1 = editItem.DangerUn1,
                    DangerUn2 = editItem.DangerUn2,
                    DangerUn3 = editItem.DangerUn3,
                    DangerUn4 = editItem.DangerUn4,
                    DangerUn5 = editItem.DangerUn5,
                    DangerUn6 = editItem.DangerUn6,
                    DangerUn7 = editItem.DangerUn7,
                    DangerUn8 = editItem.DangerUn8,
                    DangerUn9 = editItem.DangerUn9,
                    DangerUn10 = editItem.DangerUn10,
                    SpecialRemarksCd = editItem.SpecialRemarksCd,
                    VentOpenRate = editItem.VentOpenRate,
                    AmountOfVentilation = editItem.AmountOfVentilation,
                    GrossWeight = editItem.GrossWeight,
                    RefFlg = editItem.RefFlg,
                    SetReeferTemp = editItem.SetReeferTemp,
                    SetReeferUnit = editItem.SetReeferUnit,
                    Precool = editItem.Precool,
                    AsDryFlg = editItem.AsDryFlg,
                    OverSizeFlg = editItem.OverSizeFlg,
                    OverTop = editItem.OverTop,
                    OverLengthFront = editItem.OverLengthFront,
                    OverLengthAfter = editItem.OverLengthAfter,
                    OverWideLeft = editItem.OverWideLeft,
                    OverWideRight = editItem.OverWideRight,
                    CarrierJp = editItem.CarrierJp,
                    ReturnPlaceCd = editItem.ReturnPlaceCd,
                    PickupPlaceCd = editItem.PickupPlaceCd,
                    Movement = editItem.Movement,
                    PreEmplacementDate = editItem.PreEmplacementDate,
                    VanFlg = editItem.VanFlg,
                    AdministratorChange = 0,
                    InventoryStatus = inventoryStatus,
                    LastUpdatedByCd = userName,
                    StowReqCd = editItem.StowReqCd,
                    Pol = containerChanges.Pol,
                    Pod = containerChanges.Pod,
                    Pot = containerChanges.Pot,
                    FinalDestinationCd = containerChanges.FinalDestinationCd,
                    Remarks = editItem.Remarks,
                    VanIsSeq = !string.IsNullOrWhiteSpace(editItem.VanInSeq) ? Convert.ToInt32(editItem.VanInSeq) : 0
                };
                //editMstContainerList.Add(recordMstContainer);
                await SaveMstContainerAsync(recordMstContainer);
                deleteMstContainerList.RemoveAll(c => c.ContainerInfoId == recordMstContainer.ContainerInfoId);
                #endregion
                #region MstPermission ADD or MODIFY 
                //MstPermission? updatePermission = beforeMstPermissions.FirstOrDefault(p => p.ContainerInfoId == editItem.ContainerInfoId);
                MstPermission? updatePermission = await FetchMstPermissionByContainerInfoIdAsync(recordMstContainer.ContainerInfoId);

                var saveMstPermission = new MstPermission
                {
                    ContainerNo = editItem.ContainerNo,
                    ContainerInfoId = recordMstContainer.ContainerInfoId,
                    BookingId = containerChanges.BookingId,
                    BookingNo = containerChanges.EditValueBookingNo,
                    PortScheduleId = containerChanges.MstPortschedule.PortScheduleId,
                    ImpOrExp = 2,   // 輸出
                    PickDt = editItem.PickDt,
                    GateInDate = editItem.GateInDate,
                    LastUpdatedByCd = userName
                };

                if (updatePermission is not null)
                {
                    saveMstPermission.PermitId = updatePermission.PermitId;
                    saveMstPermission.UpdateDt = updatePermission.UpdateDt;
                }

                editMstPermissionList.Add(saveMstPermission);
                deleteMstPermissionList.RemoveAll(p => p.ContainerInfoId == saveMstPermission.ContainerInfoId);
                #endregion
            }

            List<int> containerInfoIdList = new List<int>();

            var containerInfoIdForPermission = deleteMstPermissionList.FindContainerInfoId();
            var containerInfoIdForContainer = deleteMstContainerList.CreateContainerInfoIdList();

            containerInfoIdList.AddRange(containerInfoIdForContainer);
            containerInfoIdList.AddRange(containerInfoIdForPermission);

            var yotResult = await FetchYotWorkResultByContainerInfoIdAsync(containerInfoIdList);

            await SaveMstPermissionAsync(editMstPermissionList);

            #region MstPermission DELETE
            foreach (var deleteMstPermission in deleteMstPermissionList)
            {
                if (yotResult.Any(r => r.ContainerInfoId == deleteMstPermission.ContainerInfoId)) continue;
                deleteMstPermission.UpdateDt = DateTime.Now;
                await DeleteMstPermissionAsync(deleteMstPermission);
            }
            #endregion

            //await SaveMsmContainerAsync(editMsmContainerList);
            //await MS019SaveAsync(editMstContainerList);
            #region Yot Yard Modify
            //await UpdateYotYard(editMstContainerList);
            #endregion
            #region MstContainer DELETE
            foreach (var deleteMstContainer in deleteMstContainerList)
            {
                if (yotResult.Any(r => r.ContainerInfoId == deleteMstContainer.ContainerInfoId)) continue;
                //await UpdateYotYardByYorWorkResult(deleteMstContainer, yotResult);
                deleteMstContainer.UpdateDt = DateTime.Now;
                //await UpdateOMtoVY(deleteMstContainer.ContainerNo);
                await DeleteMstContainersAsync(deleteMstContainer);
            }
            #endregion
        }

        public async ValueTask MS017BookingContainerInformationAsync(BookingContainerChanges bookingContainerChanges, string userName)
        {
            _context = await _factory.CreateDbContextAsync();
            _contextAomiCts = await _factoryAomiCTST.CreateDbContextAsync();

            await SaveBookingContainersChangeAsync(bookingContainerChanges, userName);
        }
    }
}
