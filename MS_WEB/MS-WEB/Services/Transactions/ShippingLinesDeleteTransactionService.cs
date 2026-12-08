using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class ShippingLinesDeleteTransactionService : IShippingLinesDeleteTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private readonly IMsmRouteQueryService _msmRouteQueryService;
        private AomiMsContext _context;
        private List<MsmDemurrageFreeTime> _deleteDemurrageFreeTimeList = new();
        private List<MsmDemurragePrice> _deleteDemurragePriceList = new();

        public ShippingLinesDeleteTransactionService(IDbContextFactory<AomiMsContext> factory, IMsmRouteQueryService msmRouteQueryService)
        {
            _factory = factory;
            _msmRouteQueryService = msmRouteQueryService;
        }

        public async ValueTask ExecuteAsync(MsmShippingLine shippingLine, string userName)
        {
            _context = await _factory.CreateDbContextAsync();
            await DeleteAsync(shippingLine, userName);
        }

        private async ValueTask DeleteAsync(MsmShippingLine shippingLine, string userName)
        {
            var result = await TryFetchShippingLineAsync(shippingLine);
            if (!result.sameDataExists)
                return;
            DeleteShippingLine(result.currentShippingLine, userName);

            await FetchDemurrageFreeTimesByRouteCd(shippingLine);
            DeleteDemurrageFreeTimes(_deleteDemurrageFreeTimeList, userName);

            await FetchDemurragePricesByRouteCd(shippingLine);
            DeleteDemurragePrices(_deleteDemurragePriceList, userName);

            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmShippingLine? currentShippingLine)> TryFetchShippingLineAsync(MsmShippingLine shippingLine)
        {
            var targetShippingLine = await _context.MsmShippingLines.FindAsync(shippingLine.ShippingCd);
            return (targetShippingLine is not null, targetShippingLine);
        }

        private void DeleteShippingLine(MsmShippingLine currentShippingLine, string userName)
        {
            currentShippingLine.DeleteFlg = 1;
            currentShippingLine.UpdateDt = DateTime.Now;
            currentShippingLine.LastUpdatedByCd = userName;
            _context.Entry(currentShippingLine).State = EntityState.Modified;
        }

        private async ValueTask<List<string>> FetchRouteCdsAsync(MsmShippingLine shippingLine)
        {
            List<string> routeCdList = new();

            var msmRoutes = await _msmRouteQueryService.FetchByShippingCdAsync(shippingLine.ShippingCd);
            foreach (var msmRoute in msmRoutes)
            {
                routeCdList.Add(msmRoute.RoutesCd);
            }

            return routeCdList;
        }

        public async ValueTask FetchDemurrageFreeTimesByRouteCd(MsmShippingLine shippingLine)
        {
            var routeCdList = await FetchRouteCdsAsync(shippingLine);

            if (routeCdList.Count == 0)
                return;

            _deleteDemurrageFreeTimeList = await _context.MsmDemurrageFreeTimes
                          .Where(x =>
                               routeCdList.Contains(x.RoutesCd)
                               && x.DeleteFlg == 0)
                          .ToListAsync();
        }

        private void DeleteDemurrageFreeTimes(List<MsmDemurrageFreeTime> deleteDemurrageFreeTimeList, string userName)
        {
            if (deleteDemurrageFreeTimeList.Count == 0)
                return;

            foreach (var deleteDemurrageFreeTime in deleteDemurrageFreeTimeList)
            {
                deleteDemurrageFreeTime.DeleteFlg = 1;
                deleteDemurrageFreeTime.UpdateDt = DateTime.Now;
                deleteDemurrageFreeTime.LastUpdatedByCd = userName;
                _context.Entry(deleteDemurrageFreeTime).State = EntityState.Modified;
            }
        }

        public async ValueTask FetchDemurragePricesByRouteCd(MsmShippingLine shippingLine)
        {
            var routeCdList = await FetchRouteCdsAsync(shippingLine);
            if (routeCdList.Count == 0)
                return;

            _deleteDemurragePriceList = await _context.MsmDemurragePrices
                           .Where(x =>
                                routeCdList.Contains(x.RoutesCd)
                                && x.DeleteFlg == 0)
                           .ToListAsync();
        }

        public void DeleteDemurragePrices(List<MsmDemurragePrice> deleteDemurragePriceList, string userName)
        {
            if (deleteDemurragePriceList.Count == 0)
                return;

            foreach (var deleteDemurragePrice in deleteDemurragePriceList)
            {
                deleteDemurragePrice.DeleteFlg = 1;
                deleteDemurragePrice.UpdateDt = DateTime.Now;
                deleteDemurragePrice.LastUpdatedByCd = userName;
                _context.Entry(deleteDemurragePrice).State = EntityState.Modified;
            }
        }
    }
}
