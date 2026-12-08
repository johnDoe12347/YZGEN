using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS001
{
    public class BondedLedgerReport
    {
        public BondedLedgerReport(BlDataForGridView item, List<MstInspection> inspections, List<MstPermission> permissions)
        {
            BlNo = item.BlNo;

            var containers = item.Containers.Count() > 0 ? item.Containers : new List<MstContainer>();
            ContainerInfoList = FindContainerInfo(containers, inspections, permissions);

            ShippingNmJpn = item.ShippingNmJpn;
            Consignee = item.ConsigneeNm;
            NotifyPartyNm = item.NotifyPartyNm;
            Marks = item.Marks;
            CommdityNmJPN = item.CommodityNmJpn;
            Quantity = $"{item.Quantity} {item.PackageCd}";
            GrossWeight = item.GrossWeight;
            Measurement = item.Measurement + "M3";
            OperatorNmJpn = item.OperatorNmJpn;
            Remarks = item.Remarks;
        }

        private List<ContainerInfo>? FindContainerInfo(List<MstContainer> containers, List<MstInspection> inspections, List<MstPermission> permissions)
        {
            var containerInfoList = new List<ContainerInfo>();

            foreach (var container in containers)
            {
                var containerInfo = new ContainerInfo
                {
                    ContainerNo = container.ContainerNo,
                    SizeType = $"{container.ContainerSize}'{container.ContainerType}",
                    Seal = FindSeal(container),
                    IcoltDiv = permissions.FindIcoltDiv(container.ContainerInfoId),
                    DeliveryDate = permissions.FindDeliveryDate(container.ContainerInfoId),
                    DSListNo = permissions.FindDsListNo(container.ContainerInfoId),
                    DSListDate = permissions.FindDsListDate(container.ContainerInfoId),
                    IcoltPermissionNo = permissions.FindIcoltPermissionNo(container.ContainerInfoId),
                    IcoltPermissionDate = permissions.FindIcoltPermissionDate(container.ContainerInfoId),
                    GateOutReceptDate = permissions.FindGateOutReceptDate(container.ContainerInfoId),
                    PlaceOfArrivalNm = container.PlaceOfArrivalNm ?? "",
                    Pol = container.Pol,
                    InspectionNm = inspections.FindInspectionNm(container.ContainerInfoId),
                    InspectionDate = inspections.FindInspectionDate(container.ContainerInfoId),
                };

                containerInfoList.Add(containerInfo);
            }

            return containerInfoList;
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

        public List<ContainerInfo> ContainerInfoList { get; set; }
        public string BlNo { get; set; }
        public string? ShippingNmJpn { get; set; }
        public string Consignee { get; set; }
        public string? NotifyPartyNm { get; set; }
        public string? Marks { get; set; }
        public string CommdityNmJPN { get; set; }
        public string Quantity { get; set; }
        public decimal? GrossWeight { get; set; }
        public string? Measurement { get; set; }
        public string? OperatorNmJpn { get; set; }
        public string Remarks { get; set; }
    }

    public class ContainerInfo
    {
        public string? ContainerNo { get; set; }
        public List<string>? Seal { get; set; }
        public string? SizeType { get; set; }
        public string? IcoltDiv { get; set; }
        public string? DeliveryDate { get; set; }
        public string? DSListNo { get; set; }
        public string? DSListDate { get; set; }
        public string? IcoltPermissionNo { get; set; }
        public string? IcoltPermissionDate { get; set; }
        public string? GateOutReceptDate { get; set; }
        public string? PlaceOfArrivalNm { get; set; }
        public string? Pol { get; set; }
        public string? InspectionNm { get; set; }
        public string? InspectionDate { get; set; }
    }

    public class BondedLedgerReportHeader
    {
        public string? ShippingName { get; set; }
        public string? VoyageNo { get; set; }
        public string? Eta { get; set; }
        public string? ShippingNmJpn { get; set; }
        public string? OperatorName { get; set; }
    }

    public class TotalBondedLedgerReport
    {
        public TotalBondedLedgerReport(List<BondedLedgerReport> bondedLedgerReportList, string shippingCd)
        {
            ShippingCd = shippingCd;
            BondedLedgerReportList = bondedLedgerReportList;
        }

        public string ShippingCd { get; set; }
        public List<BondedLedgerReport> BondedLedgerReportList = new();
    }
}
