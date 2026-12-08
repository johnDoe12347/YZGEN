using MS_WEB.Data;
using MS_WEB.Pages.MS006;
using MS_WEB.Pages.MS195;

namespace MS_WEB.Services.Interfaces
{
    public interface IBlSplitTransactionService
    {
        public ValueTask SaveSplitedBlAsync(BlDataForView originalBlInfo, List<BlDataForView> splitBlInfoList, string operatorCd);
        public ValueTask MS195SaveSplitedBlAsync(BlSplitDataForView originalBlInfo, List<BlSplitDataForView> splitBlInfoList, string operatorCd);
    }
}
