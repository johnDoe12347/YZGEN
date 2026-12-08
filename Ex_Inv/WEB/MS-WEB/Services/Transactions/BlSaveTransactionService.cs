using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Services.Transactions
{
    public class BlSaveTransactionService : IBlSaveTransaction
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private readonly IMsmCommonQueryService _msmCommonQueryService;
        private readonly IMsmCommonChangeQueryService _msmCommonChangeQueryService;
        private readonly IMstContainerCommandService _mstContainerCommandService;
        private MSWeb01Context _context;
        private List<MsmCommon> _containerTypes;
        private MstBl _savedBl = new();
        private List<MstContainer> _savedContainers = new();

        public BlSaveTransactionService(
            IDbContextFactory<MSWeb01Context> factory,
            IMsmCommonQueryService msmCommonQueryService,
            IMsmCommonChangeQueryService msmCommonChangeQueryService,
            IMstContainerCommandService mstContainerCommandService)
        {
            _factory = factory;
            _msmCommonQueryService = msmCommonQueryService;
            _msmCommonChangeQueryService = msmCommonChangeQueryService;
            _mstContainerCommandService = mstContainerCommandService;
        }

        public async ValueTask ExecuteAsync(MstPortschedule portschedule, MstBl bl, List<MstContainer> blContainers, string oldSecondVesselCd, string oldSecondVoyageNo)
        {
            await InitializeAsync();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await SaveBlAsync(bl);
                await SaveBlContainersAsync(portschedule, bl, blContainers);
                await UpdateBlContainerRelationsAsync();
                await _mstContainerCommandService.DeleteNoRelationContainersAsync(_context, portschedule.PortScheduleId, $"{nameof(BlSaveTransactionService)}");

                await SaveBookingConatiner(bl, portschedule, blContainers, oldSecondVesselCd, oldSecondVoyageNo);

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask SaveBookingConatiner(MstBl bl, MstPortschedule portschedule, List<MstContainer> blContainers, string oldSecondVesselCd, string oldSecondVoyageNo)
        {
            if (!string.IsNullOrWhiteSpace(oldSecondVesselCd) && !string.IsNullOrWhiteSpace(oldSecondVoyageNo))
            {
                var oldMstPortschedule = await FindPortschedule(oldSecondVesselCd, oldSecondVoyageNo);

                await DeleteContainerAsync(oldMstPortschedule, bl.LastUpdatedByCd);

                if (oldSecondVesselCd != bl.SecondVesselCd && oldSecondVoyageNo != bl.SecondVoyageNo)
                {
                    await DeleteBookingAsync(bl, oldSecondVesselCd, oldSecondVoyageNo);
                }
            }

            if (string.IsNullOrWhiteSpace(bl.SecondVesselCd) && string.IsNullOrWhiteSpace(bl.SecondVoyageNo))
                return;

            var mstPortschedule = await FindPortschedule(bl.SecondVesselCd, bl.SecondVoyageNo);

            if (!string.IsNullOrWhiteSpace(oldSecondVesselCd) && !string.IsNullOrWhiteSpace(oldSecondVoyageNo)
                && oldSecondVesselCd == bl.SecondVesselCd && oldSecondVoyageNo == bl.SecondVoyageNo)
            {
                var updatedBooking = await UpdateBookingAsync(bl, mstPortschedule);
                await SaveBookingContainerAsync(mstPortschedule, blContainers, updatedBooking, bl);
            }
            else if (!string.IsNullOrWhiteSpace(bl.SecondVesselCd) && !string.IsNullOrWhiteSpace(bl.SecondVoyageNo))
            {
                var savedBooking = await SaveBookingAsync(bl, mstPortschedule);
                await SaveBookingContainerAsync(mstPortschedule, blContainers, savedBooking, bl);
            }
        }

        private async ValueTask DeleteContainerAsync(MstPortschedule portSchedule, string lastUpdatedByCd)
        {
            var deleteContainers = await _context.MstContainers
                .Include(container => container.Bls)
                .Where(container =>
                    container.PortScheduleId == portSchedule.PortScheduleId
                    && container.BookingId.HasValue
                    && container.Bls.Count == 0
                    && container.DeleteFlg == 0)
                .ToListAsync();

            foreach (var deleteContainer in deleteContainers)
            {
                deleteContainer.DeleteFlg = 1;
                deleteContainer.LastUpdatedByCd = lastUpdatedByCd;
                deleteContainer.UpdateDt = DateTime.Now;
                _context.Update(deleteContainer);
            }

            await _context.SaveChangesAsync();
        }

        private async ValueTask<MstBooking> UpdateBookingAsync(MstBl bl, MstPortschedule portschedule)
        {
            var mstBooking = await _context.MstBookings
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.BookingNo == bl.BlNo
                    && x.PortScheduleId == portschedule.PortScheduleId);

            mstBooking.UpdateDt = DateTime.Now;
            mstBooking.DeleteFlg = 0;
            mstBooking.LastUpdatedByCd = bl.LastUpdatedByCd;
            mstBooking.BookingNo = bl.BlNo;
            mstBooking.PortScheduleId = portschedule.PortScheduleId;
            mstBooking.OperatorCd = bl.OperatorCd;
            mstBooking.OperatorNmJpn = bl.OperatorNmJpn;
            mstBooking.ShippingCd = bl.ShippingCd;
            mstBooking.VesselCd = bl.SecondVesselCd;
            mstBooking.VoyageNo = bl.SecondVoyageNo;
            mstBooking.FreightformCd = bl.FreightformCd;
            mstBooking.DsServiceCd = bl.DsServiceCd;
            mstBooking.LdServiceCd = bl.LdServiceCd;
            mstBooking.CoastalTransportFlg = bl.CoastalTransportFlg;
            mstBooking.Por = bl.Por;
            mstBooking.Pol = "JPUKB";
            mstBooking.Pot = bl.Pot;
            mstBooking.Pod = bl.Pod;
            mstBooking.FinalDestinationCd = bl.FinalDestinationCd;
            mstBooking.ShippingNmEng = bl.ShipperNm;
            mstBooking.ShippingAddr = bl.ShipperAddr;
            mstBooking.ConsigneeNm = bl.ConsigneeNm;
            mstBooking.ConsigneeAddr = bl.ConsigneeAddr;
            mstBooking.ForwarderNm = bl.ForwarderNm;
            mstBooking.ForwarderAddress = bl.ForwarderAddress;
            mstBooking.HsCd = bl.HsCd;
            mstBooking.Quantity = bl.Quantity;
            mstBooking.PackageCd = bl.PackageCd;
            mstBooking.CargoWeight = bl.CargoWeight;
            mstBooking.Measurement = bl.Measurement;
            mstBooking.Remarks = bl.Remarks;

            _context.Update(mstBooking);
            await _context.SaveChangesAsync();

            return mstBooking;
        }

        private async ValueTask<MstPortschedule> FindPortschedule(string secondVesselCd, string secondVoyageNo)
        {
            return await _context.MstPortschedules
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.VesselCd == secondVesselCd
                    && x.ExpVoyageNo == secondVoyageNo)
                .FirstOrDefaultAsync();
        }

        private async ValueTask SaveBookingContainerAsync(MstPortschedule portschedule, List<MstContainer> blContainers, MstBooking booking, MstBl bl)
        {
            foreach (var container in blContainers)
                await SaveTransactionBookingContainerAsync(container, portschedule, booking, bl);
        }

        private async ValueTask SaveTransactionBookingContainerAsync(MstContainer mstContainer, MstPortschedule portschedule, MstBooking booking, MstBl bl)
        {
            var container = new MstContainer();
            container.BookingId = booking.BookingId;
            container.ContainerNo = mstContainer.ContainerNo;
            container.ContainerSize = mstContainer.ContainerSize;
            container.ContainerType = mstContainer.ContainerType;
            container.ContainerHeight = _containerTypes.FindContainerHeight(mstContainer.ContainerType);
            container.ReturnPreplace = mstContainer.ReturnPreplace;
            container.Seal1 = mstContainer.Seal1;
            container.Seal2 = mstContainer.Seal2;
            container.Seal3 = mstContainer.Seal3;
            container.PortScheduleId = portschedule.PortScheduleId;
            container.BerthCd = portschedule.BerthCd;
            container.VesselCd = bl.SecondVesselCd;
            container.VoyageNo = bl.SecondVoyageNo;
            container.FreightformCd = bl.FreightformCd;
            container.Pol = "JPUKB";
            container.Pot = bl.Pot;
            container.Pod = bl.Pod;
            container.FinalDestinationCd = bl.FinalDestinationCd;
            container.HsCd = bl.HsCd;
            container.PackageCd = bl.PackageCd;
            container.CargoWeight = bl.CargoWeight;
            container.ImpOrExp = 2;
            container.RoutesCd = portschedule.RoutesCd;
            container.OperatorCd = bl.OperatorCd;
            container.OperatorNmJpn = bl.OperatorNmJpn;
            container.ShippingCd = bl.ShippingCd;
            container.ShippingNmJpn = bl.ShippingNmJpn;
            container.VesselNmJpn = bl.VesselNmJpn;
            container.InventoryStatus = InventoryStatus.ImportSchedule.Code;
            container.Remarks = bl.Remarks;
            container.LastUpdatedByCd = mstContainer.LastUpdatedByCd;
            container.DeleteFlg = 0;
            container.CreateDt = DateTime.Now;

            await _context.AddAsync(container);
            await _context.SaveChangesAsync();
        }

        private async ValueTask<MstBooking> SaveBookingAsync(MstBl bl, MstPortschedule portschedule)
        {
            var mstBooking = new MstBooking();
            mstBooking.CreateDt = DateTime.Now;
            mstBooking.DeleteFlg = 0;
            mstBooking.LastUpdatedByCd = bl.LastUpdatedByCd;
            mstBooking.BookingNo = bl.BlNo;
            mstBooking.PortScheduleId = portschedule.PortScheduleId;
            mstBooking.OperatorCd = bl.OperatorCd;
            mstBooking.OperatorNmJpn = bl.OperatorNmJpn;
            mstBooking.ShippingCd = bl.ShippingCd;
            mstBooking.VesselCd = bl.SecondVesselCd;
            mstBooking.VoyageNo = bl.SecondVoyageNo;
            mstBooking.FreightformCd = bl.FreightformCd;
            mstBooking.DsServiceCd = bl.DsServiceCd;
            mstBooking.LdServiceCd = bl.LdServiceCd;
            mstBooking.CoastalTransportFlg = bl.CoastalTransportFlg;
            mstBooking.Por = bl.Por;
            mstBooking.Pol = "JPUKB";
            mstBooking.Pot = bl.Pot;
            mstBooking.Pod = bl.Pod;
            mstBooking.FinalDestinationCd = bl.FinalDestinationCd;
            mstBooking.ShippingNmEng = bl.ShipperNm;
            mstBooking.ShippingAddr = bl.ShipperAddr;
            mstBooking.ConsigneeNm = bl.ConsigneeNm;
            mstBooking.ConsigneeAddr = bl.ConsigneeAddr;
            mstBooking.ForwarderNm = bl.ForwarderNm;
            mstBooking.ForwarderAddress = bl.ForwarderAddress;
            mstBooking.HsCd = bl.HsCd;
            mstBooking.Quantity = bl.Quantity;
            mstBooking.PackageCd = bl.PackageCd;
            mstBooking.CargoWeight = bl.CargoWeight;
            mstBooking.Measurement = bl.Measurement;
            mstBooking.Remarks = bl.Remarks;

            await _context.AddAsync(mstBooking);
            await _context.SaveChangesAsync();

            return mstBooking;
        }

        private async ValueTask DeleteBookingAsync(MstBl bl, string oldSecondVesselCd, string oldSecondVoyageNo)
        {
            var mstBooking = await _context.MstBookings
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.BookingNo == bl.BlNo
                    && x.VesselCd == oldSecondVesselCd
                    && x.VoyageNo == oldSecondVoyageNo)
                .FirstOrDefaultAsync();

            if (mstBooking != null)
            {
                mstBooking.DeleteFlg = 1;
                mstBooking.LastUpdatedByCd = bl.LastUpdatedByCd;
                mstBooking.UpdateDt = DateTime.Now;

                _context.Update(mstBooking);
                await _context.SaveChangesAsync();
            }
        }

        private async ValueTask InitializeAsync()
        {
            _context = await _factory.CreateDbContextAsync();
            _containerTypes = await _msmCommonQueryService.FetchContainerTypesAsync();
            _savedBl = new();
            _savedContainers = new();
        }

        public async ValueTask SaveBlAsync(MstBl bl)
        {
            var result = await TryGetBlAsync(bl);
            if (result.sameDataExists)
                await UpdateBlAsync(result.currentBl, bl);
            else
                await CreateBlAsync(bl);
        }

        private async ValueTask CreateBlAsync(MstBl bl)
        {
            bl.DeleteFlg = 0;
            bl.CreateDt = DateTime.Now;

            await _context.AddAsync(bl);
            await _context.SaveChangesAsync();
            _savedBl = bl;
        }

        private async ValueTask UpdateBlAsync(MstBl currentBl, MstBl editedBl)
        {
            currentBl.BlNo = editedBl.BlNo;
            currentBl.OperatorCd = editedBl.OperatorCd;
            currentBl.OperatorNmJpn = editedBl.OperatorNmJpn;
            currentBl.ShippingCd = editedBl.ShippingCd;
            currentBl.ShippingNmJpn = editedBl.ShippingNmJpn;
            currentBl.VesselCd = editedBl.VesselCd;
            currentBl.SecondVesselCd = editedBl.SecondVesselCd;
            currentBl.SecondVoyageNo = editedBl.SecondVoyageNo;
            currentBl.VesselNmJpn = editedBl.VesselNmJpn;
            currentBl.VoyageNo = editedBl.VoyageNo;
            currentBl.Por = editedBl.Por;
            currentBl.Pot = editedBl.Pot;
            currentBl.Pol = editedBl.Pol;
            currentBl.Pod = editedBl.Pod;
            currentBl.FinalDestinationCd = editedBl.FinalDestinationCd;
            currentBl.ShipperNm = editedBl.ShipperNm;
            currentBl.ShipperAddr = editedBl.ShipperAddr;
            currentBl.ConsigneeNm = editedBl.ConsigneeNm;
            currentBl.ConsigneeAddr = editedBl.ConsigneeAddr;
            currentBl.NotifyPartyNm = editedBl.NotifyPartyNm;
            currentBl.NotifyPartyAddr = editedBl.NotifyPartyAddr;
            currentBl.MarkNo = editedBl.MarkNo;
            currentBl.CommodityNmJpn = editedBl.CommodityNmJpn;
            currentBl.HsCd = editedBl.HsCd;
            currentBl.Quantity = editedBl.Quantity;
            currentBl.PackageCd = editedBl.PackageCd;
            currentBl.Measurement = editedBl.Measurement;
            currentBl.DsServiceCd = editedBl.DsServiceCd;
            currentBl.LdServiceCd = editedBl.LdServiceCd;
            currentBl.ForwarderNm = editedBl.ForwarderNm;
            currentBl.ForwarderAddress = editedBl.ForwarderAddress;
            currentBl.FreightformCd = editedBl.FreightformCd;
            currentBl.CargoWeight = editedBl.CargoWeight;
            currentBl.CoastalTransportFlg = editedBl.CoastalTransportFlg;
            currentBl.Remarks = editedBl.Remarks;
            currentBl.LastUpdatedByCd = editedBl.LastUpdatedByCd;
            currentBl.UpdateDt = DateTime.Now;

            _context.Update(currentBl);
            await _context.SaveChangesAsync();
            _savedBl = currentBl;
        }

        private async ValueTask<(bool sameDataExists, MstBl? currentBl)> TryGetBlAsync(MstBl bl)
        {
            var targetBl = await _context.MstBls
                .Include(currentBl => currentBl.Containers)
                .ThenInclude(container => container.Bls)
                .SingleOrDefaultAsync(currentBl => currentBl.BlId == bl.BlId);
            return (targetBl is not null, targetBl);
        }

        private async ValueTask SaveBlContainersAsync(MstPortschedule portschedule, MstBl bl, List<MstContainer> blContainers)
        {
            foreach (var container in blContainers)
                await SaveBlContainersAsync(portschedule, bl, container);
        }

        private async ValueTask SaveBlContainersAsync(MstPortschedule portschedule, MstBl bl, MstContainer container)
        {
            await SaveMasterContainerAsync(container);
            await SaveTransactionBlContainerAsync(portschedule, bl, container);
        }

        private async ValueTask SaveMasterContainerAsync(MstContainer container)
        {
            if (await _context.MsmContainers.HasAsync(container))
                return;

            await CreateMasterContainerAsync(container);
        }

        private async ValueTask CreateMasterContainerAsync(MstContainer container)
        {
            var newMasterContainer = new MsmContainer();

            newMasterContainer.ContainerNo = container.ContainerNo;
            newMasterContainer.ContainerSizeCd = container.ContainerSize;
            newMasterContainer.ContainerTypeCd = container.ContainerType;
            newMasterContainer.ContainerHeightCd = _containerTypes.FindContainerHeight(container.ContainerType);

            var msmCommonChange = await _msmCommonChangeQueryService.FetchByContainerSizeAndTypeAndHeightAsync(newMasterContainer);
            newMasterContainer.MaxGrossWeight = decimal.TryParse(msmCommonChange?.Value4, out var maxGrossWeight) ? maxGrossWeight : null;
            newMasterContainer.TareWeight = decimal.TryParse(msmCommonChange?.Value5, out var tareWeight) ? tareWeight : null;

            newMasterContainer.DeleteFlg = 0;
            newMasterContainer.LastUpdatedByCd = container.LastUpdatedByCd;
            newMasterContainer.CreateDt = DateTime.Now;

            await _context.AddAsync(newMasterContainer);
            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveTransactionBlContainerAsync(MstPortschedule portschedule, MstBl bl, MstContainer container)
        {
            var result = await TryGetContainerAsync(portschedule, container);
            if (result.sameDataExists)
                await UpdateTransactionBlContainerAsync(portschedule, bl, result.currentContainer, container);
            else
                await CreateTransactionBlContainerAsync(portschedule, bl, container);
        }

        private async ValueTask CreateTransactionBlContainerAsync(MstPortschedule portschedule, MstBl bl, MstContainer container)
        {
            container.ContainerHeight = _containerTypes.FindContainerHeight(container.ContainerType);
            container.PortScheduleId = portschedule.PortScheduleId;
            container.FreightformCd = bl.FreightformCd;
            container.ImpOrExp = 1;
            container.VoyageNo = portschedule.ImpVoyageNo;
            container.RoutesCd = portschedule.RoutesCd;
            container.Pot = bl.Pot;
            container.Pol = bl.Pol;
            container.Pod = bl.Pod;
            container.OperatorCd = bl.OperatorCd;
            container.OperatorNmJpn = bl.OperatorNmJpn;
            container.ShippingCd = bl.ShippingCd;
            container.ShippingNmJpn = bl.ShippingNmJpn;
            container.VesselCd = bl.VesselCd;
            container.VesselNmJpn = bl.VesselNmJpn;
            container.InventoryStatus = InventoryStatus.ImportSchedule.Code;
            container.BerthCd = portschedule.BerthCd;
            container.DeleteFlg = 0;
            container.CreateDt = DateTime.Now;

            await _context.AddAsync(container);
            await _context.SaveChangesAsync();
            _savedContainers.Add(container);
        }

        private async ValueTask UpdateTransactionBlContainerAsync(MstPortschedule portschedule, MstBl bl, MstContainer currentContainer, MstContainer container)
        {
            currentContainer.PortScheduleId = portschedule.PortScheduleId;
            currentContainer.ContainerSize = container.ContainerSize;
            currentContainer.ContainerType = container.ContainerType;
            currentContainer.ContainerHeight = _containerTypes.FindContainerHeight(container.ContainerType);
            currentContainer.FreightformCd = container.Bls.ContainsFullBl() ? "F" : "E";
            currentContainer.ImpOrExp = 1;
            currentContainer.VoyageNo = portschedule.ImpVoyageNo;
            currentContainer.RoutesCd = portschedule.RoutesCd;
            currentContainer.Pot = bl.Pot;
            currentContainer.Pol = bl.Pol;
            currentContainer.Pod = bl.Pod;
            currentContainer.Seal1 = container.Seal1;
            currentContainer.Seal2 = container.Seal2;
            currentContainer.Seal3 = container.Seal3;
            currentContainer.BerthCd = portschedule.BerthCd;
            currentContainer.LastUpdatedByCd = container.LastUpdatedByCd;
            currentContainer.UpdateDt = DateTime.Now;

            _context.Update(currentContainer);
            await _context.SaveChangesAsync();
            _savedContainers.Add(currentContainer);
        }

        private async ValueTask<(bool sameDataExists, MstContainer? currentContainer)> TryGetContainerAsync(MstPortschedule portschedule, MstContainer container)
        {
            var targetContainer = await _context.MstContainers
                .Include(currentContainer => currentContainer.Bls)
                .SingleOrDefaultAsync(currentContainer =>
                    currentContainer.PortScheduleId == portschedule.PortScheduleId
                    && currentContainer.ContainerNo == container.ContainerNo
                    && currentContainer.DeleteFlg == 0);

            return (targetContainer is not null, targetContainer);
        }

        private async ValueTask UpdateBlContainerRelationsAsync()
        {
            await AddRelationsOfNewContainerAsync();
            await RemoveRelationsOfUnsavedExistingBlContainerAsync();
        }

        private async ValueTask AddRelationsOfNewContainerAsync()
        {
            var newBlContainers = _savedContainers
                .Where(savedContaier => !_savedBl.Containers.Has(savedContaier))
                .ToList();
            _savedBl.Containers.AddRange(newBlContainers);

            _context.Update(_savedBl);
            await _context.SaveChangesAsync();
        }

        private async ValueTask RemoveRelationsOfUnsavedExistingBlContainerAsync()
        {
            var removedBlContainers = _savedBl.Containers
                .Where(existingBlContainer => !_savedContainers.Has(existingBlContainer))
                .ToList();

            foreach (var removedBlContainer in removedBlContainers)
                _savedBl.Containers.Remove(removedBlContainer);

            _context.Update(_savedBl);
            await _context.SaveChangesAsync();
        }

    }
}
