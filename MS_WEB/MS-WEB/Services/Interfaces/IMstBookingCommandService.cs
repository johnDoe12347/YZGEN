using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstBookingCommandService
    {
        public ValueTask DeleteAsync(MstBooking booking);
        public ValueTask BookingInformationAsync(MstBooking booking, string userName);
    }
}
