using MS_WEB.Data;
using MS_WEB.Pages.MS001;

namespace MS_WEB.Services.Interfaces
{
    public interface IPkiTransactionService
    {
        public ValueTask SavePkiInformationAsync(MstNaccsPki naccsPki, List<BlContainerInfo> blContainerList, List<MstContainer> mstContainerList);
    }
}
