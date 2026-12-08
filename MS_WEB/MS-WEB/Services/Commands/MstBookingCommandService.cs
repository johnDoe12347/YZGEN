using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MstBookingCommandService : IMstBookingCommandService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public MstBookingCommandService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask DeleteAsync(MstBooking booking)
        {
            _context = await _factory.CreateDbContextAsync();

            var originalBooking = await _context.MstBookings
                .FirstOrDefaultAsync(b => b.BookingId == booking.BookingId
                && b.OperatorCd == booking.OperatorCd
                && b.UpdateDt == booking.UpdateDt
                && b.DeleteFlg == 0);//TODO  2件以上はエラー？
            if (originalBooking is null)
                return;

            originalBooking.DeleteFlg = 1;
            //originalBooking.LastUpdatedByCd = ?
            originalBooking.UpdateDt = DateTime.Now;

            _context.Entry(originalBooking).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask BookingInformationAsync(MstBooking booking, string userName)
        {
            using var context = await _factory.CreateDbContextAsync();

            var originalBooking = await context.MstBookings.FindAsync(booking.BookingId);

            if (originalBooking is not null)
            {
                originalBooking.CyOpenDate = booking.CyOpenDate;
                originalBooking.LastUpdatedByCd = userName;
                originalBooking.UpdateDt = DateTime.Now;

                context.Entry(originalBooking).State = EntityState.Modified;
                await context.SaveChangesAsync();
            }
        }

        private async ValueTask<(bool sameDataExists, MstBooking? currentBooking)> TryGetBookingAsync(MstBooking booking)
        {
            var targetBooking = await _context.MstBookings.FindAsync(booking.BookingId);
            return (targetBooking is not null, targetBooking);
        }
    }
}
