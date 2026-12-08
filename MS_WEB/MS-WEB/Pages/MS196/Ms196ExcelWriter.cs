using ClosedXML.Excel;
using System.Globalization;

namespace MS_WEB.Pages.MS196
{
    public class Ms196ExcelWriter : IMs196ExcelWriter
    {
        CultureInfo culture = new CultureInfo("ja-JP");
        private string _workResultSheetName = "workResultList";

        public async ValueTask<Stream> ExcelWriter(XLWorkbook workBook, ExportExcelData exportExcelData)
        {
            culture.DateTimeFormat.Calendar = new JapaneseCalendar();

            WriteDataForWorkResult(workBook, exportExcelData);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private void WriteDataForWorkResult(XLWorkbook workBook, ExportExcelData exportExcelData)
        {
            var WorkResultSheet = workBook.Worksheet(_workResultSheetName);
            WorkResultSheet.Cell(Ms196ExcelColumnAddresss.OperetorColumn).Value = $"港運業者　{exportExcelData.OperatorCd}";
            WorkResultSheet.Cell(Ms196ExcelColumnAddresss.WorkingDay).Value = $"作業日　{exportExcelData.FromDate}～{exportExcelData.ToDate}";

            foreach (var (workResult, index) in exportExcelData.WorkResults.Select((workResult, index) => (workResult, index)))
            {
                var startRow = index + Ms192ExcelRowColumn.StartRow + 1;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.ListNoColumn).Value = workResult.RowNo;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.ContainerNoColumn).Value = workResult.ContainerNumber;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.SizeTypeColumn).Value = workResult.ContainerSizeType;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.BookingNoColumn).Value = workResult.BlBookingNo;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.VesselOwnerIdColumn).Value = workResult.ShippingCd;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.OperationKindColumn).Value = workResult.OperationKind;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.FreightStatusColumn).Value = workResult.FreightStatus;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.VesselShipNameColumn).Value = workResult.VesselShipName;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.VoyageNoColumn).Value = workResult.VoyageNo;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.LineColumn).Value = workResult.Line;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.LocationFromColumn).Value = workResult.LocationFrom;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.LocationToColumn).Value = workResult.LocationTo;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.CcColumn).Value = workResult.Cc;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.WorkCreationDtColumn).Value = workResult.WorkCreationDt;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.CyoCyaColumn).Value = workResult.CyaCyo;
                WorkResultSheet.Cell(startRow, Ms196ExcelColumnAddresss.RemarksColumn).Value = workResult.Remarks;

                WorkResultSheet.Range(startRow, Ms196ExcelColumnAddresss.ListNoColumn, startRow, Ms196ExcelColumnAddresss.RemarksColumn).Style
                    .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                    .Alignment.SetWrapText(true);
                WorkResultSheet.Row(startRow).Height = 14;
            }
        }

        public class Ms196ExcelColumnAddresss
        {
            public static readonly string OperetorColumn = "A2";
            public static readonly string WorkingDay = "H2";
            public static readonly int ListNoColumn = 1;
            public static readonly int ContainerNoColumn = 2;
            public static readonly int SizeTypeColumn = 3;
            public static readonly int BookingNoColumn = 4;
            public static readonly int VesselOwnerIdColumn = 5;
            public static readonly int OperationKindColumn = 6;
            public static readonly int FreightStatusColumn = 7;
            public static readonly int VesselShipNameColumn = 8;
            public static readonly int VoyageNoColumn = 9;
            public static readonly int LineColumn = 10;
            public static readonly int LocationFromColumn = 11;
            public static readonly int LocationToColumn = 12;
            public static readonly int CcColumn = 13;
            public static readonly int WorkCreationDtColumn = 14;
            public static readonly int CyoCyaColumn = 15;
            public static readonly int RemarksColumn = 16;
        }

        public class Ms192ExcelRowColumn
        {
            public static readonly int StartRow = 3;
            public static readonly int StartColumn = 1;
            public static readonly int EndColumn = 12;
            public static readonly int HeaderRow = 4;
        }
    }
}
