using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmDemurragePriceListExtensions
    {
        public static List<MsmDemurragePrice> GetDemurrageList(this List<MsmDemurragePrice> demurragePrices, MstContainer container)
        {
            return demurragePrices.Where(d =>
            d.RoutesCd == container.RoutesCd &&
            d.ContainerSize == container.ContainerSize &&
            d.ContainerType == container.ContainerType)
                .ToList();
        }

        public static int GetDemurragePrice(this List<MsmDemurragePrice> demurragePrices, int demurrageDays)
        {
            if (demurrageDays <= 0)
                return 0;

            return demurragePrices
            .OrderBy(d => d.ApplicableLimitDays)
            .FirstOrDefault(d => demurrageDays <= d.ApplicableLimitDays)
            ?.UnitPrice
            ?? 0;
        }
    }
}
