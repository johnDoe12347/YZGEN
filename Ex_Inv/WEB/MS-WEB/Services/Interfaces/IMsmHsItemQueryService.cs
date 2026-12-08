using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmHsItemQueryService
    {
        public ValueTask<List<MsmHsItem>> FetchAllAsync();
        public ValueTask<MsmHsItem> FetchByHsCdAsync(string hsCd);
        public ValueTask<bool> HasSameHsItemAsync(string hsCd);
    }
}
