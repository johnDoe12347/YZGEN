using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmForwarderQueryService
    {
        public ValueTask<List<MsmForwarder>> FetchAllAsync();
        public ValueTask<List<MsmForwarder>> FetchForPermissionContainerAsync(string operatorCd);
    }
}
