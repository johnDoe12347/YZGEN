namespace MS_WEB.Pages.MS183
{
    public class ReexportExcelData
    {
        public ReexportExcelData(ReexportPeriodDataForGridView reexportPeriodData, ReexportPeriodExtension reexportPeriodExtension, int rowNumber)
        {
            RowNumber = rowNumber;
            ContainerSpec = reexportPeriodData.ContainerNo + " " + reexportPeriodData.ContainerSize + "'" + reexportPeriodData.ContainerType + "(" + reexportPeriodData.ContainerHeight + ")";
            PermitTariffNm = reexportPeriodData.PermitTariffNm;
            DsListDate = string.IsNullOrEmpty(reexportPeriodData.PermissionDsListDate) ? "" : Convert.ToDateTime(reexportPeriodData.PermissionDsListDate).ToString("yyyy/MM/dd");
            DsListNo = reexportPeriodData.PermissionDsListNo;
            ReexportPeriodFrom = string.IsNullOrEmpty(reexportPeriodData.ReexportPeriodFrom) ? "" : Convert.ToDateTime(reexportPeriodData.ReexportPeriodFrom).ToString("yyyy/MM/dd");
            ReexportPeriodTo = string.IsNullOrEmpty(reexportPeriodData.ReexportPeriodTo) ? "" : Convert.ToDateTime(reexportPeriodData.ReexportPeriodTo).ToString("yyyy/MM/dd");
            ExportPlanDate = reexportPeriodExtension.ExportPlanDate != null ? reexportPeriodExtension.ExportPlanDate.Value.ToString("yyyy/MM/dd") : "";
            ExportPlanLocation = reexportPeriodExtension.ExportPlanLocation;
            ExtensionPeriodFrom = reexportPeriodExtension.ExtensionPeriodFrom != null ? reexportPeriodExtension.ExtensionPeriodFrom.Value.ToString("yyyy/MM/dd") : "";
            ExtensionPeriodTo = reexportPeriodExtension.ExtensionPeriodTo != null ? reexportPeriodExtension.ExtensionPeriodTo.Value.ToString("yyyy/MM/dd") : "";
            ReasonForExtension = reexportPeriodExtension.ReasonForExtension;
        }

        public int RowNumber { get; set; }
        public string ContainerSpec { get; set; }
        public string PermitTariffNm { get; set; }
        public string DsListDate { get; set; }
        public string DsListNo { get; set; }
        public string ReexportPeriodFrom { get; set; }
        public string ReexportPeriodTo { get; set; }
        public string ExportPlanDate { get; set; }
        public string ExportPlanLocation { get; set; }
        public string ExtensionPeriodFrom { get; set; }
        public string ExtensionPeriodTo { get; set; }
        public string ReasonForExtension { get; set; }
    }
}
