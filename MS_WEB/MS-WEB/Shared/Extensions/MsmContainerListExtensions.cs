using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmContainerListExtensions
    {
        public static MsmContainer? FindByContainerNo(this List<MsmContainer> containerList, string containerNo)
        {
            return containerList
                .FirstOrDefault(msmContainer => msmContainer.ContainerNo == containerNo);
        }

        public static bool Has(this List<MsmContainer> containerList, string? containerNo)
        {
            return containerList.Any(msmContainer => msmContainer.ContainerNo == containerNo);
        }

        public static List<MsmContainer> FindByShippingCd(this List<MsmContainer> containerList, string shippingCd)
        {
            return containerList
                .Where(c =>
                    !string.IsNullOrWhiteSpace(c.ContainerNo)
                    && (!string.IsNullOrWhiteSpace(c.ShippingCd)
                        || c.ShippingCd == shippingCd)
                    && c.DeleteFlg == 0)
                .OrderBy(c => c.ContainerNo)
                .ToList();
        }
    }
}
