using MS_WEB.Data;
using MS_WEB.Pages.MS193;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmEdiCostQueryService
    {
        public ValueTask<List<MsmEdicost>> FetchAllAsync();
        public ValueTask<List<MsmEdicost>> FetchByDocumentKind(int documentKind);
        public ValueTask<bool> HasSameEdiCostAsync(EDICostDataForGridView editEDICostData);
    }
}
