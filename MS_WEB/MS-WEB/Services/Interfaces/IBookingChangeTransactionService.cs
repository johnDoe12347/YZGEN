using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IBookingChangeTransactionService
    {
        public ValueTask ExecuteAsync(IEnumerable<MstBooking> bookings, MstPortschedule portSchedule, string userName);
    }
}
