using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmRouteListExtensions
    {
        public static MsmRoute? FindByRoutesCd(this List<MsmRoute> msmRoutes,string routesCd)
        {
            var route = msmRoutes.Where(msmroute => msmroute.RoutesCd == routesCd).SingleOrDefault();
            if (route == null)
            {
                route = new MsmRoute();
            }
            return route;
        }
    }
}
