using MS_WEB.Data;
using MS_WEB.Pages.MS019;

namespace MS_WEB.Services.Interfaces
{
    public interface IBookingSaveTransactionService
    {
        public ValueTask<int?> BookingInformationAsync(MstBooking mstBooking, ContainerChanges containerChanges, string userName);

        public ValueTask<int?> ExecuteAsync(MstBooking booking, List<ContainerDetail> containerDetails, string userName);
    }
}
