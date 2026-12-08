using MS_WEB.Data;
using MS_WEB.Pages.MS017;
using MS_WEB.Pages.MS019;

namespace MS_WEB.Services.Interfaces
{
    public interface IBookingSaveTransactionService
    {
        public ValueTask<int?> BookingInformationAsync(MstBooking mstBooking, ContainerChanges containerChanges, string userName);
        public ValueTask<int?> MS017BookingInformationAsync(MstBooking mstBooking, BookingContainerChanges bookingContainerChanges, string userName);
        public ValueTask MS017BookingContainerInformationAsync(BookingContainerChanges bookingContainerChanges, string userName);
    }
}
