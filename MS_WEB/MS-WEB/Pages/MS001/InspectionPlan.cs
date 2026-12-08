using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS001
{
    public class InspectionPlan
    {
        public InspectionPlan(BlDataForGridView item, List<ToscsvYardmap> containerLocationList)
        {
            BlNo = item.BlNo;
            CommodityNmJpn = item.CommodityNmJpn;
            ConsigneeNm = item.ConsigneeNm;
            ForwarderNM = item.ForwarderNm;
            Pod = item.Pod;
            Quantity = item.Quantity + " " + item.PackageCd;
            CargoWeight = item.CargoWeight;

            var containers = item.Containers.Count() > 0 ? item.Containers : new List<MstContainer>();
            ContainerInfoList = FindContainerInfo(containers, containerLocationList);
        }

        private List<ContainerInfo>? FindContainerInfo(List<MstContainer> containers, List<ToscsvYardmap> containerLocationList)
        {
            var containerInfoList = new List<ContainerInfo>();

            foreach (var container in containers)
            {
                var containerInfo = new ContainerInfo
                {
                    ContainerNo = container.ContainerNo,
                    SizeType = $"{container.ContainerSize}'{container.ContainerType}",
                    Reseal = container.Reseal1,
                    Location = FindLocation(container, containerLocationList)
                };

                containerInfoList.Add(containerInfo);
            }

            return containerInfoList;
        }

        private string FindLocation(MstContainer container, List<ToscsvYardmap> containerLocationList)
        {
            var containerLocation = containerLocationList.FindByContainerNo(container.ContainerNo.Trim());
            return FindLocation(container.ContainerSize, containerLocation?.Location.Trim());
        }

        private string FindLocation(string? containerSize, string? location)
        {
            var containerLocation = "";

            if (!string.IsNullOrWhiteSpace(location))
            {
                if (containerSize.Equals("20"))
                {
                    containerLocation = location.Substring(0, 2) + " " + location.Substring(2, 2) + "-" + location.Substring(4, 2) + "/\u00A0\u00A0-" +
                        location.Substring(6, 1);
                }
                else if (containerSize.Equals("40"))
                {
                    containerLocation = location.Substring(0, 2) + " " + location.Substring(2, 2) + "-" + location.Substring(4, 2) + "/" +
                    (Convert.ToInt32(location.Substring(4, 2)) + 1).ToString("00") + "-" + location.Substring(6, 1);
                }
            }
            return containerLocation;
        }

        public class ContainerInfo
        {
            public string? ContainerNo { get; set; }
            public string? SizeType { get; set; }
            public string? Location { get; set; }
            public string? Reseal { get; set; }
        }

        public List<ContainerInfo> ContainerInfoList { get; set; }
        public string? BlNo { get; set; }
        public string? CommodityNmJpn { get; set; }
        public string? ConsigneeNm { get; set; }
        public string? ForwarderNM { get; set; }
        public string? Pod { get; set; }
        public string? Quantity { get; set; }
        public decimal? CargoWeight { get; set; }
    }

    public class InspectionPlanHeader
    {
        public string? VesselNmJpn { get; set; }
        public string? VoyageNo { get; set; }
        public string? Eta { get; set; }
        public string? InspectionDate { get; set; }
        public string? OperatorNmJpn { get; set; }
    }
}
