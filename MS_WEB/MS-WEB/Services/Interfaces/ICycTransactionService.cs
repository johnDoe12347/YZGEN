using MS_WEB.Data;
using MS_WEB.Pages.N2025;

namespace MS_WEB.Services.Interfaces
{
    public interface ICycTransactionService
    {
        public ValueTask SaveCycImportInformationAsync(MstNaccsCyc naccsCyc, List<MstNaccsContainer> naccsContainerList, List<MstContainer> mstContainerList, List<MstBooking> mstBookingList);
    }
}
