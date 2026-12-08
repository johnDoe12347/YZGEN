using MS_WEB.Pages.MS007;

namespace MS_WEB.Services.Interfaces
{
    public interface IBlCombineTransactionService
    {
        public ValueTask RegisterCombinedBlAsync(List<BlDataForGridView> blInfoList, BlDataForGridView combinedBl, string operatorCd);
    }
}
