using MS_WEB.Pages.MS195;

namespace MS_WEB.Services.Interfaces
{
    public interface IBlSplitTransactionService
    {
        public ValueTask MS195SaveSplitedBlAsync(BlSplitDataForView originalBlInfo, List<BlSplitDataForView> splitBlInfoList, string operatorCd);
    }
}
