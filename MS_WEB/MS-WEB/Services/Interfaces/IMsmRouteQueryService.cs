using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmRouteQueryService
    {
        public ValueTask<List<MsmRoute>> FetchAllAsync();
        public ValueTask<MsmRoute?> FetchByRoutesCdAsync(string routesCd);
        public ValueTask<bool> HasSameRouteAsync(string routeCd);
        public ValueTask<List<MsmRoute>> FetchByShippingCdAsync(string shippingCd);
    }
}
