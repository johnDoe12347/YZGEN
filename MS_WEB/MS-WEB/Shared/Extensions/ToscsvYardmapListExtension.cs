using MS_WEB.Data.Link;

namespace MS_WEB.Shared.Extensions
{
    public static class ToscsvYardmapListExtension
    {
        public static string? FindByLocation(this List<ToscsvYardmap> containerLocations, string location)
        {
            var locationCount = "";
            decimal storageStatusCd = 1;

            if (!string.IsNullOrEmpty(location))
            {
                var containerLocationList = containerLocations
                    .Where(x =>
                        !string.IsNullOrEmpty(x.Location)
                        && x.Location.StartsWith(location?.Substring(0, 6))
                        && x.StoragestatusCd == storageStatusCd)
                    .ToList();

                var resultList = containerLocationList.Where(x => Convert.ToInt32(x.Location.Trim().Substring(6, 1)) > Convert.ToInt32(location?.Substring(6, 1)));

                locationCount = resultList.GroupBy(x => x.Location.Trim()).Count().ToString();
            }

            return locationCount;
        }

        public static ToscsvYardmap FindByContainerNo(this List<ToscsvYardmap> containerLocations, string? containerNo)
        {
            var toscsvYardmap = containerLocations
                .FirstOrDefault(x => x.ContainerNo?.Trim() == containerNo?.Trim());

            return toscsvYardmap;
        }
    }
}
