using ClosedXML.Excel;
using System.Globalization;

namespace MS_WEB.Pages.MS176
{
    public class Ms176ExcelWriter : IMs176ExcelWriter
    {
        public async ValueTask<Stream> ExcelWriter(List<ContainerInventoryListForCsv> containerInventoryList, string shippingNameEng)
        {
            XLWorkbook workBook = new XLWorkbook();

            await CreateExcelWrite(workBook, containerInventoryList, shippingNameEng);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private async ValueTask CreateExcelWrite(XLWorkbook workBook, List<ContainerInventoryListForCsv> containerInventoryList, string shippingNameEng)
        {
            var containerInventory = workBook.Worksheets.Add("Container Inventory List");

            var titleFormat = string.IsNullOrEmpty(shippingNameEng) ? "Container Inventory List" : string.Format("({0}) Container Inventory List", shippingNameEng);

            containerInventory.Cell("B1").Value = titleFormat;
            var range = containerInventory.Range("B1:P1");
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            range.Merge().Style.Font.SetBold().Font.FontSize = 14;

            containerInventory.Cell("Q1").Value = "Date: " + DateTime.Now.ToString("yyyy/MM/dd");

            containerInventory.Cell(Ms176ExcelRowColumn.StartRow, Ms176ExcelRowColumn.StartColumn).InsertData(containerInventoryList);

            var endRow = Ms176ExcelRowColumn.HeaderRow + containerInventoryList.Count();

            containerInventory.Columns().AdjustToContents();
            containerInventory.Range(Ms176ExcelRowColumn.StartRow, Ms176ExcelRowColumn.StartColumn, Ms176ExcelRowColumn.StartRow, Ms176ExcelRowColumn.EndColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            containerInventory.Range(Ms176ExcelRowColumn.DataStartRow, Ms176ExcelRowColumn.NoColumn, endRow, Ms176ExcelRowColumn.NoColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            containerInventory.Range(Ms176ExcelRowColumn.DataStartRow, Ms176ExcelRowColumn.ContainerSizeColumn, endRow, Ms176ExcelRowColumn.ContainerSizeColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            containerInventory.Range(Ms176ExcelRowColumn.DataStartRow, Ms176ExcelRowColumn.OutDayColumn, endRow, Ms176ExcelRowColumn.OutDayColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            containerInventory.Range(Ms176ExcelRowColumn.DataStartRow, Ms176ExcelRowColumn.InDayColumn, endRow, Ms176ExcelRowColumn.InDayColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            containerInventory.Range(Ms176ExcelRowColumn.DataStartRow, Ms176ExcelRowColumn.DetentionOverDayColumn, endRow, Ms176ExcelRowColumn.DetentionOverDayColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            containerInventory.Range(Ms176ExcelRowColumn.DataStartRow, Ms176ExcelRowColumn.ReExportPeriod, endRow, Ms176ExcelRowColumn.ReExportPeriod).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

            containerInventory.Range(Ms176ExcelRowColumn.StartRow, Ms176ExcelRowColumn.StartColumn, endRow, Ms176ExcelRowColumn.EndColumn).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

            containerInventory.PageSetup.PageOrientation = XLPageOrientation.Landscape;

            containerInventory.PageSetup.Header.Right.AddText(" Page : ").FontSize = 8;
            containerInventory.PageSetup.Header.Right.AddText(XLHFPredefinedText.PageNumber, XLHFOccurrence.AllPages).FontSize = 8;
            containerInventory.PageSetup.Header.Right.AddText(" / ", XLHFOccurrence.AllPages).FontSize = 8;
            containerInventory.PageSetup.Header.Right.AddText(XLHFPredefinedText.NumberOfPages, XLHFOccurrence.AllPages).FontSize = 8;

            containerInventory.PageSetup.AlignHFWithMargins = false;
            containerInventory.PageSetup.ScaleHFWithDocument = false;
        }

        public async ValueTask<Stream> ReportOutputExcelWriterForIAL(XLWorkbook workBook, List<ReportOutputForIAL> reportOutputForIALList)
        {
            var currentDate = DateTime.Now.ToString("yyyy/MM/dd");

            var attachmentSheet = workBook.Worksheet("UKB");

            attachmentSheet.Cell("F3").Value = currentDate;

            var importList = reportOutputForIALList.Take(2).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.IALStartRow1, Ms176ExcelRowColumn.IALStartColumn).InsertData(importList).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Dotted)
                .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var maList = reportOutputForIALList.Skip(2).Take(4).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.IALStartRow2, Ms176ExcelRowColumn.IALStartColumn).InsertData(maList).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Dotted)
                .Border.SetInsideBorder(XLBorderStyleValues.Dotted)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var repairList = reportOutputForIALList.Skip(6).Take(1).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.IALStartRow3, Ms176ExcelRowColumn.IALStartColumn).InsertData(repairList).Style
                .Border.SetTopBorder(XLBorderStyleValues.Thin)
                .Border.SetBottomBorder(XLBorderStyleValues.Dotted)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var emptyList = reportOutputForIALList.TakeLast(2).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.IALStartRow4, Ms176ExcelRowColumn.IALStartColumn).InsertData(emptyList).Style
                .Border.SetTopBorder(XLBorderStyleValues.Dotted)
                .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                .Border.SetRightBorder(XLBorderStyleValues.Dotted)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            attachmentSheet.Ranges(Ms176ExcelRowColumn.IALStartColumn1).Style
                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        public async ValueTask<Stream> ReportOutputExcelWriterForSTM(XLWorkbook workBook, List<ReportOutputForSTM> reportOutputForSTMList, List<ReportOutputForBookedVolume> reportOutputForBookedVolumeList, string shippingNameEng)
        {
            var currentDate = DateTime.Now.ToString("yyyy/MM/dd");

            var attachmentSheet = workBook.Worksheet("KOBE(MITSUI)");
            attachmentSheet.Cell("B3").Value = currentDate;
            attachmentSheet.Cell("B5").Value = "To : " + shippingNameEng;

            attachmentSheet.Cell(Ms176ExcelRowColumn.STMStartRow, Ms176ExcelRowColumn.STMStartColumn).InsertData(reportOutputForSTMList).Style
                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                .Border.SetBottomBorder(XLBorderStyleValues.Thin);

            attachmentSheet.Cell(Ms176ExcelRowColumn.STMBookedVolumeStartRow, Ms176ExcelRowColumn.STMBookedVolumeStartColumn).InsertData(reportOutputForBookedVolumeList).Style
                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                .Border.SetBottomBorder(XLBorderStyleValues.Thin);

            attachmentSheet.Ranges(Ms176ExcelRowColumn.BookedVolumeCellRange).Style
                .Border.SetRightBorder(XLBorderStyleValues.Medium)
                .Border.SetBottomBorder(XLBorderStyleValues.Medium)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            attachmentSheet.Ranges(Ms176ExcelRowColumn.BookedVolumeHeaderCellRange).Style
                .Border.SetBottomBorder(XLBorderStyleValues.Medium);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        public async ValueTask<Stream> ReportOutputExcelWriterForWHL(XLWorkbook workBook, List<ReportOutputForWHL> reportOutputForWHLList)
        {
            var currentDate = DateTime.Now.ToString("yyyy/MM/dd");

            var attachmentSheet = workBook.Worksheet("Sheet1");

            attachmentSheet.Cell("F4").Value = currentDate;

            var importList = reportOutputForWHLList.Take(2).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.WHLStartRow1, Ms176ExcelRowColumn.WHLStartColumn).InsertData(importList).Style
                .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var soundList = reportOutputForWHLList.Skip(2).Take(2).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.WHLStartRow2, Ms176ExcelRowColumn.WHLStartColumn).InsertData(soundList).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Dotted)
                .Border.SetOutsideBorder(XLBorderStyleValues.Dotted)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var List = reportOutputForWHLList.Skip(4).Take(2).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.WHLStartRow3, Ms176ExcelRowColumn.WHLStartColumn).InsertData(List).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Dotted)
                .Border.SetOutsideBorder(XLBorderStyleValues.Dotted)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var DLList = reportOutputForWHLList.Skip(6).Take(1).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.WHLStartRow4, Ms176ExcelRowColumn.WHLStartColumn).InsertData(DLList).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Dotted)
                .Border.SetOutsideBorder(XLBorderStyleValues.Dotted)
                .Border.SetTopBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var emptyList = reportOutputForWHLList.Skip(7).Take(1).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.WHLStartRow5, Ms176ExcelRowColumn.WHLStartColumn).InsertData(emptyList).Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var emptyList1 = reportOutputForWHLList.Skip(8).Take(1).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.WHLStartRow6, Ms176ExcelRowColumn.WHLStartColumn).InsertData(emptyList1).Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var dailyEmptyList = reportOutputForWHLList.TakeLast(3);
            attachmentSheet.Cell(Ms176ExcelRowColumn.WHLStartRow7, Ms176ExcelRowColumn.WHLStartColumn).InsertData(dailyEmptyList).Style
                .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                .Border.SetTopBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            attachmentSheet.Ranges(Ms176ExcelRowColumn.WHLStartColumn1).Style
                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            attachmentSheet.Ranges(Ms176ExcelRowColumn.WHLStartColumn2).Style
                .Border.SetRightBorder(XLBorderStyleValues.Dotted)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            attachmentSheet.Ranges(Ms176ExcelRowColumn.WHLStartColumn3).Style
                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            attachmentSheet.Cells(Ms176ExcelRowColumn.WHLStartColumn4).Style
                .Border.SetRightBorder(XLBorderStyleValues.Dotted)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var stream = new MemoryStream();
            workBook.Worksheet(1).SetTabActive();
            workBook.SaveAs(stream);

            return stream;
        }

        public async ValueTask<Stream> ReportOutputExcelWriterForYML(XLWorkbook workBook, List<ReportOutputForYML> reportOutputForYMLList)
        {
            var currentDate = DateTime.Now.ToString("yyyy/MM/dd");

            var attachmentSheet = workBook.Worksheet("YML Depot　（各DEPOリスト)");

            attachmentSheet.Cell("C2").Value = currentDate;

            var rc2List = reportOutputForYMLList.Take(12).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.YMLRC2StartRow, Ms176ExcelRowColumn.YMLStartColumn).InsertData(rc2List).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var rc4List = reportOutputForYMLList.Skip(12).Take(12).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.YMLRC4StartRow, Ms176ExcelRowColumn.YMLStartColumn).InsertData(rc4List).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var rc6List = reportOutputForYMLList.Skip(24).Take(12).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.YMLRC6StartRow, Ms176ExcelRowColumn.YMLStartColumn).InsertData(rc6List).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var pc13List = reportOutputForYMLList.Skip(36).Take(12).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.YMLPC13StartRow, Ms176ExcelRowColumn.YMLStartColumn).InsertData(pc13List).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var pc167List = reportOutputForYMLList.Skip(48).Take(12).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.YMLPC167StartRow, Ms176ExcelRowColumn.YMLStartColumn).InsertData(pc167List).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var pc18List = reportOutputForYMLList.Skip(60).Take(12).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.YMLPC18StartRow, Ms176ExcelRowColumn.YMLStartColumn).InsertData(pc18List).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var y01List = reportOutputForYMLList.TakeLast(12).ToList();
            attachmentSheet.Cell(Ms176ExcelRowColumn.YMLY01StartRow, Ms176ExcelRowColumn.YMLStartColumn).InsertData(y01List).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        public async ValueTask PrepareDataForWHLYearly(XLWorkbook workBook, List<CurrentYearOfDate> currentYearOfDateList, YearlyExportData yearlyExportData, bool isWorkEndDateToday)
        {
            var currentYear = DateTime.Now.Year.ToString();
            var workSheet = workBook.Worksheet(2);

            var currentYearCell = workSheet.Cell("B4").Value.ToString();

            if (currentYearCell != currentYear)
                await InsertYearlyData(workSheet, workBook, currentYearOfDateList, currentYear);

            await InsertYearlyDataRecord(workSheet, yearlyExportData, isWorkEndDateToday);
            workBook.Save();
        }

        private async ValueTask InsertYearlyDataRecord(IXLWorksheet workSheet, YearlyExportData yearlyExportData, bool isWorkEndDateToday)
        {
            var currentMonth = "";

            if(isWorkEndDateToday)
                currentMonth = DateTime.Now.ToString("d-MMM", new CultureInfo("en-US"));
            else
                currentMonth = DateTime.Now.AddDays(-1).ToString("d-MMM", new CultureInfo("en-US"));

            var cell = workSheet.Column("B").CellsUsed(c => c.GetFormattedString() == currentMonth).FirstOrDefault();

            if (cell == null) return;

            int rowNumber = cell.Address.RowNumber;

            var currentCellC = string.Format("C{0}", rowNumber);
            workSheet.Cells(currentCellC).Value = yearlyExportData.Daily_Empty_Return_Dry_20;

            var currentCellD = string.Format("D{0}", rowNumber);
            workSheet.Cells(currentCellD).Value = yearlyExportData.Daily_Empty_Return_Dry_40;

            var currentCellE = string.Format("E{0}", rowNumber);
            workSheet.Cells(currentCellE).Value = yearlyExportData.Daily_Empty_Return_HQ_40;

            var currentCellF = string.Format("F{0}", rowNumber);
            workSheet.Cells(currentCellF).Value = yearlyExportData.Daily_Empty_Release_Dry_20;

            var currentCellG = string.Format("G{0}", rowNumber);
            workSheet.Cells(currentCellG).Value = yearlyExportData.Daily_Empty_Release_Dry_40;

            var currentCellH = string.Format("H{0}", rowNumber);
            workSheet.Cells(currentCellH).Value = yearlyExportData.Daily_Empty_Release_HQ_40;
        }

        private async ValueTask InsertYearlyData(IXLWorksheet workSheet, XLWorkbook workBook, List<CurrentYearOfDate> currentYearOfDateList, string currentYear)
        {
            bool isFirstSum = true;
            var currentCellC = "";
            var currentCellD = "";
            var currentCellE = "";
            var currentCellF = "";
            var currentCellG = "";
            var currentCellH = "";
            var currentCellI = "";
            var currentCellJ = "";
            var currentCellK = "";
            var currentCellL = "";
            var currentCellM = "";
            var currentCellN = "";

            workSheet.Cell("B4").Value = Convert.ToInt32(currentYear);

            var lastRow = workSheet.LastRowUsed().RowNumber();

            if (lastRow > 4)
                workSheet.Range(5, 2, lastRow, 14).Clear(XLClearOptions.Contents);

            workSheet.Cell(5, 2).InsertData(currentYearOfDateList);

            foreach (var row in workSheet.RowsUsed().Skip(4))
            {
                var rowNumber = row.RowNumber();
                var value = workSheet.Cell(string.Format("B{0}", rowNumber)).GetFormattedString();

                if (!value.Equals("SUM")) continue;

                var startRow = 5;
                var endRow = rowNumber - 1;

                if (!isFirstSum)
                    startRow = rowNumber - 7;

                isFirstSum = false;

                currentCellC = string.Format("C{0}", rowNumber);
                currentCellD = string.Format("D{0}", rowNumber);
                currentCellE = string.Format("E{0}", rowNumber);
                currentCellF = string.Format("F{0}", rowNumber);
                currentCellG = string.Format("G{0}", rowNumber);
                currentCellH = string.Format("H{0}", rowNumber);
                currentCellI = string.Format("I{0}", rowNumber);
                currentCellJ = string.Format("J{0}", rowNumber);
                currentCellK = string.Format("K{0}", rowNumber);
                currentCellL = string.Format("L{0}", rowNumber);
                currentCellM = string.Format("M{0}", rowNumber);
                currentCellN = string.Format("N{0}", rowNumber);

                string sumFormulaC = string.Format("=SUM(C{0}:C{1})", startRow, endRow);
                workSheet.Cells(currentCellC).FormulaA1 = sumFormulaC;

                string sumFormulaD = string.Format("=SUM(D{0}:D{1})", startRow, endRow);
                workSheet.Cells(currentCellD).FormulaA1 = sumFormulaD;

                string sumFormulaE = string.Format("=SUM(E{0}:E{1})", startRow, endRow);
                workSheet.Cells(currentCellE).FormulaA1 = sumFormulaE;

                string sumFormulaF = string.Format("=SUM(F{0}:F{1})", startRow, endRow);
                workSheet.Cells(currentCellF).FormulaA1 = sumFormulaF;

                string sumFormulaG = string.Format("=SUM(G{0}:G{1})", startRow, endRow);
                workSheet.Cells(currentCellG).FormulaA1 = sumFormulaG;

                string sumFormulaH = string.Format("=SUM(H{0}:H{1})", startRow, endRow);
                workSheet.Cells(currentCellH).FormulaA1 = sumFormulaH;

                string sumFormulaI = string.Format("=SUM(I{0}:I{1})", startRow, endRow);
                workSheet.Cells(currentCellI).FormulaA1 = sumFormulaI;

                string sumFormulaJ = string.Format("=SUM(J{0}:J{1})", startRow, endRow);
                workSheet.Cells(currentCellJ).FormulaA1 = sumFormulaJ;

                string sumFormulaK = string.Format("=SUM(K{0}:K{1})", startRow, endRow);
                workSheet.Cells(currentCellK).FormulaA1 = sumFormulaK;

                string sumFormulaL = string.Format("=SUM(L{0}:L{1})", startRow, endRow);
                workSheet.Cells(currentCellL).FormulaA1 = sumFormulaL;

                string sumFormulaM = string.Format("=SUM(M{0}:M{1})", startRow, endRow);
                workSheet.Cells(currentCellM).FormulaA1 = sumFormulaM;

                string sumFormulaN = string.Format("=SUM(N{0}:N{1})", startRow, endRow);
                workSheet.Cells(currentCellN).FormulaA1 = sumFormulaN;
            }
        }

        public class Ms176ExcelRowColumn
        {
            public static readonly int StartRow = 5;
            public static readonly int StartColumn = 1;
            public static readonly int EndColumn = 17;
            public static readonly int HeaderRow = 4;
            public static readonly int DataStartRow = 6;
            public static readonly int NoColumn = 1;
            public static readonly int ContainerSizeColumn = 3;
            public static readonly int OutDayColumn = 12;
            public static readonly int InDayColumn = 13;
            public static readonly int DetentionOverDayColumn = 14;
            public static readonly int ReExportPeriod = 17;
            public static readonly int IALStartRow1 = 7;
            public static readonly int IALStartRow2 = 10;
            public static readonly int IALStartRow3 = 15;
            public static readonly int IALStartRow4 = 27;
            public static readonly int IALStartColumn = 4;
            public static readonly string IALStartColumn1 = "F7:F13, H7:H13, J7:J13, F27:F28, H27:H28, J27:J28";
            public static readonly int STMStartRow = 8;
            public static readonly int STMStartColumn = 4;
            public static readonly int STMBookedVolumeStartRow = 17;
            public static readonly int STMBookedVolumeStartColumn = 2;
            public static readonly string BookedVolumeCellRange = "B17:B32,C17:C32";
            public static readonly string BookedVolumeHeaderCellRange = "B16:R16";
            public static readonly int WHLStartRow1 = 8;
            public static readonly int WHLStartRow2 = 11;
            public static readonly int WHLStartRow3 = 14;
            public static readonly int WHLStartRow4 = 17;
            public static readonly int WHLStartRow5 = 23;
            public static readonly int WHLStartRow6 = 24;
            public static readonly int WHLStartRow7 = 41;
            public static readonly int WHLStartColumn = 4;
            public static readonly string WHLStartColumn1 = "E8:E45, F8:F45, H8:H45,J8:J45, L8:L45";
            public static readonly string WHLStartColumn2 = "D8:D9,D40:D43,G8:G9,G40:G43,I8:I9,I40:I43, K8:K9,K40:K43";
            public static readonly string WHLStartColumn3 = "N8:N9";
            public static readonly string WHLStartColumn4 = "I21,K21,M21";
            public static readonly int YMLStartColumn = 3;
            public static readonly int YMLRC2StartRow = 7;
            public static readonly int YMLRC4StartRow = 24;
            public static readonly int YMLRC6StartRow = 41;
            public static readonly int YMLPC13StartRow = 58;
            public static readonly int YMLPC167StartRow = 75;
            public static readonly int YMLPC18StartRow = 92;
            public static readonly int YMLY01StartRow = 109;
        }
    }
}
