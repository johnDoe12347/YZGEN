using MS_WEB.Data;
using System.Globalization;

namespace MS_WEB.Pages.MS192
{
    public class ContainerList
    {
        public ContainerList() { }

        public ContainerList(MstContainer mstContainer, MstPermission mstPermission, YotWorkResult yotWorkResult, MstBl mstBl, MsmShippingLine msmShippingLine, int rowNumber, List<MsmCustomsOffice> customsOffices)
        {
            RowNumber = rowNumber;
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = mstContainer.ContainerNo;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            ContainerHeight = mstContainer.ContainerHeight;
            IsSoc = mstContainer.IsSoc == true ? "Y" : "";
            ShippingName = msmShippingLine.ShippingNmEng ?? "";
            ConsigneeNm = mstBl.ConsigneeNm;
            PermitTariffNm = GetCustomsName(mstPermission.DsListNo, customsOffices);
            PermissionDsListDate = mstPermission?.DsListDate != null ? mstPermission.DsListDate.Value.ToString("yyyy/MM/dd") : "";
            PermissionDsListNo = mstPermission?.DsListNo ?? "";
            ReExportPeriodFrom = mstPermission.ReExportPeriodFrom != null ? mstPermission.ReExportPeriodFrom.Value.ToString("yyyy/MM/dd") : "";
            ReExportPeriodTo = mstPermission.ReExportPeriodTo != null ? mstPermission.ReExportPeriodTo.Value.ToString("yyyy/MM/dd") : "";
            WorkEndDate = yotWorkResult.WorkEndDt != null ? yotWorkResult.WorkEndDt.Value.ToString("yyyy/MM/dd") : "";
            DeliveryDate = mstPermission.DeliveryDate?.ToString("yyyy/MM/dd") ?? "";

            var culture = new CultureInfo("ja-JP", false);
            culture.DateTimeFormat.Calendar = new JapaneseCalendar();
            DeliveryDateJpn = mstPermission.DeliveryDate?.ToString("yyyy/MM/dd") ?? "";

            Pod = mstContainer.Pod;
            FactsOfDomesticTransportExists = mstContainer.FactsOfDomesticTransportExists == true ? "Y" : "NIL";

            NotificationNo = mstContainer.AdminchangeNotificationNo;
            OutputDate = mstContainer.AdminchangeOutputDate?.ToString("yyyy/MM/dd") ?? "";
        }

        private string GetCustomsName(string permitNo, List<MsmCustomsOffice> customsOffices)
        {
            if (string.IsNullOrEmpty(permitNo)) return "";
            if (!int.TryParse(permitNo.Substring(0, 1), out int customCd)) return "";

            var customsOffice = customsOffices.Find(x => x.CustomCd == customCd);
            return customsOffice?.CustomNmJpn ?? "";
        }

        public int RowNumber { get; set; }
        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string? ContainerHeight { get; set; }
        public string? IsSoc { get; set; }
        public string ShippingName { get; set; }
        public string ConsigneeNm { get; set; }
        public string PermitTariffNm { get; set; }
        public string PermissionDsListDate { get; set; }
        public string PermissionDsListNo { get; set; }
        public string ReExportPeriodFrom { get; set; }
        public string ReExportPeriodTo { get; set; }
        public string WorkEndDate { get; set; }
        public string DeliveryDate { get; set; }
        public string DeliveryDateJpn { get; set; }
        public string Pod { get; set; }
        public string FactsOfDomesticTransportExists { get; set; }
        public string NotificationNo { get; set; }
        public string OutputDate { get; set; }
    }
}
