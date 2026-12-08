using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class BookingDeleteTransaction : IBookingDeleteTransaction
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;
        public BookingDeleteTransaction(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask ExecuteAsync(MstBooking booking, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            await EnterDeleteBookingAsync(booking, userName);
            await EnterDeleteBookingContainerAsync(booking, userName);

            await _context.SaveChangesAsync();
        }

        private async ValueTask EnterDeleteBookingAsync(MstBooking booking, string userName)
        {
            var deletedBooking = await _context.MstBookings
                .SingleOrDefaultAsync(x => x.BookingId == booking.BookingId);
            if (deletedBooking is null)
                return;

            deletedBooking.DeleteFlg = 1;
            deletedBooking.UpdateDt = DateTime.Now;
            deletedBooking.LastUpdatedByCd = userName;
            _context.Entry(deletedBooking).State = EntityState.Modified;
        }

        private async ValueTask EnterDeleteBookingContainerAsync(MstBooking booking, string userName)
        {
            var deletedContainers = await _context.MstContainers
                .Where(x =>
                    x.PortScheduleId == booking.PortScheduleId
                    && x.BookingId == booking.BookingId)
                .ToListAsync();
            if (!deletedContainers.Any())
                return;

            foreach (var x in deletedContainers)
            {
                x.DeleteFlg = 1;
                x.UpdateDt = DateTime.Now;
                x.LastUpdatedByCd = userName;
                _context.Entry(x).State = EntityState.Modified;
                await EnterDeleteBookingContainerPermissionAsync(x, userName);
            }
        }

        private async ValueTask EnterDeleteBookingContainerPermissionAsync(MstContainer container, string userName)
        {
            var deletedPermissions = await _context.MstPermissions
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .ToListAsync();

            deletedPermissions.ForEach(x =>
            {
                x.DeleteFlg = 1;
                x.UpdateDt = DateTime.Now;
                x.LastUpdatedByCd = userName;
                _context.Entry(x).State = EntityState.Modified;
            });
        }
    }
}
