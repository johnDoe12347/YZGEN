using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Exceptions;

namespace MS_WEB.Services.Transactions
{
    public class BookingContainerSaveTransactionService : IBookingContainerSaveTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public BookingContainerSaveTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveBookingContainerAsync(MstBooking booking, MstContainer container)
        {
            _context = await _factory.CreateDbContextAsync();

            var originalBooking = await _context.MstBookings
                .Where(b => b.BookingId == booking.BookingId)
                .SingleOrDefaultAsync();

            if (originalBooking == null) throw new DataNotFoundException();

            originalBooking.FreightformCd = booking.FreightformCd;
            originalBooking.Pod = booking.Pod;
            originalBooking.FinalDestinationCd = booking.FinalDestinationCd;
            originalBooking.LastUpdatedByCd = booking.LastUpdatedByCd;

            _context.Entry(originalBooking).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            await SaveContainerAsync(container);
        }

        private async Task SaveContainerAsync(MstContainer container)
        {
            _context = await _factory.CreateDbContextAsync();

            var originalMstContainer = await _context.MstContainers
                .Where(c => c.ContainerInfoId == container.ContainerInfoId)
                .SingleOrDefaultAsync();

            if (originalMstContainer == null) throw new DataNotFoundException();
            
            originalMstContainer.ContainerNo = container.ContainerNo;
            originalMstContainer.ContainerHeight = container.ContainerHeight;
            originalMstContainer.VesselCd = container.VesselCd;
            originalMstContainer.VesselNmJpn = container.VesselNmJpn;
            originalMstContainer.ShippingCd = container.ShippingCd;
            originalMstContainer.ShippingNmJpn = container.ShippingNmJpn;
            originalMstContainer.FinalDestinationCd = container.FinalDestinationCd;
            originalMstContainer.Pod = container.Pod;
            originalMstContainer.FreightformCd = container.FreightformCd;
            originalMstContainer.ImpOrExp = container.ImpOrExp;
            originalMstContainer.UpdateDt = container.UpdateDt;
            originalMstContainer.LastUpdatedByCd = container.LastUpdatedByCd;

            _context.Entry(originalMstContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
