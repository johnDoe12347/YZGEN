using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmDemurrageFreeTimeQueryService
    {
        public ValueTask<List<MsmDemurrageFreeTime>> FetchByRouteCdAsync(string routeCd);
        public ValueTask<bool> FetchAllAsync(MsmDemurrageFreeTime msmDemurrageFreeTime);
        public ValueTask<List<MsmDemurrageFreeTime>> FetchByRouteCdListAndShippingCdAsync(List<string> routeCdList, string shippingCd);
    }
}
