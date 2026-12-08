using MS_WEB.Data;
using MS_WEB.Pages.MS001;

namespace MS_WEB.Services.Interfaces
{
    public interface IPkkTransactionService
    {
        public ValueTask SavePkkAsync(MstNaccsPkk pkk, List<BlContainerInfo> blContainerInfoList, List<MstContainer> mstContainerList);
    }
}
