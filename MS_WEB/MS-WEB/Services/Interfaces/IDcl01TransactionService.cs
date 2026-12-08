using MS_WEB.Data;
using MS_WEB.Pages.MS001;

namespace MS_WEB.Services.Interfaces
{
    public interface IDcl01TransactionService
    {
        public ValueTask SaveDcl01Async(MstNaccsDcl01 naccsDcl01, List<ContainerInfoData> containerInfoLIst, List<MstContainer> mstContainerList);
    }
}
