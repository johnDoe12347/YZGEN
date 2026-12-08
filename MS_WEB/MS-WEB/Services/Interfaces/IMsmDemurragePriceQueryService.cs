using MS_WEB.Data;
using MS_WEB.Pages.MS071;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmDemurragePriceQueryService
    {
        public ValueTask<List<MsmDemurragePrice>> FetchByRouteCdAsync(string routeCd);
        public ValueTask<bool> FetchAllAsync(DemurragePriceForGridView demurragePrice);
        public ValueTask<List<MsmDemurragePrice>> FetchByRouteCdListAndShippingCdAsync(List<string> routeCdList, string shippingCd);
    }
}
