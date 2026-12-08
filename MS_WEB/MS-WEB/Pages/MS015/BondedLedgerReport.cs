using MS_WEB.Data;
using MS_WEB.Shared.Extensions;
namespace MS_WEB.Pages.MS015
{
    public class BondedLedgerReport
    {
        public BondedLedgerReport(BookingListItem item, List<MstContainer> _containers, List<MstInspection> inspections, List<MstPermission> permissions)
        {
            var containerList = _containers.FindByBookingId(item.BookingId) ?? new List<MstContainer>();
            var containerInfoIds = containerList.Select(x => x.ContainerInfoId).ToList();
            ContainerInfoList = FindContainerInfo(containerList, inspections, permissions);

            Remarks = item.Remarks;
            VoyageNo = item.VoyageNo;
            BookingNo = item.BookingNo;
            PermissionNo = item.PermissionNo;
            FreigtFormCd = item.FreightformCd;
            ShippingNmJpn = item.ShippingNmJpn;
            CommodityNmJpn = item.CommodityNmJpn;
            PermissionDate = item.PermissionDate;
            OperatorNmJpn = item.OperatorNmJpn;

            LdListNo = permissions.FindLdListNo(item.BookingId);
            LdListDate = permissions.FindLdListDate(item.BookingId);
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
                    Pod = container.Pod,
                    FinalDestinationCd = container.FinalDestinationCd,
                    Seal = FindSeal(container),
                    GateOutDate = permissions.FindGateOutDateByContainerInfoIds(container.ContainerInfoId),
                    CurrentReeferTempUnit = FindCurrentReeferTempAndUnit(container),
                    DeliveryDate = permissions.FindDeliveryDate(container.ContainerInfoId),
                    Imo = FindDangerImdg(container),
                    Un = FindDangerUn(container),
                    InspectionNm = inspections.FindInspectionNm(container.ContainerInfoId),
                    InspectionDate = inspections.FindInspectionDate(container.ContainerInfoId)
                };

                containerInfoList.Add(containerInfo);
            }

            return containerInfoList;
        }

        private string FindCurrentReeferTempAndUnit(MstContainer container)
        {
            var currentReeferTempAndUnit = "";

            var currentReeferUnit = container.CurrentReeferUnit == 0 ? "℃" : "F";

            if (!string.IsNullOrWhiteSpace(container.CurrentReeferTemp))
                currentReeferTempAndUnit = $"{container.CurrentReeferTemp} {currentReeferUnit}";

            return currentReeferTempAndUnit;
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

        public List<ContainerInfo> ContainerInfoList { get; set; }
        public string BookingNo { get; set; }
        public string FreigtFormCd { get; set; }
        public string CommodityNmJpn { get; set; }
        public string PermissionNo { get; set; }
        public string Remarks { get; set; }
        public string VoyageNo { get; set; }
        public string ShippingNmJpn { get; set; }
        public DateTime? PermissionDate { get; set; }
        public string? OperatorNmJpn { get; set; }
        public string? LdListNo { get; set; }
        public string? LdListDate { get; set; }
    }

    public class ContainerInfo
    {
        public string ContainerNo { get; set; }
        public List<string> Seal { get; set; }
        public string? SizeType { get; set; }
        public string? Pod { get; set; }
        public string? FinalDestinationCd { get; set; }
        public string? GateOutDate { get; set; }
        public string? CurrentReeferTempUnit { get; set; }
        public string? DeliveryDate { get; set; }
        public string? Imo { get; set; }
        public string? Un { get; set; }
        public string? InspectionNm { get; set; }
        public string? InspectionDate { get; set; }
    }

    public class BondedLedgerReportHeader
    {
        public string ShippingName { get; set; }
        public string VoyageNo { get; set; }
        public string Etd { get; set; }
        public string ShippingNmJpn { get; set; }
        public string BondedAreaName { get; set; }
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
