using MS_WEB.Data;
using MS_WEB.Pages.N4906;

namespace MS_WEB.Services.Interfaces
{
    public interface IDccTransactionService
    {
        public ValueTask SaveDccAsync(List<MstNaccsDcc> naccsDcc, List<ContainerInfoDataGridView> containerInfoList, List<MstContainer> mstContainerList, List<MstBooking> mstBookingList);
    }
}
