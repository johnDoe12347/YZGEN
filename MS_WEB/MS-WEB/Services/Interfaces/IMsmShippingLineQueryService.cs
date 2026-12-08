using MS_WEB.Data;
using MS_WEB.Pages.MS174;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmShippingLineQueryService
    {
        public ValueTask<MsmShippingLine?> FetchByShippingCdAsync(string shippingCd);
        public ValueTask<List<MsmShippingLine>> FetchAllAsync();
        public ValueTask<List<MsmShippingLine>> FetchByShippingCdListAsync(List<BlShippingForView> shippingCdList);
        public ValueTask<List<MsmShippingLine>> FetchByShippingCdListAsync(List<string> shippingCdList);
        public ValueTask<MsmShippingLine> FetchByNaccsCdAsync(string sca);
    }
}
