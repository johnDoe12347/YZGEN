using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmDemurrageFreeTimeQueryService : IMsmDemurrageFreeTimeQueryService
    {

        private readonly AomiMsContext _context;

        public MsmDemurrageFreeTimeQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmDemurrageFreeTime>> FetchByRouteCdAsync(string routeCd)
        {
            return await _context.MsmDemurrageFreeTimes
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0
                    && x.RoutesCd == routeCd)
                .ToListAsync();
        }

        public async ValueTask<bool> FetchAllAsync(MsmDemurrageFreeTime demurrageFreeTime)
        {
            return await _context.MsmDemurrageFreeTimes
                .AsNoTracking()
                .AnyAsync(x => x.DeleteFlg == 0
                    && x.RoutesCd == demurrageFreeTime.RoutesCd
                    && x.ContainerType == demurrageFreeTime.ContainerType
                    && x.ApplicableLimitCount == demurrageFreeTime.ApplicableLimitCount
                    && x.CalculationPointType == demurrageFreeTime.CalculationPointType
                    && x.Days == demurrageFreeTime.Days
                    && x.CountsHolidays == demurrageFreeTime.CountsHolidays
                    && x.CountsSundays == demurrageFreeTime.CountsSundays
                    && x.CountsSaturdays == demurrageFreeTime.CountsSaturdays);
        }

        public async ValueTask<List<MsmDemurrageFreeTime>> FetchByRouteCdListAndShippingCdAsync(List<string> routeCdList, string shippingCd)
        {
            return await _context.MsmDemurrageFreeTimes
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0
                    && (routeCdList.Contains(x.RoutesCd)
                        || x.ShippingCd == shippingCd))
                .ToListAsync();
        }
    }
}
