using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IBlSplitSaveTransactionService
    {
        public ValueTask SaveAsync(List<MstBl> blSplitList, MstBl originalBl, string operatorCd);
    }
}
