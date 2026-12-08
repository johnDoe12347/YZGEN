using ClosedXML.Excel;
using System.Globalization;

namespace MS_WEB.Pages.MS192
{
    public class Ms192ExcelWriter : IMs192ExcelWriter
    {
        CultureInfo culture = new CultureInfo("ja-JP");
        private string _shippingSheetName = "ShippingChange";
        private string _attachmentSheetName = "AttachedSheet";

        public async ValueTask<Stream> ExcelWriter(XLWorkbook workBook, AdminChangeRequest adminChangeRequest, List<ExportExcelData> exportContainerList)
        {
            culture.DateTimeFormat.Calendar = new JapaneseCalendar();

            if (exportContainerList.Count() == 1)
                InitializeDataForSingleContainerChange(workBook, adminChangeRequest, exportContainerList);
            else
                InitializeDataForMultipleContainerChange(workBook, adminChangeRequest, exportContainerList);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private void InitializeDataForSingleContainerChange(XLWorkbook workBook, AdminChangeRequest adminChangeRequest, List<ExportExcelData> exportContainerList)
        {
            var currentDate = DateTime.Now;

            var exportContainer = exportContainerList.First();

            var shippingChange = workBook.Worksheet(_shippingSheetName);

            shippingChange.Cell(Ms192ExcelColumnAddresss.NotificationNoColumn).Value = adminChangeRequest.NotificationNo;
            shippingChange.Cell(Ms192ExcelColumnAddresss.OutputDateColumn).Value = currentDate.ToString("yyyy/MM/dd");
            shippingChange.Cell(Ms192ExcelColumnAddresss.AdminPrevColumn).Value = $"{exportContainer.GetShippingName()}代理";
            shippingChange.Cell(Ms192ExcelColumnAddresss.AddressColumn).Value = adminChangeRequest.Address;
            shippingChange.Cell(Ms192ExcelColumnAddresss.NameColumn).Value = adminChangeRequest.Name;
            shippingChange.Cell(Ms192ExcelColumnAddresss.ContainerSpecColumn).Value = exportContainer.ContainerNumber;
            shippingChange.Cell(Ms192ExcelColumnAddresss.PermitTariffNmColumn).Value = exportContainer.PermitTariffNm;
            shippingChange.Cell(Ms192ExcelColumnAddresss.PermitDateColumn).Value = string.IsNullOrWhiteSpace(exportContainer.PermitDate) ? ""
                : DateTime.Parse(exportContainer.PermitDate).ToString("yyyy/MM/dd");
            shippingChange.Cell(Ms192ExcelColumnAddresss.PermitNoColumn).Value = exportContainer.PermitNo;
            shippingChange.Cell(Ms192ExcelColumnAddresss.ReExportPeriodFromColumn).Value = string.IsNullOrWhiteSpace(exportContainer.ReExportPeriodFrom) ? ""
                : DateTime.Parse(exportContainer.ReExportPeriodFrom).ToString("yyyy/MM/dd");
            shippingChange.Cell(Ms192ExcelColumnAddresss.ReExportPeriodToColumn).Value = string.IsNullOrWhiteSpace(exportContainer.ReExportPeriodTo) ? ""
                : DateTime.Parse(exportContainer.ReExportPeriodTo).ToString("yyyy/MM/dd");
            shippingChange.Cell(Ms192ExcelColumnAddresss.DeliveryDateColumn).Value = string.IsNullOrWhiteSpace(exportContainer.DeliveryDate) ? ""
                : DateTime.Parse(exportContainer.DeliveryDate).ToString("yyyy/MM/dd");
        }

        private void InitializeDataForMultipleContainerChange(XLWorkbook workBook, AdminChangeRequest adminChangeRequest, List<ExportExcelData> exportContainerList)
        {
            var unit = " UNIT(S)";
            var currentDate = DateTime.Now;
            var shippingName = exportContainerList.First().GetShippingName();

            var shippingChange = workBook.Worksheet(_shippingSheetName);

            shippingChange.Cell(Ms192ExcelColumnAddresss.NotificationNoColumn).Value = adminChangeRequest.NotificationNo;
            shippingChange.Cell(Ms192ExcelColumnAddresss.OutputDateColumn).Value = currentDate.ToString("yyyy/MM/dd");
            shippingChange.Cell(Ms192ExcelColumnAddresss.AdminPrevColumn).Value = $"{shippingName}代理";
            shippingChange.Cell(Ms192ExcelColumnAddresss.AddressColumn).Value = adminChangeRequest.Address;
            shippingChange.Cell(Ms192ExcelColumnAddresss.NameColumn).Value = adminChangeRequest.Name;
            shippingChange.Cell(Ms192ExcelColumnAddresss.UnitColumn).Value = exportContainerList.Count() + unit;

            var attachmentSheet = workBook.Worksheet(_attachmentSheetName);
            attachmentSheet.Cell(Ms192ExcelRowColumn.StartRow, Ms192ExcelRowColumn.StartColumn).InsertData(exportContainerList);

            var endRow = Ms192ExcelRowColumn.HeaderRow + exportContainerList.Count();

            attachmentSheet.Range(Ms192ExcelRowColumn.StartRow, Ms192ExcelRowColumn.StartColumn, endRow, Ms192ExcelRowColumn.EndColumn).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);

            //MEMOの列だけ、左寄せ
            int memoColumn = Ms192ExcelRowColumn.StartColumn + 11;

            for (int LColumn = memoColumn; LColumn <= Ms192ExcelRowColumn.EndColumn; LColumn++)
                attachmentSheet.Range(Ms192ExcelRowColumn.StartRow, LColumn, endRow, LColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        }
    }

    public class Ms192ExcelColumnAddresss
    {
        public static readonly string NotificationNoColumn = "A2";
        public static readonly string OutputDateColumn = "F5";
        public static readonly string AdminPrevColumn = "F13";
        public static readonly string AddressColumn = "F14";
        public static readonly string NameColumn = "F16";
        public static readonly string UnitColumn = "F27";
        public static readonly string ContainerSpecColumn = "A27";
        public static readonly string PermitTariffNmColumn = "C28";
        public static readonly string PermitDateColumn = "C29";
        public static readonly string PermitNoColumn = "F29";
        public static readonly string ReExportPeriodFromColumn = "D30";
        public static readonly string ReExportPeriodToColumn = "D31";
        public static readonly string DeliveryDateColumn = "C32";
    }

    public class Ms192ExcelRowColumn
    {
        public static readonly int StartRow = 5;
        public static readonly int StartColumn = 1;
        public static readonly int EndColumn = 12;
        public static readonly int HeaderRow = 4;
    }
}
