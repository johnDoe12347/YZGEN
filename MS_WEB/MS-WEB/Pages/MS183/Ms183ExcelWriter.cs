using ClosedXML.Excel;
using System.Globalization;

namespace MS_WEB.Pages.MS183
{
    public class Ms183ExcelWriter : IMs183ExcelWriter
    {
        CultureInfo culture = new CultureInfo("ja-JP");
        private string ExtensionReexportSheetName = "Extension_For_re-export_period";
        private string attachmentSheetName = "AttachedSheet";

        public async ValueTask<Stream> ExcelWriter(XLWorkbook workBook, ReexportPeriodExtension reExportPeriodInformation, List<ReexportExcelData> reexportContainerList)
        {
            culture.DateTimeFormat.Calendar = new JapaneseCalendar();

            if (reexportContainerList.Count() == 1)
                InitializeDataForSingleReexport(workBook, reExportPeriodInformation, reexportContainerList);
            else
                InitializeDataForMultipleReexport(workBook, reExportPeriodInformation, reexportContainerList);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private void InitializeDataForSingleReexport(XLWorkbook workBook, ReexportPeriodExtension reExportPeriodInformation, List<ReexportExcelData> reExportContainerList)
        {
            var currentDate = DateTime.Now;

            var exportContainer = reExportContainerList.First();

            var extensionReexportSheet = workBook.Worksheet(ExtensionReexportSheetName);

            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.OutputDateColumn).Value = currentDate.ToString("ggy年M月d日", culture);
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.AddressColumn).Value = reExportPeriodInformation.Address;
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.NameColumn).Value = reExportPeriodInformation.Name;
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.OltPermissionColumn).Value = reExportPeriodInformation.OltCombinedPermissionNo;
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.ContainerSpecColumn).Value = exportContainer.ContainerSpec;
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.PermitTariffNmColumn).Value = exportContainer.PermitTariffNm;
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.PermitDateColumn).Value = string.IsNullOrWhiteSpace(exportContainer.PermitDate) ? ""
                : DateTime.Parse(exportContainer.PermitDate).ToString("ggy年M月d日", culture);
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.PermitNoColumn).Value = exportContainer.PermitNo;
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.ReexportPeriodFromColumn).Value = string.IsNullOrWhiteSpace(exportContainer.ReexportPeriodFrom) ? ""
                : DateTime.Parse(exportContainer.ReexportPeriodFrom).ToString("ggy年M月d日", culture);
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.ReexportPeriodToColumn).Value = string.IsNullOrWhiteSpace(exportContainer.ReexportPeriodTo) ? ""
                : DateTime.Parse(exportContainer.ReexportPeriodTo).ToString("ggy年M月d日", culture);
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.ExportPlanDateColumn).Value = reExportPeriodInformation.ExportPlanDate == null ? ""
                : reExportPeriodInformation.ExportPlanDate.Value.ToString("ggy年M月d日", culture);
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.ExportPlanLocationColumn).Value = reExportPeriodInformation.ExportPlanLocation;
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.ExtensionPeriodFromColumn).Value = reExportPeriodInformation.ExtensionPeriodFrom == null ? ""
                : reExportPeriodInformation.ExtensionPeriodFrom.Value.ToString("ggy年M月d日", culture);
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.ExtensionPeriodToColumn).Value = reExportPeriodInformation.ExtensionPeriodTo == null ? ""
                : reExportPeriodInformation.ExtensionPeriodTo.Value.ToString("ggy年M月d日", culture);
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.ReasonForExtensionColumn).Value = reExportPeriodInformation.ReasonForExtension;
        }

        private void InitializeDataForMultipleReexport(XLWorkbook workBook, ReexportPeriodExtension reExportPeriodInformation, List<ReexportExcelData> reExportContainerList)
        {
            var unit = " UNIT(S)";
            var currentDate = DateTime.Now;

            var extensionReexportSheet = workBook.Worksheet(ExtensionReexportSheetName);

            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.OutputDateColumn).Value = currentDate.ToString("ggy年M月d日", culture);
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.AddressColumn).Value = reExportPeriodInformation.Address;
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.NameColumn).Value = reExportPeriodInformation.Name;
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.OltPermissionColumn).Value = reExportPeriodInformation.OltCombinedPermissionNo;
            extensionReexportSheet.Cell(Ms183ExcelColumnAddresss.UnitColumn).Value = reExportContainerList.Count() + unit;

            var attachmentSheet = workBook.Worksheet(attachmentSheetName);
            attachmentSheet.Cell(Ms183ExcelRowColumn.StartRow, Ms183ExcelRowColumn.StartColumn).InsertData(reExportContainerList);

            var endRow = Ms183ExcelRowColumn.HeaderRow + reExportContainerList.Count();

            attachmentSheet.Range(Ms183ExcelRowColumn.StartRow, Ms183ExcelRowColumn.StartColumn, endRow, Ms183ExcelRowColumn.EndColumn).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);
        }
    }

    public class Ms183ExcelColumnAddresss
    {
        public static readonly string OutputDateColumn = "F5";
        public static readonly string AddressColumn = "F11";
        public static readonly string NameColumn = "F14";
        public static readonly string UnitColumn = "F25";
        public static readonly string OltPermissionColumn = "A2";
        public static readonly string ContainerSpecColumn = "A25";
        public static readonly string PermitTariffNmColumn = "C26";
        public static readonly string PermitDateColumn = "C27";
        public static readonly string PermitNoColumn = "F27";
        public static readonly string ReexportPeriodFromColumn = "D28";
        public static readonly string ReexportPeriodToColumn = "D29";
        public static readonly string ExportPlanDateColumn = "C30";
        public static readonly string ExportPlanLocationColumn = "F30";
        public static readonly string ExtensionPeriodFromColumn = "D31";
        public static readonly string ExtensionPeriodToColumn = "D32";
        public static readonly string ReasonForExtensionColumn = "C33";
    }

    public class Ms183ExcelRowColumn
    {
        public static readonly int StartRow = 5;
        public static readonly int StartColumn = 1;
        public static readonly int EndColumn = 11;
        public static readonly int HeaderRow = 4;
    }
}
