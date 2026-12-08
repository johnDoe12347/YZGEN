using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class PortScheduleDeleteTransactionService : IPortScheduleDeleteTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public PortScheduleDeleteTransactionService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask DeleteAsync()
        {
            _context = await _factory.CreateDbContextAsync();

            var portschedule = await _context.MstPortschedules.FindAsync(1);
            portschedule.DeleteFlg = 1;
            _context.Entry(portschedule).State = EntityState.Modified;

            var bl = await _context.MstBls.FindAsync(1);
            bl.DeleteFlg = 1;
            _context.Entry(bl).State = EntityState.Modified;

            var booking = await _context.MstBookings.FindAsync(1);
            booking.DeleteFlg = 1;
            _context.Entry(booking).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }

    }
}
