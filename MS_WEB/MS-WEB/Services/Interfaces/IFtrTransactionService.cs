using MS_WEB.Data;
using MS_WEB.Pages.MS001;

namespace MS_WEB.Services.Interfaces
{
    public interface IFtrTransactionService
    {
        public ValueTask SaveFtrAsync(MstNaccsFtr naccsFtr, List<FtrParamClass> ftrdatalst, List<MstContainer> mstContainerList, List<MstBl> mstBl);
    }
}