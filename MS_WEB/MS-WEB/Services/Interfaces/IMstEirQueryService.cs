using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstEirQueryService
    {
        public ValueTask<List<MstEir>> FetchLatest10ByContainerNoAsync(string containerNo);
        public ValueTask<List<MstEir>> FetchByContainerNoAndCreateDtAsync(string containerNo, DateTime? createDt);
        public ValueTask<MstEir> FetchByEirIdAsync(int eirId);
    }
}
