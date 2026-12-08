using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmTerminalsQueryService
    {
        public ValueTask<List<MsmTerminal>> FetchAllAsync();
    }
}
