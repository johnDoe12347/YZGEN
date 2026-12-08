using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IBookingContainerSaveTransactionService
    {
        public ValueTask SaveBookingContainerAsync(MstBooking booking, MstContainer container);
    }
}
