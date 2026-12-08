using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmGantryCraneQueryService
    {
        public ValueTask<List<MsmGantryCrane>> FetchAllAsync();
    }
}
