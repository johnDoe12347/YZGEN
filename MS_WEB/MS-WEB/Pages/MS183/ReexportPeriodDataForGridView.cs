using MS_WEB.Data;

namespace MS_WEB.Pages.MS183
{
    public class ReexportPeriodDataForGridView
    {
        public ReexportPeriodDataForGridView() { }

        public ReexportPeriodDataForGridView(MstContainer mstContainer, MstPermission mstPermission, int rowNumber)
        {
            RowNumber = rowNumber;
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = mstContainer.ContainerNo;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            ContainerHeight = mstContainer.ContainerHeight;
            ShippingCd = mstContainer.ShippingCd;
            PermitTariffNm = mstPermission.PermitTariffNm;
            PermitDate = mstPermission.PermitDate != null ? mstPermission.PermitDate.Value.ToString("yyyy/MM/dd") : "";
            PermitNo = mstPermission.PermitNo;
            ReexportPermissionDate = mstContainer.ReexportPermissionDate != null ? mstContainer.ReexportPermissionDate.Value.ToString("yyyy/MM/dd") : "";
            ReexportPermissionNo = mstContainer.ReexportPermissionNo;
            ReexportPeriodFrom = mstPermission.ReExportPeriodFrom != null ? mstPermission.ReExportPeriodFrom.Value.ToString("yyyy/MM/dd") : "";
            ReexportPeriodTo = mstPermission.ReExportPeriodTo != null ? mstPermission.ReExportPeriodTo.Value.ToString("yyyy/MM/dd") : "";
            IsSoc = mstContainer.IsSoc;
        }

        public ReexportPeriodDataForGridView(MsmContainer msmContainer, MstContainer mstContainer, MstPermission mstPermission, ContainerInformation containerInformation, int rowNumber)
        {
            RowNumber = rowNumber;
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = msmContainer.ContainerNo;
            ContainerSize = msmContainer.ContainerSizeCd;
            ContainerType = msmContainer.ContainerTypeCd;
            ContainerHeight = msmContainer.ContainerHeightCd;
            ShippingCd = !string.IsNullOrWhiteSpace(containerInformation.ShippingCd) ? containerInformation.ShippingCd : msmContainer.ShippingCd;
            ReexportPermissionDate = !string.IsNullOrWhiteSpace(containerInformation.PermitDate) ? containerInformation.PermitDate : mstPermission?.PermitDate?.ToString("yyyy/MM/dd");
            ReexportPermissionNo = !string.IsNullOrWhiteSpace(containerInformation.PermissionNumber) ? containerInformation.PermissionNumber : mstPermission?.PermitNo;
            ReexportPeriodFrom = !string.IsNullOrWhiteSpace(containerInformation.ReExportPeriodFrom) ? containerInformation.ReExportPeriodFrom : mstPermission?.ReExportPeriodFrom?.ToString("yyyy/MM/dd");
            ReexportPeriodTo = !string.IsNullOrWhiteSpace(containerInformation.ReExportPeriodTo) ? containerInformation.ReExportPeriodTo : mstPermission?.ReExportPeriodTo?.ToString("yyyy/MM/dd");
            PortScheduledId = mstContainer.PortScheduleId;
            BlId = mstContainer.Bls.Any() ? mstContainer.Bls.FirstOrDefault().BlId : 0;
            BookingId = mstContainer.BookingId;
        } 

        public int RowNumber { get; set; }
        public int ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerHeight { get; set; }
        public string? ShippingCd { get; set; }
        public string PermitTariffNm { get; set; }
        public string PermitDate { get; set; }
        public string PermitNo { get; set; }
        public string ReexportPermissionDate { get; set; }
        public string? ReexportPermissionNo { get; set; }
        public bool? IsSoc { get; set; }
        public string ReexportPeriodFrom { get; set; }
        public string ReexportPeriodTo { get; set; }
        public bool IsChecked { get; set; }
        public int? PortScheduledId { get; set; }
        public int? BlId { get; set; }
        public int? BookingId { get; set; }
    }
}