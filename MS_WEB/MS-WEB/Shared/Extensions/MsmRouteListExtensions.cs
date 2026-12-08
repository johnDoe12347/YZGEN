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

        public static MsmRoute? FindMsmRouteByRouteCd(this List<MsmRoute> msmRoutes, string routesCd)
        {
            var route = msmRoutes.Where(msmroute => msmroute.RoutesCd == routesCd).FirstOrDefault();
            if (route == null)
            {
                route = new MsmRoute();
            }
            return route;
        }

        public static List<MsmRoute> FindByShippingCd(this List<MsmRoute> msmRoutes, string shippingCd)
        {
            return msmRoutes.Where(msmroute => msmroute.ShippingCd == shippingCd).ToList();
        }
    }
}
