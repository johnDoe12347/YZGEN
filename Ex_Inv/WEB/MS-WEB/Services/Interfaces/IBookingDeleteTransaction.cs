using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IBookingDeleteTransaction
    {
        public ValueTask ExecuteAsync(MstBooking booking,string userName);
    }
}
