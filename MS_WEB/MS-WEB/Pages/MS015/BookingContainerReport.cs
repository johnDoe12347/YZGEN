using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS015
{
    public class BookingContainerReport
    {
        public BookingContainerReport(BookingListItem item, List<MstContainer> _containers, List<MstInspection> inspections, List<MstPermission> permissions, List<ToscsvYardmap> containerLocations)
        {
            ShippingCd = item.ShippingCd;
            BookingNo = item.BookingNo;
            ForwarderNm = item.ForwarderNm;
            ShipperNm = item.ShipperNm;
            ConsigneeNm = item.ConsigneeNm;

            var containerList = _containers.FindByBookingId((int)item.BookingId) ?? new List<MstContainer>();
            BookingContainerInfoList = FindBookingContainerInfo(containerList, permissions, containerLocations);

        }

        private List<BookingContainerInfo> FindBookingContainerInfo(List<MstContainer> containers, List<MstPermission> permissions, List<ToscsvYardmap> containerLocations)
        {
            var containerInfoList = new List<BookingContainerInfo>();

            foreach (var container in containers)
            {
                var containerInfo = new BookingContainerInfo
                {
                    ContainerNo = container.ContainerNo,
                    GateInDate = permissions.FindGateInDateByContainerInfoId(container.ContainerInfoId),
                    Seal = FindSeal(container),
                    Size = container.ContainerSize,
                    Type = container.ContainerType,
                    FreightFormCd = container.FreightformCd,
                    Location = FindLocation(container, containerLocations),
                    Pod = container.Pod,
                    FinalDestinationCd = container.FinalDestinationCd,
                    GrossWeight = container.GrossWeight,
                    Imdg = FindDangerImdg(container),
                    Un = FindDangerUn(container),
                    ReeferTemp = FindSetReeferTempAndUnit(container),
                    Od = FindOd(container),
                    Remarks = container.Remarks
                };

                containerInfoList.Add(containerInfo);
            }

            return containerInfoList;
        }

        private string FindLocation(MstContainer container, List<ToscsvYardmap> containerLocationList)
        {
            var containerLocation = containerLocationList.FindByContainerNo(container?.ContainerNo?.Trim());
            return FindLocation(container?.ContainerSize, containerLocation?.Location?.Trim());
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

        private string FindDangerImdg(MstContainer container)
        {
            var imoList = new List<string>();

            if (!string.IsNullOrWhiteSpace(container.DangerImdg1))
                imoList.Add(container.DangerImdg1);
            if (!string.IsNullOrWhiteSpace(container.DangerImdg2))
                imoList.Add(container.DangerImdg2);
            if (!string.IsNullOrWhiteSpace(container.DangerImdg3))
                imoList.Add(container.DangerImdg3);
            if (!string.IsNullOrWhiteSpace(container.DangerImdg4))
                imoList.Add(container.DangerImdg4);
            if (!string.IsNullOrWhiteSpace(container.DangerImdg5))
                imoList.Add(container.DangerImdg5);

            return string.Join(Environment.NewLine, imoList);
        }

        private string FindDangerUn(MstContainer container)
        {
            var unList = new List<string>();

            if (!string.IsNullOrWhiteSpace(container.DangerUn1))
                unList.Add(container.DangerUn1);
            if (!string.IsNullOrWhiteSpace(container.DangerUn2))
                unList.Add(container.DangerUn2);
            if (!string.IsNullOrWhiteSpace(container.DangerUn3))
                unList.Add(container.DangerUn3);
            if (!string.IsNullOrWhiteSpace(container.DangerUn4))
                unList.Add(container.DangerUn4);
            if (!string.IsNullOrWhiteSpace(container.DangerUn5))
                unList.Add(container.DangerUn5);

            return string.Join(Environment.NewLine, unList);
        }

        private List<string>? FindSeal(MstContainer container)
        {
            var seals = new List<string>();

            if (string.IsNullOrWhiteSpace(container.Seal1))
                return new List<string>(); // early exit if any Seal1 is missing

            seals.Add(container.Seal1);

            if (!string.IsNullOrWhiteSpace(container.Seal2))
                seals.Add(container.Seal2);
            if (!string.IsNullOrWhiteSpace(container.Seal3))
                seals.Add(container.Seal3);
            if (!string.IsNullOrWhiteSpace(container.Seal4))
                seals.Add(container.Seal4);
            if (!string.IsNullOrWhiteSpace(container.Seal5))
                seals.Add(container.Seal5);
            if (!string.IsNullOrWhiteSpace(container.Seal6))
                seals.Add(container.Seal6);

            return seals;
        }

        private string FindSetReeferTempAndUnit(MstContainer container)
        {
            if (container.SetReeferTemp is null || container.SetReeferUnit is null)
                return string.Empty;

            string setReeferUnit = container.SetReeferUnit switch
            {
                0 => "°C",
                1 => "F",
                _ => string.Empty
            };

            return $"{container.SetReeferTemp} {setReeferUnit}";
        }

        private string FindOd(MstContainer container)
        {
            var odValues = new[]
            {
                container.OverTop,
                container.OverWideLeft,
                container.OverWideRight,
                container.OverLengthFront,
                container.OverLengthAfter
            };

            var odList = odValues
                .Where(v => v.HasValue
                    && v != 0)
                .Select(v => v.ToString());

            return string.Join(Environment.NewLine, odList);
        }

        public List<BookingContainerInfo> BookingContainerInfoList { get; set; }
        public string? ShippingCd { get; set; }
        public string? BookingNo { get; set; }
        public string? ForwarderNm { get; set; }
        public string? ShipperNm { get; set; }
        public string? ConsigneeNm { get; set; }
    }

    public class BookingContainerInfo
    {
        public string? ContainerNo { get; set; }
        public string? GateInDate { get; set; }
        public List<string>? Seal { get; set; }
        public string? Size { get; set; }
        public string? Type { get; set; }
        public string? FreightFormCd { get; set; }
        public string Location { get; set; }
        public string? Pod { get; set; }
        public string? FinalDestinationCd { get; set; }
        public decimal? GrossWeight { get; set; }
        public string? Imdg { get; set; }
        public string? Un { get; set; }
        public string? ReeferTemp { get; set; }
        public string? Od { get; set; }
        public string? Remarks { get; set; }
    }

    public class BookingContainerReportHeader
    {
        public string? ShippingName { get; set; }
        public string? VoyageNo { get; set; }
        public string? ShippingCd { get; set; }
    }
}
