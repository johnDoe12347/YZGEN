using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS019;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Services.Transactions
{
    public class BookingSaveTransactionService : IBookingSaveTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private readonly IMsmCommonQueryService _msmCommonQueryService;
        private readonly IMsmCommonChangeQueryService _msmCommonChangeQueryService;
        private readonly IMsmContainerQueryService _msmContainerQueryService;
        private readonly IMsmTerminalQueryService _msmTerminalQueryService;
        private readonly IYotYardQueryService _yotYardQueryService;
        private readonly IMstContainerQueryService _mstContainerQueryService;
        private readonly IMstPermissionQueryService _mstPermissionQueryService;
        private MSWeb01Context _context;
        private List<MsmCommon> _containerTypes = new();
        private List<MsmTerminal> _msmOwnerShipTerminals = new();
        private MstBooking _savedBooking = new();
        private List<MstContainer> _savedContainers = new();
        private List<ContainerDetail> _changedStackStatusContainers = new();
        private Dictionary<string, ContainerDetail> _changedFrameContainers = new();
        private string _userName = "";

        public BookingSaveTransactionService(
            IDbContextFactory<MSWeb01Context> factory,
            IMsmCommonQueryService msmCommonQueryService,
            IMsmCommonChangeQueryService msmCommonChangeQueryService,
            IMsmContainerQueryService msmContainerQueryService,
            IMsmTerminalQueryService msmTerminalQueryService,
            IYotYardQueryService yotYardQueryService,
            IMstContainerQueryService mstContainerQueryService,
            IMstPermissionQueryService mstPermissionQueryService)
        {
            _factory = factory;
            _msmCommonQueryService = msmCommonQueryService;
            _msmCommonChangeQueryService = msmCommonChangeQueryService;
            _msmContainerQueryService = msmContainerQueryService;
            _msmTerminalQueryService = msmTerminalQueryService;
            _yotYardQueryService = yotYardQueryService;
            _mstContainerQueryService = mstContainerQueryService;
            _mstPermissionQueryService = mstPermissionQueryService;
        }

        #region Redmineチケット[2940]の仕様変更前の処理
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
                return _context.MstBookings
                    .FirstOrDefault(b => b.BookingNo == booking.BookingNo)?.BookingId;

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
            originalBooking.ConsigneeNm = booking.ConsigneeNm;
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
            originalBooking.IsDummy = booking.IsDummy;
            originalBooking.LastUpdatedByCd = userName;
            originalBooking.UpdateDt = DateTime.Now;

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
                if (containerChanges._selectValueFreightformCd == EnumFreightformCd.E.ToString() ||
                    containerChanges._msmTerminals.Any(t => t.TerminalCd == editItem.PickupPlaceCd && t.OwnershipFlg == 1))
                {
                    fullEmpty = EnumFreightformCd.E.ToString();
                }
                else
                {
                    fullEmpty = EnumFreightformCd.F.ToString();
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
                    VentOpenRate = editItem.VentOpenRate,
                    AmountOfVentilation = editItem.AmountOfVentilation,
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
                    LastUpdatedByCd = userName
                };
                editMstContainerList.Add(recordMstContainer);
                deleteMstContainerList.RemoveAll(c => c.ContainerInfoId == recordMstContainer.ContainerInfoId);

                await SaveMsmContainerAsync(editMsmContainerList);
                await MS019SaveAsync(editMstContainerList);
                #endregion
                #region MstPermission ADD or MODIFY
                MstPermission? updatePermission = beforeMstPermissions.FirstOrDefault(p => p.ContainerInfoId == editItem.ContainerInfoId);

                var saveMstPermission = new MstPermission
                {
                    ContainerNo = editItem.ContainerNo,
                    ContainerInfoId = _savedContainers.FirstOrDefault(c => c.ContainerNo == editItem.ContainerNo).ContainerInfoId,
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
            #region Yot Yard Modify
            await UpdateYotYard(editMstContainerList);
            #endregion
            #region MstContainer DELETE
            foreach (var deleteMstContainer in deleteMstContainerList)
            {
                if (yotResult.Any(r => r.ContainerInfoId == deleteMstContainer.ContainerInfoId)) continue;
                await UpdateYotYardByYorWorkResult(deleteMstContainer, yotResult);
                deleteMstContainer.UpdateDt = DateTime.Now;
                await UpdateOMtoVY(deleteMstContainer.ContainerNo);
                await DeleteMstContainersAsync(deleteMstContainer);
            }
            #endregion
        }

        private async ValueTask UpdateYotYardByYorWorkResult(MstContainer mstContainer, List<YotWorkResult> yotResult)
        {
            var yotYard = await FetchYotYardByContainerInfoId(mstContainer.ContainerInfoId);
            if (yotYard != null)
            {
                var yotWorkResult = yotResult.Where(x => x.ContainerNo == mstContainer.ContainerNo).OrderByDescending(x => x.WorkEndDt).FirstOrDefault();
                if (yotWorkResult != null)
                {
                    yotYard.ContainerInfoId = yotWorkResult.ContainerInfoId;
                    yotYard.UpdateDt = DateTime.Now;

                    _context.Entry(yotYard).State = EntityState.Modified;
                }
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask<YotYard> FetchYotYardByContainerInfoId(int containerInfoId)
        {
            return await _context.YotYards
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<YotYard?> FetchByStockContainerInfoId(int containerInfoId)
        {
            var status = "S";

            return await _context.YotYards
                .AsNoTracking()
                .SingleOrDefaultAsync(y =>
                    y.DeleteFlg == 0
                    && y.ContainerInfoId == containerInfoId
                    && y.StackStatus == status);
        }

        /*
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
        */
        private async ValueTask DeleteMstContainersAsync(MstContainer container)
        {
            var result = await TryGetMstContainerAsync(container);
            if (!result.sameDataExists)
                return;

            var deletedContainer = result.currentContainer;
            var yotYard = await FetchByStockContainerInfoId(deletedContainer.ContainerInfoId);

            //在庫コンテナの場合のみ
            if (yotYard is not null)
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

        private async ValueTask MS019SaveAsync(List<MstContainer> containers)
        {
            var updateContainers = new Dictionary<MstContainer, MstContainer>();
            var createContainers = new List<MstContainer>();
            var saveConatinersList = new List<MstContainer>();
            foreach (var container in containers)
            {
                var originalContainer = await _context.MstContainers
                    .FirstOrDefaultAsync(c => c.ContainerInfoId == container.ContainerInfoId
                    && c.OperatorCd == container.OperatorCd
                    && c.DeleteFlg == 0);
                if (originalContainer is not null)
                    updateContainers.Add(originalContainer, container);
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
                _savedContainers.Add(container);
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
                currentContainer.DeleteFlg = 0;
                currentContainer.UpdateDt = DateTime.Now;

                _context.Entry(currentContainer).State = EntityState.Modified;
                _savedContainers.Add(currentContainer);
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

        private async ValueTask UpdateYotYard(List<MstContainer> mstContainersList)
        {
            if (mstContainersList.Count == 0 || mstContainersList == null) return;
            var yotYard = new YotYard();
            foreach (var item in mstContainersList)
            {
                yotYard = await _context.YotYards
                    .Where(y =>
                        y.DeleteFlg == 0
                        && y.ContainerNo == item.ContainerNo)
                    .OrderByDescending(y => y.ContainerInfoId)
                    .FirstOrDefaultAsync();

                if (yotYard != null)
                {
                    yotYard.ContainerInfoId = item.ContainerInfoId;
                    yotYard.UpdateDt = DateTime.Now;
                    _context.Entry(yotYard).State = EntityState.Modified;
                }
            }
            await _context.SaveChangesAsync();
        }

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
            return await _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer => mstContainer.OperatorCd == operatorCd)
                .ToListAsync();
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
        private async ValueTask<(bool sameDataExists, MstPermission? currentPermission)> TryGetPermissionAsync(MstPermission permission)
        {
            var targetPermission = await _context.MstPermissions.FindAsync(permission.PermitId);
            return (targetPermission is not null, targetPermission);
        }

        #endregion




        ///////////////////////////   Redmineチケット[2940]の仕様変更に伴い、新規作成した処理　///////////////////////////////////

        public async ValueTask<int?> ExecuteAsync(MstBooking booking, List<ContainerDetail> containerDetails, string userName)
        {
            await InitializeAsync(userName);
            await SaveBookingAsync(booking);
            await SaveBookingContainersAsync(containerDetails);
            await ChangeContainerAssigningAsync();
            await DeleteBookingContainersAsync();

            return _savedBooking.BookingId;
        }

        private async ValueTask InitializeAsync(string userName)
        {
            _context = await _factory.CreateDbContextAsync();
            _containerTypes = await _msmCommonQueryService.FetchContainerTypesAsync();
            _msmOwnerShipTerminals = await _msmTerminalQueryService.FetchOwnershipTerminalsAsync();
            _savedBooking = new();
            _savedContainers = new();
            _changedStackStatusContainers = new();
            _changedFrameContainers = new();
            _userName = userName;
        }

        public async ValueTask SaveBookingAsync(MstBooking booking)
        {
            var result = await TryGetBookingAsync(booking);

            if (result.sameDataExists)
                await UpdateBookingAsync(result.currentBooking, booking);
            else
                await CreateBookingAsync(booking);
        }

        private async ValueTask UpdateBookingAsync(MstBooking currentBooking, MstBooking editedBooking)
        {
            currentBooking.OperatorCd = editedBooking.OperatorCd;
            currentBooking.OperatorNmJpn = editedBooking.OperatorNmJpn;
            currentBooking.BookingNo = editedBooking.BookingNo;
            currentBooking.PortScheduleId = editedBooking.PortScheduleId;
            currentBooking.ShippingCd = editedBooking.ShippingCd;
            currentBooking.ShippingNmJpn = editedBooking.ShippingNmJpn;
            currentBooking.VesselCd = editedBooking.VesselCd;
            currentBooking.VesselNmJpn = editedBooking.VesselNmJpn;
            currentBooking.VoyageNo = editedBooking.VoyageNo;
            currentBooking.Por = editedBooking.Por;
            currentBooking.Pot = editedBooking.Pot;
            currentBooking.Pol = editedBooking.Pol;
            currentBooking.Pod = editedBooking.Pod;
            currentBooking.FinalDestinationCd = editedBooking.FinalDestinationCd;
            currentBooking.ConsigneeNm = editedBooking.ConsigneeNm;
            currentBooking.HsCd = editedBooking.HsCd;
            currentBooking.CommodityNmJpn = editedBooking.CommodityNmJpn;
            currentBooking.PackageCd = editedBooking.PackageCd;
            currentBooking.DsServiceCd = editedBooking.DsServiceCd;
            currentBooking.LdServiceCd = editedBooking.LdServiceCd;
            currentBooking.ForwarderNm = editedBooking.ForwarderNm;
            currentBooking.ForwarderAddress = editedBooking.ForwarderAddress;
            currentBooking.FreightformCd = editedBooking.FreightformCd;
            currentBooking.CyoOrCyaFlg = editedBooking.CyoOrCyaFlg;
            currentBooking.OnceLandFlg = editedBooking.OnceLandFlg;
            currentBooking.CoastalTransportFlg = editedBooking.CoastalTransportFlg;
            currentBooking.Remarks = editedBooking.Remarks;
            currentBooking.IsDummy = editedBooking.IsDummy;
            currentBooking.ReceiptPlaceCd = editedBooking.ReceiptPlaceCd;
            currentBooking.SetTemperature = editedBooking.SetTemperature;
            currentBooking.TemperatureUnit = editedBooking.TemperatureUnit;
            currentBooking.SecondVesselCd = editedBooking.SecondVesselCd;
            currentBooking.LastUpdatedByCd = _userName;
            currentBooking.UpdateDt = DateTime.Now;

            _context.Entry(currentBooking).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            _savedBooking = currentBooking;
        }

        private async ValueTask CreateBookingAsync(MstBooking booking)
        {
            booking.DeleteFlg = 0;
            booking.LastUpdatedByCd = _userName;
            booking.CreateDt = DateTime.Now;
            booking.UpdateDt = DateTime.Now;

            _context.Entry(booking).State = EntityState.Added;
            await _context.SaveChangesAsync();
            _savedBooking = booking;
        }

        private async ValueTask SaveBookingContainersAsync(List<ContainerDetail> containerDetails)
        {
            foreach (var container in containerDetails)
                await SaveBookingContainerAsync(container);
        }

        private async ValueTask SaveBookingContainerAsync(ContainerDetail containerDetail)
        {
            await SaveMasterContainerAsync(containerDetail);
            await SaveTransactionBookingContainerAsync(containerDetail);
            await SaveMstPermissionAsync(containerDetail);
        }

        private async ValueTask SaveMasterContainerAsync(ContainerDetail container)
        {
            if (String.IsNullOrWhiteSpace(container.ContainerNo))
                return;
            else if (await _msmContainerQueryService.HasSameContainerAsync(container.ContainerNo))
                return;
            else
                await CreateMsmContainerAsync(container);
        }

        private async ValueTask CreateMsmContainerAsync(ContainerDetail container)
        {
            MsmContainer newMasterContainer = new();
            var containerHeight = _containerTypes.FindContainerHeight(container.ContainerType);

            newMasterContainer.ContainerNo = container.ContainerNo;
            newMasterContainer.ContainerSizeCd = container.ContainerSize;
            newMasterContainer.ContainerTypeCd = container.ContainerType;
            newMasterContainer.ContainerHeightCd = containerHeight;

            var msmCommonChange = await _msmCommonChangeQueryService.FetchByContainerSizeAndTypeAndHeightAsync(newMasterContainer);
            newMasterContainer.MaxGrossWeight = decimal.TryParse(msmCommonChange?.Value4, out var maxGrossWeight) ? maxGrossWeight : null;
            newMasterContainer.TareWeight = decimal.TryParse(msmCommonChange?.Value5, out var tareWeight) ? tareWeight : null;

            newMasterContainer.DeleteFlg = 0;
            newMasterContainer.LastUpdatedByCd = _userName;
            newMasterContainer.CreateDt = DateTime.Now;

            await _context.AddAsync(newMasterContainer);
            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveTransactionBookingContainerAsync(ContainerDetail containerDetail)
        {
            var result = await TryGetMstContainerAsync(containerDetail);

            if (result.sameDataExists)
                await UpdateMstContainerAsync(result.currentContainer, containerDetail);
            else
                await CreateMstContainerContainerAsync(containerDetail);
        }

        private async ValueTask CreateMstContainerContainerAsync(ContainerDetail containerDetail)
        {
            MstContainer container = new();
            var exportCode = 2;
            var containerHeight = _containerTypes.FindContainerHeight(containerDetail.ContainerType);
            var freightformCode = GetFreightformCode();
            var inventoryStatus = await GetInventoryStatusAsync(containerDetail, null, null);

            container.BookingId = _savedBooking.BookingId;
            container.PortScheduleId = _savedBooking.PortScheduleId;
            container.OperatorCd = _savedBooking.OperatorCd;
            container.OperatorNmJpn = _savedBooking.OperatorNmJpn;
            container.ImpOrExp = exportCode;
            container.VesselCd = _savedBooking.VesselCd;
            container.VesselNmJpn = _savedBooking.VesselNmJpn;
            container.VoyageNo = _savedBooking.VoyageNo;
            container.ShippingCd = _savedBooking.ShippingCd;
            container.ShippingNmJpn = _savedBooking.ShippingNmJpn;
            container.Pot = _savedBooking.Pot;
            container.Pol = _savedBooking.Pol;
            container.Pod = _savedBooking.Pod;
            container.HsCd = _savedBooking.HsCd;
            container.PackageCd = _savedBooking.PackageCd;
            container.FreightformCd = freightformCode;
            container.ContainerNo = containerDetail.ContainerNo;
            container.ContainerSize = containerDetail.ContainerSize;
            container.ContainerType = containerDetail.ContainerType;
            container.ContainerHeight = containerHeight;
            container.DangerFlg = containerDetail.DangerFlg;
            container.DangerImdg1 = containerDetail.DangerImdg1;
            container.DangerImdg2 = containerDetail.DangerImdg2;
            container.DangerImdg3 = containerDetail.DangerImdg3;
            container.DangerImdg4 = containerDetail.DangerImdg4;
            container.DangerImdg5 = containerDetail.DangerImdg5;
            container.RankCd = containerDetail.RankCd;
            container.DangerUn1 = containerDetail.DangerUn1;
            container.DangerUn2 = containerDetail.DangerUn2;
            container.DangerUn3 = containerDetail.DangerUn3;
            container.DangerUn4 = containerDetail.DangerUn4;
            container.DangerUn5 = containerDetail.DangerUn5;
            container.SpecialRemarksCd = containerDetail.SpecialRemarksCd;
            container.VentOpenRate = containerDetail.VentOpenRate;
            container.AmountOfVentilation = containerDetail.AmountOfVentilation;
            container.GrossWeight = containerDetail.GrossWeight;
            container.RefFlg = containerDetail.RefFlg;
            container.CurrentReeferTemp = containerDetail.CurrentReeferTemp;
            container.CurrentReeferUnit = containerDetail.CurrentReeferUnit;
            container.Precool = containerDetail.Precool;
            container.AsDryFlg = containerDetail.AsDryFlg;
            container.OverSizeFlg = containerDetail.OverSizeFlg;
            container.OverTop = containerDetail.OverTop;
            container.OverLengthFront = containerDetail.OverLengthFront;
            container.OverLengthAfter = containerDetail.OverLengthAfter;
            container.OverWideLeft = containerDetail.OverWideLeft;
            container.OverWideRight = containerDetail.OverWideRight;
            container.CarrierJp = containerDetail.CarrierJp;
            container.ReturnPlaceCd = containerDetail.ReturnPlaceCd;
            container.PickupPlaceCd = containerDetail.PickupPlaceCd;
            container.Movement = containerDetail.Movement;
            container.PreEmplacementDate = containerDetail.PreEmplacementDate;
            container.VanFlg = containerDetail.VanFlg;
            container.AdministratorChange = 0;
            container.InventoryStatus = inventoryStatus;

            container.DeleteFlg = 0;
            container.LastUpdatedByCd = _userName;
            container.CreateDt = DateTime.Now;

            await _context.AddAsync(container);
            await _context.SaveChangesAsync();
            _savedContainers.Add(container);
        }

        private async ValueTask UpdateMstContainerAsync(MstContainer currentContainer, ContainerDetail containerDetail)
        {
            var exportCode = 2;
            var containerHeight = _containerTypes.FindContainerHeight(containerDetail.ContainerType);
            var freightformCode = GetFreightformCode();
            var inventoryStatus = await GetInventoryStatusAsync(containerDetail, currentContainer.ContainerNo, currentContainer.InventoryStatus);

            currentContainer.ImpOrExp = exportCode;
            currentContainer.VesselCd = _savedBooking.VesselCd;
            currentContainer.VesselNmJpn = _savedBooking.VesselNmJpn;
            currentContainer.VoyageNo = _savedBooking.VoyageNo;
            currentContainer.ShippingCd = _savedBooking.ShippingCd;
            currentContainer.ShippingNmJpn = _savedBooking.ShippingNmJpn;
            currentContainer.Pot = _savedBooking.Pot;
            currentContainer.Pol = _savedBooking.Pol;
            currentContainer.Pod = _savedBooking.Pod;
            currentContainer.HsCd = _savedBooking.HsCd;
            currentContainer.PackageCd = _savedBooking.PackageCd;
            currentContainer.FreightformCd = freightformCode;
            currentContainer.ContainerNo = containerDetail.ContainerNo;
            currentContainer.ContainerSize = containerDetail.ContainerSize;
            currentContainer.ContainerType = containerDetail.ContainerType;
            currentContainer.ContainerHeight = containerHeight;
            currentContainer.DangerFlg = containerDetail.DangerFlg;
            currentContainer.DangerImdg1 = containerDetail.DangerImdg1;
            currentContainer.DangerImdg2 = containerDetail.DangerImdg2;
            currentContainer.DangerImdg3 = containerDetail.DangerImdg3;
            currentContainer.DangerImdg4 = containerDetail.DangerImdg4;
            currentContainer.DangerImdg5 = containerDetail.DangerImdg5;
            currentContainer.RankCd = containerDetail.RankCd;
            currentContainer.DangerUn1 = containerDetail.DangerUn1;
            currentContainer.DangerUn2 = containerDetail.DangerUn2;
            currentContainer.DangerUn3 = containerDetail.DangerUn3;
            currentContainer.DangerUn4 = containerDetail.DangerUn4;
            currentContainer.DangerUn5 = containerDetail.DangerUn5;
            currentContainer.SpecialRemarksCd = containerDetail.SpecialRemarksCd;
            currentContainer.VentOpenRate = containerDetail.VentOpenRate;
            currentContainer.AmountOfVentilation = containerDetail.AmountOfVentilation;
            currentContainer.GrossWeight = containerDetail.GrossWeight;
            currentContainer.RefFlg = containerDetail.RefFlg;
            currentContainer.CurrentReeferTemp = containerDetail.CurrentReeferTemp;
            currentContainer.CurrentReeferUnit = containerDetail.CurrentReeferUnit;
            currentContainer.Precool = containerDetail.Precool;
            currentContainer.AsDryFlg = containerDetail.AsDryFlg;
            currentContainer.OverSizeFlg = containerDetail.OverSizeFlg;
            currentContainer.OverTop = containerDetail.OverTop;
            currentContainer.OverLengthFront = containerDetail.OverLengthFront;
            currentContainer.OverLengthAfter = containerDetail.OverLengthAfter;
            currentContainer.OverWideLeft = containerDetail.OverWideLeft;
            currentContainer.OverWideRight = containerDetail.OverWideRight;
            currentContainer.CarrierJp = containerDetail.CarrierJp;
            currentContainer.ReturnPlaceCd = containerDetail.ReturnPlaceCd;
            currentContainer.PickupPlaceCd = containerDetail.PickupPlaceCd;
            currentContainer.Movement = containerDetail.Movement;
            currentContainer.PreEmplacementDate = containerDetail.PreEmplacementDate;
            currentContainer.VanFlg = containerDetail.VanFlg;
            currentContainer.AdministratorChange = 0;
            currentContainer.InventoryStatus = inventoryStatus;

            currentContainer.LastUpdatedByCd = _userName;
            currentContainer.UpdateDt = DateTime.Now;

            _context.Entry(currentContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            _savedContainers.Add(currentContainer);
        }

        private async ValueTask SaveMstPermissionAsync(ContainerDetail containerDetail)
        {
            var result = await TryGetPermissionAsync(containerDetail.ContainerInfoId);

            if (result.sameDataExists)
                await UpdateMstPermissionAsync(result.currentPermission, containerDetail);
            else
                await CreateMstPermissionAsync(containerDetail);
        }

        private async ValueTask CreateMstPermissionAsync(ContainerDetail containerDetail)
        {
            MstPermission permission = new();
            var containerInfoId = _savedContainers.Last(c => c.ContainerNo == containerDetail.ContainerNo).ContainerInfoId;
            var exportCode = 2;

            permission.PortScheduleId = _savedBooking.PortScheduleId;
            permission.BookingId = _savedBooking.BookingId;
            permission.BookingNo = _savedBooking.BookingNo;
            permission.ContainerInfoId = containerInfoId;
            permission.ContainerNo = containerDetail.ContainerNo;
            permission.ImpOrExp = exportCode;
            permission.PickDt = containerDetail.PickDt;
            permission.GateInDate = containerDetail.GateInDate;
            permission.DeleteFlg = 0;
            permission.LastUpdatedByCd = _userName;
            permission.CreateDt = DateTime.Now;

            _context.Entry(permission).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstPermissionAsync(MstPermission? currentPermission, ContainerDetail containerDetail)
        {
            var exportCode = 2;
            currentPermission.ImpOrExp = exportCode;
            currentPermission.BookingNo = _savedBooking.BookingNo;
            currentPermission.ContainerNo = containerDetail.ContainerNo;
            currentPermission.PickDt = containerDetail.PickDt;
            currentPermission.GateInDate = containerDetail.GateInDate;
            currentPermission.LastUpdatedByCd = _userName;
            currentPermission.UpdateDt = DateTime.Now;

            _context.Entry(currentPermission).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask ChangeContainerAssigningAsync()
        {
            ////GetInventoryStatusAsyncメソッド　インベントリステータスパターン①の場合
            foreach (var changedStackStatusContainer in _changedStackStatusContainers)
            {
                //元々あったコンテナ「VPST」または「VPSC」を論理削除
                var oldContainer = await _mstContainerQueryService.FetchByVanpoolContainerNoAsync(changedStackStatusContainer.ContainerNo ?? "");

                if (oldContainer is not null)
                    await DeleteOldVanpoolContainerAsync(oldContainer);

                //在庫情報を新しく割り当て後のコンテナIDへ更新する
                var yotYard = await _yotYardQueryService.FetchByContainerInfoIdAndStackStatusAsync((oldContainer?.ContainerInfoId ?? 0));

                if (yotYard is not null)
                    await UpdateYotYardAsync(yotYard, changedStackStatusContainer.ContainerInfoId);

                await _context.SaveChangesAsync();
            }



            ////GetInventoryStatusAsyncメソッド　インベントリステータスパターン②の場合
            foreach (var changedFrameContainer in _changedFrameContainers)
            {
                //論理削除されている割り当て前のコンテナ「VPST」を復活させる
                var oldContainerNo = changedFrameContainer.Key;
                var oldContainer = await _mstContainerQueryService.FetchByDeletedVanpoolContainerNoAsync(oldContainerNo);

                if (oldContainer is not null)
                    await UpdateOldVanpoolContainerAsync(oldContainer);

                //在庫情報を割り当て前のコンテナIDへ更新する
                var yotYard = await _yotYardQueryService.FetchByContainerInfoIdAndStackStatusAsync(changedFrameContainer.Value.ContainerInfoId);

                if (yotYard is not null)
                    await UpdateYotYardAsync(yotYard, oldContainer.ContainerInfoId);

                await _context.SaveChangesAsync();
            }
        }

        private async ValueTask DeleteOldVanpoolContainerAsync(MstContainer container)
        {
            container.DeleteFlg = 1;
            container.LastUpdatedByCd = _userName;
            container.UpdateDt = DateTime.Now;

            _context.Entry(container).State = EntityState.Modified;
        }

        private async ValueTask UpdateOldVanpoolContainerAsync(MstContainer container)
        {
            container.DeleteFlg = 0;
            container.LastUpdatedByCd = _userName;
            container.UpdateDt = DateTime.Now;

            _context.Entry(container).State = EntityState.Modified;
        }

        private async ValueTask UpdateYotYardAsync(YotYard currentYotYard, int containerInfoId)
        {
            currentYotYard.ContainerInfoId = containerInfoId;
            currentYotYard.LastUpdatedByCd = _userName;
            currentYotYard.UpdateDt = DateTime.Now;

            _context.Entry(currentYotYard).State = EntityState.Modified;
        }

        private async ValueTask<string> GetInventoryStatusAsync(ContainerDetail containerDetail, string? beforeContainerNo, string? beforeInventoryStatus)
        {
            var inventoryStatus = "";
            var isOwnerShipTerminal = _msmOwnerShipTerminals.MatchesTerminalCode(containerDetail.PickupPlaceCd ?? "");


            //パターン①　枠のみコンテナ[EXRV]から、在庫コンテナを割当られた場合は[EEVP]にする
            if (await IsChangedStackStatusContainerAsync(containerDetail.ContainerNo, beforeInventoryStatus))
            {
                inventoryStatus = InventoryStatus.ExportEmptyContainer.Code;
                _changedStackStatusContainers.Add(containerDetail);
            }
            //パターン②　在庫コンテナ[EEVP]から、枠のみコンテナになった場合は[EXRV]にする
            else if (await IsChangedFrameContainerAsync(containerDetail.ContainerInfoId, containerDetail.ContainerNo, beforeInventoryStatus))
            {
                inventoryStatus = InventoryStatus.ExportSchedule.Code;
                _changedFrameContainers.Add(beforeContainerNo?? "", containerDetail);
            }
            //パターン③　自社ピック ヤード内の空バンの場合は[EEVP]にする  
            else if (isOwnerShipTerminal)
                inventoryStatus = InventoryStatus.ExportEmptyContainer.Code;
            //パターン④　他社ピック 搬入予定の場合は[EXRV]にする
            else
                inventoryStatus = InventoryStatus.ExportSchedule.Code;

            return inventoryStatus;
        }

        private string GetFreightformCode()
        {
            //Bookingが実入りの場合は実入り、それ以外は空
            var freightFormCode = EnumFreightformCd.E.ToString();

            if (_savedBooking.FreightformCd == EnumFreightformCd.F.ToString())
                freightFormCode = EnumFreightformCd.F.ToString();

            return freightFormCode;
        }

        private async ValueTask DeleteBookingContainersAsync()
        {
            var existsContainers = await _mstContainerQueryService.FetchByBookingIdAsync(_savedBooking.BookingId);
            var containersToDelete = existsContainers.Except(_savedContainers).ToList();

            foreach (var containerToDelete in containersToDelete)
            {
                var permissionToDelete = await _mstPermissionQueryService.FetchByContainerInfoIdAsync(containerToDelete.ContainerInfoId);

                await DeleteMstPermissionAsync(permissionToDelete);
                await DeleteMstContainerAsync(containerToDelete);
                await _context.SaveChangesAsync();
            }
        }

        private async ValueTask DeleteMstContainerAsync(MstContainer deleteContainer)
        {
            deleteContainer.DeleteFlg = 1;
            deleteContainer.LastUpdatedByCd = _userName;
            deleteContainer.UpdateDt = DateTime.Now;

            _context.Entry(deleteContainer).State = EntityState.Modified;
        }

        private async ValueTask DeleteMstPermissionAsync(MstPermission deletePermission)
        {
            deletePermission.DeleteFlg = 1;
            deletePermission.LastUpdatedByCd = _userName;
            deletePermission.UpdateDt = DateTime.Now;

            _context.Entry(deletePermission).State = EntityState.Modified;
        }

        private async ValueTask<(bool sameDataExists, MstBooking? currentBooking)> TryGetBookingAsync(MstBooking booking)
        {
            var targetBooking = await _context.MstBookings
                .SingleOrDefaultAsync(currentBooking => currentBooking.BookingId == booking.BookingId);
            return (targetBooking is not null, targetBooking);
        }

        private async ValueTask<(bool sameDataExists, MstContainer? currentContainer)> TryGetMstContainerAsync(ContainerDetail container)
        {
            var targetMstContainer = await _context.MstContainers
                .SingleOrDefaultAsync(currenContainer => currenContainer.ContainerInfoId == container.ContainerInfoId);
            return (targetMstContainer is not null, targetMstContainer);
        }

        private async ValueTask<(bool sameDataExists, MstPermission? currentPermission)> TryGetPermissionAsync(int containerInfoId)
        {
            var targetPermission = await _mstPermissionQueryService.FetchByContainerInfoIdAsync(containerInfoId);
            return (targetPermission is not null, targetPermission);
        }

        private async ValueTask<bool> IsChangedStackStatusContainerAsync(string? containerNo, string beforeInventoryStatus)
        {
            var yotYard = await _yotYardQueryService.FetchByContainerNoAndStackStatusAsync(containerNo);
            return !string.IsNullOrWhiteSpace(containerNo) && yotYard is not null && beforeInventoryStatus == InventoryStatus.ExportSchedule.Code;
        }

        private async ValueTask<bool> IsChangedFrameContainerAsync(int containerInfoId, string? containerNo, string beforeInventoryStatus)
        {
            var yotYard = await _yotYardQueryService.FetchByContainerInfoIdAndStackStatusAsync(containerInfoId);
            return string.IsNullOrWhiteSpace(containerNo) && yotYard is not null && beforeInventoryStatus == InventoryStatus.ExportEmptyContainer.Code;
        }
    }
}
