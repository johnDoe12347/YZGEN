namespace MS_WEB.Pages.MS183
{
    public class ReexportExcelData
    {
        public ReexportExcelData(ReexportPeriodDataForGridView reexportPeriodData, ReexportPeriodExtension reexportPeriodExtension, int rowNumber)
        {
            RowNumber = rowNumber;
            ContainerSpec = reexportPeriodData.ContainerNo + " " + reexportPeriodData.ContainerSize + "'" + reexportPeriodData.ContainerType + "(" + reexportPeriodData.ContainerHeight + ")";
            PermitTariffNm = reexportPeriodData.PermitTariffNm;
            PermitDate = string.IsNullOrEmpty(reexportPeriodData.PermitDate) ? "" : Convert.ToDateTime(reexportPeriodData.PermitDate).ToString("yyyy/M/d");
            PermitNo = reexportPeriodData.PermitNo;
            ReexportPeriodFrom = string.IsNullOrEmpty(reexportPeriodData.ReexportPeriodFrom) ? "" : Convert.ToDateTime(reexportPeriodData.ReexportPeriodFrom).ToString("yyyy/M/d");
            ReexportPeriodTo = string.IsNullOrEmpty(reexportPeriodData.ReexportPeriodTo) ? "" : Convert.ToDateTime(reexportPeriodData.ReexportPeriodTo).ToString("yyyy/M/d");
            ExportPlanLocation = reexportPeriodExtension.ExportPlanLocation;
            ExtensionPeriodFrom = reexportPeriodExtension.ExtensionPeriodFrom != null ? reexportPeriodExtension.ExtensionPeriodFrom.Value.ToString("yyyy/M/d") : "";
            ExtensionPeriodTo = reexportPeriodExtension.ExtensionPeriodTo != null ? reexportPeriodExtension.ExtensionPeriodTo.Value.ToString("yyyy/M/d") : "";
            ReasonForExtension = reexportPeriodExtension.ReasonForExtension;
        }

        public int RowNumber { get; set; }
        public string ContainerSpec { get; set; }
        public string PermitTariffNm { get; set; }
        public string PermitDate { get; set; }
        public string PermitNo { get; set; }
        public string ReexportPeriodFrom { get; set; }
        public string ReexportPeriodTo { get; set; }
        public string ExportPlanLocation { get; set; }
        public string ExtensionPeriodFrom { get; set; }
        public string ExtensionPeriodTo { get; set; }
        public string ReasonForExtension { get; set; }
    }
}
