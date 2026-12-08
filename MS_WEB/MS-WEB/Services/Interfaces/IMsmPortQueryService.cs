using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmPortQueryService
    {
        public ValueTask<List<MsmPort>> FetchAllAsync();
        public ValueTask<bool> HasSamePortAsync(string portCd);
        public ValueTask<List<MsmPort>> FetchByPortOfCallFlgAsync();
        public ValueTask<MsmPort?> FetchByUnLoCodeAsync(string unLoCode);
    }
}
