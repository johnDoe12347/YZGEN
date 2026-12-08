using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmRouteQueryService : IMsmRouteQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmRouteQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmRoute>> FetchAllAsync()
        {
            return await _context.MsmRoutes
                .AsNoTracking()
                .Where(msmRoute => msmRoute.DeleteFlg == 0)
                .OrderBy(msmRoute => msmRoute.RoutesCd)
                .ToListAsync();
        }

        public async ValueTask<MsmRoute?> FetchByRoutesCdAsync(string routesCd)
        {
            return await _context.MsmRoutes
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.RoutesCd == routesCd)
                .SingleOrDefaultAsync();
        }

        public async ValueTask<bool> HasSameRouteAsync(string routeCd)
        {
            return await _context.MsmRoutes
                .AsNoTracking()
                .AnyAsync(msmRoute =>
                    msmRoute.RoutesCd == routeCd
                    && msmRoute.DeleteFlg == 0);
        }
    }
}
