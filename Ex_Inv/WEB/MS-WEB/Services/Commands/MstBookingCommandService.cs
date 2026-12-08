using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.CommandServices;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MstBookingCommandService : IMstBookingCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MstBookingCommandService(IDbContextFactory<MSWeb01Context> factory)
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
    }
}
