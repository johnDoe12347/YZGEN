using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmDrayQueryService
    {
        public ValueTask<List<MsmDray>> FetchAllAsync(string operatorCd);
    }
}
