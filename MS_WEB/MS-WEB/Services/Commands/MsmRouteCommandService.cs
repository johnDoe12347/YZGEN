using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MsmRouteCommandService : IMsmRouteCommandService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public MsmRouteCommandService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmRoute route)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetRoutelAsync(route);
            if (result.sameDataExists)
                await UpdateAsync(result.currentRoute, route);
            else
                await CreateAsync(route);
        }

        private async ValueTask CreateAsync(MsmRoute route)
        {
            route.DeleteFlg = 0;
            route.CreateDt = DateTime.Now;

            _context.Entry(route).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmRoute currentRoute, MsmRoute editedRoute)
        {
            currentRoute.RoutesNm = editedRoute.RoutesNm;
            currentRoute.BackColor = editedRoute.BackColor;
            currentRoute.TextColor = editedRoute.TextColor;
            currentRoute.ShippingCd = editedRoute.ShippingCd;
            currentRoute.OperatorCd = editedRoute.OperatorCd;
            currentRoute.LastUpdatedByCd = editedRoute.LastUpdatedByCd;
            currentRoute.UpdateDt = DateTime.Now;
            currentRoute.DeleteFlg = 0;

            _context.Entry(currentRoute).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmRoute? currentRoute)> TryGetRoutelAsync(MsmRoute route)
        {
            var targetRoute = await _context.MsmRoutes
                .AsNoTracking()
                .Where(x =>
                    x.RoutesCd == route.RoutesCd
                    && x.ShippingCd == route.ShippingCd)
                .FirstOrDefaultAsync();

            return (targetRoute is not null, targetRoute);
        }

        public async ValueTask DeleteAsync(List<MsmRoute> routeList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var route in routeList)
            {
                await DeleteAsync(route);
            }
        }

        private async ValueTask DeleteAsync(MsmRoute route)
        {
            var result = await TryGetRoutelAsync(route);
            if (result.sameDataExists)
            {
                result.currentRoute.DeleteFlg = 1;
                result.currentRoute.LastUpdatedByCd = route.LastUpdatedByCd;
                result.currentRoute.UpdateDt = DateTime.Now;

                _context.Entry(result.currentRoute).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }
    }
}
