using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS071;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmDemurragePriceQueryService : IMsmDemurragePriceQueryService
    {
        private readonly AomiMsContext _context;

        public MsmDemurragePriceQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmDemurragePrice>> FetchByRouteCdAsync(string routeCd)
        {
            return await _context.MsmDemurragePrices
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0
                    && x.RoutesCd == routeCd)
                .ToListAsync();
        }

        public async ValueTask<bool> FetchAllAsync(DemurragePriceForGridView demurragePrice)
        {
            return await _context.MsmDemurragePrices
                .AsNoTracking()
                .AnyAsync(x => x.DeleteFlg == 0
                    && x.RoutesCd == demurragePrice.RoutesCd
                    && x.ContainerSize == demurragePrice.ContainerSize
                    && x.ContainerType == demurragePrice.ContainerType
                    && x.ApplicableLimitDays == demurragePrice.ApplicableLimitDays
                    && x.UnitPrice == demurragePrice.UnitPrice);
        }

        public async ValueTask<List<MsmDemurragePrice>> FetchByRouteCdListAndShippingCdAsync(List<string> routeCdList, string shippingCd)
        {
            return await _context.MsmDemurragePrices
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0
                    && (routeCdList.Contains(x.RoutesCd)
                        || x.ShippingCd == shippingCd))
                .ToListAsync();
        }
    }
}
