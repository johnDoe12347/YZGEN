using MS_WEB.Data.Link;

namespace MS_WEB.Services.Interfaces
{
    public interface IToscstContainerLocationQueryService
    {
        public ValueTask<List<ToscstContainerLocation>> FetchByStorageStatusCd();
    }
}
