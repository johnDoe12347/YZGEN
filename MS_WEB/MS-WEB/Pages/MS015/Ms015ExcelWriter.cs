using ClosedXML.Excel;

namespace MS_WEB.Pages.MS015
{
    public class Ms015ExcelWriter : IMs015ExcelWriter
    {
        #region Constants
        public static string FT_20 = "20FT";
        public static string FT_40 = "40FT";
        public static string FR = "FR";
        public static string GP = "GP";
        public static string HG = "HG";
        public static string OQ = "OQ";
        public static string OT = "OT";
        public static string RF = "REF";
        public static string TK = "TK";
        public static string XX = "XX";
        public static string DG = "DG";
        public static string OOG = "OOG";
        public static string HC = "HC";
        public static string RQ = "RQ";
        public static string Total = "合計";
        private const int PageSizeBooking = 45;
        private const int PageSizeSpecialContainer = 85;
        #endregion

        private string VesselCd { get; set; }
        private string VesselName { get; set; }
        private string VoyageName { get; set; }
        private int TotalPages { get; set; }

        public async ValueTask<Stream> ExcelWriter(List<BookingCountReport> bookingCountReportList, List<BookingCountReportForSpecialContainer> bookingCountReportForSpecialContainerList, string vesselCd, string vesselName, string expVoyageNo)
        {
            XLWorkbook workBook = new XLWorkbook();

            await CreateExcelWrite(workBook, bookingCountReportList, bookingCountReportForSpecialContainerList, vesselCd, vesselName, expVoyageNo);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private async ValueTask CreateExcelWrite(XLWorkbook workBook, List<BookingCountReport> bookingCountReportList, List<BookingCountReportForSpecialContainer> bookingCountReportForSpecialContainerList, string vesselCd, string vesselName, string expVoyageNo)
        {
            TotalPages = 0;

            var totalShippingCdCount = bookingCountReportList.Sum(report => report.BookingCountReportForShippingCdList.Count);
            var bookingCountReportForShippingCdList = bookingCountReportList.SelectMany(report => report.BookingCountReportForShippingCdList).ToList();

            var bookingReportCount = Convert.ToInt32(Math.Ceiling((double)totalShippingCdCount / PageSizeBooking));
            TotalPages = bookingReportCount;

            var totalSpecialContainerCount = Convert.ToInt32(Math.Ceiling((double)bookingCountReportForSpecialContainerList.Count / PageSizeSpecialContainer));
            TotalPages += totalSpecialContainerCount;

            VesselCd = vesselCd;
            VesselName = vesselName;
            VoyageName = expVoyageNo;

            // Crate a new sheet for each Booking report page
            for (int i = 1; i <= bookingReportCount; i++)
            {
                // Add a new worksheet for each page
                var bookingCountReport = workBook.Worksheets.Add($"船積サマリー_{i}");
                SetupWorksheet(bookingCountReport);

                var currentPageReportList = GetCurrentPageReportList(bookingCountReportList, bookingCountReportForShippingCdList, i);
                int startRow = 1;
                CreateFirstPage(bookingCountReport, currentPageReportList, ref startRow, i);
            }

            // Create a new sheet for each special container report page
            for (int i = 1; i <= totalSpecialContainerCount; i++)
            {
                // Add a new worksheet for each special container page
                var bookingCountReport = workBook.Worksheets.Add($"船積サマリー_{i + bookingReportCount}");
                SetupWorksheet(bookingCountReport);

                var currentPageReportForSpecialContainerList = bookingCountReportForSpecialContainerList
                    .OrderBy(x => x.SPL)
                    .Skip(PageSizeSpecialContainer * (i - 1))
                    .Take(PageSizeSpecialContainer)
                    .ToList();

                CreateSecondPage(bookingCountReport, 1, currentPageReportForSpecialContainerList, i + bookingReportCount);
            }
        }

        private void SetupWorksheet(IXLWorksheet worksheet)
        {
            worksheet.Column("1").Width = 3;
            worksheet.Column(Ms015ExcelRowColumn.StartColumn).Width = 10;
            worksheet.Column(Ms015ExcelRowColumn.StartShippingCdColumn).Width = 10;
            worksheet.Column(Ms015ExcelRowColumn.TableEndColumn).Width = 15;
            worksheet.Column(Ms015ExcelRowColumn.StartFreightFormCdColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Columns(Ms015ExcelRowColumn.StartFreightFormCdColumn, Ms015ExcelRowColumn.EndContainerCountColumn).Width = 5;
            worksheet.PageSetup.PaperSize = XLPaperSize.LedgerPaper;
            worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
            worksheet.PageSetup.FitToPages(1, TotalPages);
        }

        private List<BookingCountReport> GetCurrentPageReportList(List<BookingCountReport> bookingCountReportList, List<BookingCountReportForShippingCd> bookingCountReportForShippingCdList, int pageIndex)
        {
            var pageSize = PageSizeBooking * (pageIndex - 1);
            var currentPageBookingForShippingCd = bookingCountReportForShippingCdList.OrderBy(x => x.POD).Skip(pageSize).Take(PageSizeBooking).ToList();

            var currentPageReportList = bookingCountReportList
                .Where(item => currentPageBookingForShippingCd.Any(partial => item.POD.Contains(partial.POD)))
                .ToList();

            var bookingTotalRowsCount = currentPageReportList.Sum(b => b.BookingCountReportForShippingCdList.Count);
            if (bookingTotalRowsCount > PageSizeBooking)
            {
                currentPageReportList.RemoveAt(currentPageReportList.Count - 1);
            }

            return currentPageReportList;
        }

        private void CreateFirstPage(IXLWorksheet worksheet, List<BookingCountReport> bookingCountReportList, ref int startRow, int currentPage)
        {
            CreateTableHeader(worksheet, startRow, currentPage);
            CreateColumnHeader(worksheet, startRow);
            CreateTableData(worksheet, bookingCountReportList, startRow);

            var bookingTotalRowsCount = bookingCountReportList.Sum(b => b.BookingCountReportForShippingCdList.Count);
            startRow += 12 + (2 * bookingTotalRowsCount);
            worksheet.PageSetup.AddHorizontalPageBreak(startRow);
            worksheet.PageSetup.AddVerticalPageBreak(Ms015ExcelRowColumn.TableEndColumn);
        }

        private void CreateSecondPage(IXLWorksheet worksheet, int secondPageStartRow, List<BookingCountReportForSpecialContainer> bookingCountReportForSpecialContainerList, int currentPage)
        {
            CreateTableHeaderForSecondPage(worksheet, secondPageStartRow, currentPage);
            CreateColumnHeaderForSecondPage(worksheet, secondPageStartRow);
            CreateTableDataForSecondPage(worksheet, secondPageStartRow, bookingCountReportForSpecialContainerList);

            secondPageStartRow += 10 + PageSizeSpecialContainer;
            worksheet.PageSetup.AddHorizontalPageBreak(secondPageStartRow);
            worksheet.PageSetup.AddVerticalPageBreak(Ms015ExcelRowColumn.TableEndColumn);
        }

        private void CreateTableHeader(IXLWorksheet worksheet, int startRow, int currentPage)
        {
            var dateTimeRow = startRow + 1;
            worksheet.Cell($"B{dateTimeRow}").Value = $"印刷日 : {DateTime.Now:yyyy/MM/dd HH:mm}";
            worksheet.Range($"B{dateTimeRow}:E{dateTimeRow}").Merge().Style.Font.SetBold().Font.FontSize = 12;

            worksheet.Cell($"AB{dateTimeRow}").Value = $"ページ : {currentPage}/{TotalPages}";
            worksheet.Range($"AB{dateTimeRow}:AC{dateTimeRow}").Merge().Style.Font.SetBold().Font.FontSize = 12;
            worksheet.Range($"AB{dateTimeRow}:AC{dateTimeRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

            var titleRow = startRow + 5;
            worksheet.Cell($"B{titleRow}").Value = "船積サマリー";
            worksheet.Range($"B{titleRow}:AB{titleRow}").Merge().Style.Font.SetBold().Font.FontSize = 20;
            worksheet.Range($"B{titleRow}:AB{titleRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var vesselRow = startRow + 7;
            worksheet.Cell($"B{vesselRow}").Value = $"本船名 : {VesselCd} {VesselName}";
            worksheet.Range($"B{vesselRow}:H{vesselRow}").Merge().Style.Font.SetBold().Font.FontSize = 14;

            worksheet.Cell($"I{vesselRow}").Value = $"輸出ＶＯＹ : {VoyageName}";
            worksheet.Range($"I{vesselRow}:M{vesselRow}").Merge().Style.Font.SetBold().Font.FontSize = 14;

            worksheet.Range($"B{dateTimeRow}:AC{dateTimeRow}").Style.Border.BottomBorder = XLBorderStyleValues.Medium;
            worksheet.Range($"B{startRow + 3}:AC{startRow + 3}").Style.Border.TopBorder = XLBorderStyleValues.Medium;
            worksheet.Row(startRow + 2).Height = 5;
        }

        private void CreateColumnHeader(IXLWorksheet bookingCountReport, int startrows)
        {
            #region
            var columnHeaderStartCell = startrows + 9;
            var columnHeaderEndCell = columnHeaderStartCell + 1;

            bookingCountReport.Cell("B" + columnHeaderStartCell).Value = "POD";
            var podRange = bookingCountReport.Range("B" + columnHeaderStartCell + ":B" + columnHeaderEndCell);
            podRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            podRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            podRange.Merge().Style.Font.FontSize = 12;

            bookingCountReport.Cell("C" + columnHeaderStartCell).Value = "船社";
            var shippingCdRange = bookingCountReport.Range("C" + columnHeaderStartCell + ":C" + columnHeaderEndCell);
            shippingCdRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            shippingCdRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            shippingCdRange.Merge().Style.Font.FontSize = 12;

            bookingCountReport.Cell("AC" + columnHeaderStartCell).Value = "W/T";
            var wtRange = bookingCountReport.Range("AC" + columnHeaderStartCell + ":AC" + columnHeaderEndCell);
            wtRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            wtRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            wtRange.Merge().Style.Font.FontSize = 12;

            bookingCountReport.Cell("D" + columnHeaderStartCell).Value = "SPL";
            bookingCountReport.Cell("D" + columnHeaderStartCell).Style.Font.FontSize = 12;
            bookingCountReport.Cell("D" + columnHeaderStartCell).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            bookingCountReport.Cell("D" + columnHeaderEndCell).Value = "F/E";
            bookingCountReport.Cell("D" + columnHeaderEndCell).Style.Font.FontSize = 12;
            bookingCountReport.Cell("D" + columnHeaderEndCell).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            #endregion

            /*
             * 20 FT
             */
            #region
            bookingCountReport.Cell("E" + columnHeaderStartCell).Value = FT_20;
            var ft20Range = bookingCountReport.Range("E" + columnHeaderStartCell + ":O" + columnHeaderStartCell);
            ft20Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ft20Range.Merge().Style.Font.FontSize = 12;

            bookingCountReport.Cell("E" + columnHeaderEndCell).Value = FR;
            bookingCountReport.Cell("F" + columnHeaderEndCell).Value = GP;
            bookingCountReport.Cell("G" + columnHeaderEndCell).Value = HG;
            bookingCountReport.Cell("H" + columnHeaderEndCell).Value = OQ;
            bookingCountReport.Cell("I" + columnHeaderEndCell).Value = OT;
            bookingCountReport.Cell("J" + columnHeaderEndCell).Value = RF;
            bookingCountReport.Cell("K" + columnHeaderEndCell).Value = TK;
            bookingCountReport.Cell("L" + columnHeaderEndCell).Value = XX;
            bookingCountReport.Cell("M" + columnHeaderEndCell).Value = DG;
            bookingCountReport.Cell("N" + columnHeaderEndCell).Value = OOG;
            bookingCountReport.Cell("O" + columnHeaderEndCell).Value = Total;
            #endregion

            /*
             * 40 FT
             */
            #region
            bookingCountReport.Cell("P" + columnHeaderStartCell).Value = FT_40;
            var ft40Range = bookingCountReport.Range("P" + columnHeaderStartCell + ":AB" + columnHeaderStartCell);
            ft40Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ft40Range.Merge().Style.Font.FontSize = 12;

            bookingCountReport.Cell("P" + columnHeaderEndCell).Value = FR;
            bookingCountReport.Cell("Q" + columnHeaderEndCell).Value = GP;
            bookingCountReport.Cell("R" + columnHeaderEndCell).Value = HC;
            bookingCountReport.Cell("S" + columnHeaderEndCell).Value = HG;
            bookingCountReport.Cell("T" + columnHeaderEndCell).Value = OQ;
            bookingCountReport.Cell("U" + columnHeaderEndCell).Value = OT;
            bookingCountReport.Cell("V" + columnHeaderEndCell).Value = RF;
            bookingCountReport.Cell("W" + columnHeaderEndCell).Value = RQ;
            bookingCountReport.Cell("X" + columnHeaderEndCell).Value = TK;
            bookingCountReport.Cell("Y" + columnHeaderEndCell).Value = XX;
            bookingCountReport.Cell("Z" + columnHeaderEndCell).Value = DG;
            bookingCountReport.Cell("AA" + columnHeaderEndCell).Value = OOG;
            bookingCountReport.Cell("AB" + columnHeaderEndCell).Value = Total;
            #endregion

            bookingCountReport.Range("E" + columnHeaderEndCell + ":AB" + columnHeaderEndCell).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            bookingCountReport.Range("E" + columnHeaderEndCell + ":AB" + columnHeaderEndCell).Style.Font.FontSize = 12;

        }

        private void CreateTableData(IXLWorksheet worksheet, List<BookingCountReport> bookingCountReportList, int startRow)
        {
            int shippingLineIndex = 0;
            int row = startRow + Ms015ExcelRowColumn.StartRow;
            int podStartRow = startRow + Ms015ExcelRowColumn.StartRow;

            foreach (var insertData in bookingCountReportList)
            {
                worksheet.Cell(podStartRow, Ms015ExcelRowColumn.StartColumn).Value = insertData.POD;

                foreach (var shippingLine in insertData.BookingCountReportForShippingCdList)
                {
                    int shippingLineStartRow = startRow + Ms015ExcelRowColumn.StartRow + shippingLineIndex;
                    int fullContainerStartRow = shippingLineStartRow;
                    int emptyContainerStartRow = shippingLineStartRow + 1;

                    worksheet.Cell(row, 3).Value = shippingLine.ShippingCd;

                    int row1 = fullContainerStartRow + shippingLineIndex;
                    int row2 = emptyContainerStartRow + shippingLineIndex;
                    var shippingCdRange = worksheet.Range($"C{row1}:C{row2}");
                    shippingCdRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    shippingCdRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    shippingCdRange.Merge();

                    worksheet.Cell(row1, 4).InsertData(shippingLine.BookingCountReportForFullList);
                    worksheet.Cell(row2, 4).InsertData(shippingLine.BookingCountReportForEmptyList);

                    shippingLineIndex++;
                    row += 2;
                }

                int podRowsCount = row - 1;
                var podRange = worksheet.Range($"B{podStartRow}:B{podRowsCount}");
                podRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                podRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                podRange.Merge();

                worksheet.Range($"AC{podStartRow}:AC{podRowsCount}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                podStartRow = row;
            }

            foreach (var cell in worksheet.CellsUsed())
            {
                if (cell.Value.ToString() == "0")
                {
                    cell.Value = "";
                }
                else if (double.TryParse(cell.Value.ToString(), out double result))
                {
                    cell.Style.NumberFormat.Format = "#,##0";
                }
            }

            worksheet.Range(startRow + Ms015ExcelRowColumn.TableStartRow, Ms015ExcelRowColumn.StartColumn, row - 1, Ms015ExcelRowColumn.TableEndColumn).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);
        }

        private void CreateTableHeaderForSecondPage(IXLWorksheet worksheet, int secondPage, int currentPage)
        {
            secondPage = secondPage + 1;
            worksheet.Cell("B" + secondPage).Value = "印刷日 : " + DateTime.Now.ToString("yyyy/MM/dd HH:mm");
            var printDateRange = worksheet.Range("B" + secondPage + ":E" + secondPage);
            printDateRange.Merge().Style.Font.SetBold().Font.FontSize = 12;

            worksheet.Cell("AB" + secondPage).Value = "ページ : " + currentPage + "/ " + TotalPages;
            var pageRange = worksheet.Range("AB" + secondPage + ":AC" + secondPage);
            pageRange.Merge().Style.Font.SetBold().Font.FontSize = 12;
            pageRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

            var titleRange = secondPage + 4;
            worksheet.Cell("B" + titleRange).Value = "船積サマリー";
            var titleFormatRange = worksheet.Range("B" + titleRange + ":AC" + titleRange);
            titleFormatRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            titleFormatRange.Merge().Style.Font.SetBold().Font.FontSize = 20;

            var vesselRange = titleRange + 2;
            worksheet.Cell("B" + vesselRange).Value = $"本船名 : {VesselCd} {VesselName}";
            var vesselNameRange = worksheet.Range("B" + vesselRange + ":H" + vesselRange);
            vesselNameRange.Merge().Style.Font.SetBold().Font.FontSize = 14;

            worksheet.Cell("I" + vesselRange).Value = "輸出ＶＯＹ : " + VoyageName;
            var voyNameRange = worksheet.Range("I" + vesselRange + ":M" + vesselRange);
            voyNameRange.Merge().Style.Font.SetBold().Font.FontSize = 14;

            var containerRange = vesselRange + 1;
            worksheet.Cell("B" + containerRange).Value = "★ SPECIAL CONTAINERS ( DG / REF / OOG / OD / UD )";
            var specialContainerRange = worksheet.Range("B" + containerRange + ":M" + containerRange);
            specialContainerRange.Merge().Style.Font.SetBold().Font.FontSize = 14;

            var borderRange1 = worksheet.Range("B" + secondPage + ":AC" + secondPage);
            borderRange1.Style.Border.BottomBorder = XLBorderStyleValues.Medium;

            var bolderRange = secondPage + 1;
            var borderRange2 = worksheet.Range("B" + bolderRange + ":AC" + bolderRange);
            borderRange2.Style.Border.BottomBorder = XLBorderStyleValues.Medium;
            worksheet.Row(bolderRange).Height = 5;
        }

        private void CreateColumnHeaderForSecondPage(IXLWorksheet worksheet, int secondPage)
        {
            #region
            var columnHeaderRange = secondPage + 10;
            worksheet.Cell("C" + columnHeaderRange).Value = "SPL";
            worksheet.Cell("C" + columnHeaderRange).Style.Font.SetBold().Font.FontSize = 12;
            worksheet.Cell("C" + columnHeaderRange).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

            worksheet.Cell("D" + columnHeaderRange).Value = "コンテナ番号";
            var containerNoRange = worksheet.Range("D" + columnHeaderRange + ":F" + columnHeaderRange);
            containerNoRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            containerNoRange.Merge().Style.Font.SetBold().Font.FontSize = 12;

            worksheet.Cell("G" + columnHeaderRange).Value = "REMARKS";
            var remarkRange = worksheet.Range("G" + columnHeaderRange + ":I" + columnHeaderRange);
            remarkRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            remarkRange.Merge().Style.Font.SetBold().Font.FontSize = 12;

            var borderRange1 = worksheet.Range("C" + columnHeaderRange + ":J" + columnHeaderRange);
            borderRange1.Style.Border.BottomBorder = XLBorderStyleValues.Medium;
            #endregion
        }

        private void CreateTableDataForSecondPage(IXLWorksheet worksheet, int secondPage, List<BookingCountReportForSpecialContainer> bookingCountReportForSpecialContainerList)
        {
            var startRow = secondPage + 11;

            foreach (var container in bookingCountReportForSpecialContainerList)
            {
                #region // SPL
                worksheet.Cell("C" + startRow).Value = container.SPL;
                var splRange = worksheet.Range("C" + startRow);
                splRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                #endregion

                #region // Container No
                worksheet.Cell("D" + startRow).Value = container.ContainerNo;
                var containerRange = worksheet.Range("D" + startRow + ":F" + startRow + "");
                containerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                containerRange.Merge();
                #endregion

                #region // DangerImdg1
                worksheet.Cell("G" + startRow).Value = container.DangerImdg1;
                var dangerImdg1Range = worksheet.Range("G" + startRow + ":H" + startRow + "");
                dangerImdg1Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerImdg1Range.Merge();

                worksheet.Cell("I" + startRow).Value = container.DangerUn1;
                var dangerUn1Range = worksheet.Range("I" + startRow + ":J" + startRow + "");
                dangerUn1Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerUn1Range.Merge();
                #endregion

                #region // DangerImdg2
                worksheet.Cell("K" + startRow).Value = container.DangerImdg2;
                var dangerImdg2Range = worksheet.Range("K" + startRow + ":L" + startRow + "");
                dangerImdg2Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerImdg2Range.Merge();

                worksheet.Cell("M" + startRow).Value = container.DangerUn2;
                var dangerUn2Range = worksheet.Range("M" + startRow + ":N" + startRow + "");
                dangerUn2Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerUn2Range.Merge();
                #endregion

                #region // DangerImdg3
                worksheet.Cell("O" + startRow).Value = container.DangerImdg3;
                var dangerImdg3Range = worksheet.Range("O" + startRow + ":P" + startRow + "");
                dangerImdg3Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerImdg3Range.Merge();

                worksheet.Cell("Q" + startRow).Value = container.DangerUn3;
                var dangerUn3Range = worksheet.Range("Q" + startRow + ":R" + startRow + "");
                dangerUn3Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerUn3Range.Merge();
                #endregion

                #region // DangerImdg4
                worksheet.Cell("S" + startRow).Value = container.DangerImdg4;
                var dangerImdg4Range = worksheet.Range("S" + startRow + ":T" + startRow + "");
                dangerImdg4Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerImdg4Range.Merge();

                worksheet.Cell("U" + startRow).Value = container.DangerUn4;
                var dangerUn4Range = worksheet.Range("U" + startRow + ":V" + startRow + "");
                dangerUn4Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerUn4Range.Merge();
                #endregion

                #region // DangerImdg5
                worksheet.Cell("W" + startRow).Value = container.DangerImdg5;
                var dangerImdg5Range = worksheet.Range("W" + startRow + ":X" + startRow + "");
                dangerImdg5Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerImdg5Range.Merge();

                worksheet.Cell("Y" + startRow).Value = container.DangerUn5;
                var dangerUn5Range = worksheet.Range("Y" + startRow + ":Z" + startRow + "");
                dangerUn5Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerUn5Range.Merge();
                #endregion

                startRow++;
            }
        }

        public class Ms015ExcelRowColumn
        {
            public static readonly int StartRow = 11;
            public static readonly int StartColumn = 2;
            public static readonly int StartShippingCdColumn = 3;
            public static readonly int StartFreightFormCdColumn = 4;
            public static readonly int EndContainerCountColumn = 28;
            public static readonly int TableStartRow = 9;
            public static readonly int TableEndColumn = 29;
            public static readonly int BondedLedgerTableStartRow = 3;
            public static readonly int BondedLedgerTableStartColumn = 1;
            public static readonly int BondedLedgerTableEndColumn = 22;
            public static readonly int BookingContainerTableEndColumn = 20;
            public static readonly int BookingContainerTableStartRow = 3;
        }

        public async ValueTask<Stream> BondedLedgerExcelWriter(List<TotalBondedLedgerReport> bondedLedgerReportList, List<string> shippingCdCount, BondedLedgerReportHeader bondedLedgerReportHeader)
        {
            XLWorkbook workBook = new XLWorkbook();

            await CreateBondedLedgerExcelWrite(workBook, bondedLedgerReportList, shippingCdCount, bondedLedgerReportHeader);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private async ValueTask CreateBondedLedgerExcelWrite(XLWorkbook workBook, List<TotalBondedLedgerReport> bondedLedgerReportList, List<string> shippingCdCount, BondedLedgerReportHeader bondedLedgerReportHeader)
        {
            foreach (var item in bondedLedgerReportList)
            {
                var worksheet = workBook.Worksheets.Add(item.ShippingCd);

                CreateBondedLedgerTableHeader(worksheet, bondedLedgerReportHeader);
                CreateBondedLedgerColumnHeader(worksheet);
                CreateBondedLedgerTableData(worksheet, item.BondedLedgerReportList);
                SetupBondedLedgerWorkSheet(worksheet, item.BondedLedgerReportList);
            }
        }

        private void CreateBondedLedgerTableHeader(IXLWorksheet worksheet, BondedLedgerReportHeader bondedLedgerReportHeader)
        {
            #region // Table Header
            int firstRow = 1, secondRow = 2;

            // Set row heights
            worksheet.Row(firstRow).Height = 33;
            worksheet.Row(secondRow).Height = 33;

            // Set default font
            worksheet.Style.Font.FontName = "ＭＳ ゴシック";

            // --- First Row Headers ---
            worksheet.Cell($"L{firstRow}").Value = "輸出保税台帳";
            worksheet.Range($"L{firstRow}:M{firstRow}").Style
                .Font.SetBold().Font.SetFontSize(14)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

            worksheet.Cell($"S{firstRow}").Value = "保税名称";
            worksheet.Range($"S{firstRow}").Style
                .Font.SetFontSize(9)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

            worksheet.Cell($"T{firstRow}").Value = bondedLedgerReportHeader.BondedAreaName;
            worksheet.Range($"T{firstRow}:V{firstRow}").Style
                .Font.SetFontSize(9)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

            // --- Second Row Header/Values ---
            var cells = new (string CellRef, string Value)[]
            {
                ($"A{secondRow}", "本船名"),
                ($"C{secondRow}", bondedLedgerReportHeader.ShippingName),
                ($"E{secondRow}", "Voy No."),
                ($"F{secondRow}", bondedLedgerReportHeader.VoyageNo),
                ($"K{secondRow}", "出港年月日"),
                ($"L{secondRow}", bondedLedgerReportHeader.Etd),
                ($"S{secondRow}", "船会社"),
                ($"T{secondRow}", bondedLedgerReportHeader.ShippingNmJpn)
            };

            foreach (var (cellRef, value) in cells)
            {
                var cell = worksheet.Cell(cellRef);
                cell.Value = value;
                cell.Style.Font.FontSize = 9;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }
            #endregion
        }

        private void CreateBondedLedgerColumnHeader(IXLWorksheet worksheet)
        {
            const int headerRow = 3;
            const string fontName = "ＭＳ ゴシック";
            const int fontSize = 9;

            worksheet.Row(headerRow).Height = 33;

            var columns = new (string Column, double Width, string Header)[]
            {
                ("A", 4.14, "No."),
                ("B", 2.71, "F/E"),
                ("C", 14.54, "Booking No."),
                ("D", 5.86, "POD"),
                ("E", 6.86, "Final"),
                ("F", 11, "コンテナNo."),
                ("G", 4.43, "SZ/TP"),
                ("H", 10.57, "Seal"),
                ("I", 10.57, "検査"),
                ("J", 7.71, "検査日"),
                ("K", 15.57, "品名"),
                ("L", 5.71, "搬入日"),
                ("M", 10.43, "通関業者"),
                ("N", 8.71, "許可・承\r\n認No."),
                ("O", 8.86, "許可・\r\n承認年月日"),
                ("P", 9.71, "積リスト\r\n番号"),
                ("Q", 6.86, "積リスト\r\n許可日"),
                ("R", 6.14, "搬出\r\n年月日"),
                ("S", 6.57, "IMO"),
                ("T", 8.29, "UN"),
                ("U", 10, "設定温度"),
                ("V", 11, "リマーク"),
            };

            foreach (var (col, width, title) in columns)
            {
                worksheet.Column(col).Width = width;

                var cell = worksheet.Cell($"{col}{headerRow}");
                cell.Value = title;

                cell.Style.Font.FontName = fontName;
                cell.Style.Font.FontSize = fontSize;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
        }

        private void CreateBondedLedgerTableData(IXLWorksheet worksheet, List<BondedLedgerReport> bondedLedgerReportList)
        {
            int currentRow = 4;
            int rowNo = 1;

            foreach (var data in bondedLedgerReportList)
            {
                int startBookingRow = currentRow;

                if (data.ContainerInfoList == null || data.ContainerInfoList.Count == 0)
                {
                    // No containers: Write one booking row only
                    WriteBookingLevelData(worksheet, data, currentRow, rowNo);
                    ApplyRowStyling(worksheet, currentRow);
                    currentRow++;
                    rowNo++;
                    continue;
                }

                // Write container rows
                foreach (var container in data.ContainerInfoList)
                {
                    var seals = container.Seal ?? new List<string>();
                    int sealCount = Math.Max(seals.Count, 1);
                    int startContainerRow = currentRow;

                    // Pod (D)
                    worksheet.Cell($"D{startContainerRow}").Value = container.Pod;
                    // FinalDestinationCd (E)
                    worksheet.Cell($"E{startContainerRow}").Value = container.FinalDestinationCd;
                    // Container No (F)
                    worksheet.Cell($"F{startContainerRow}").Value = container.ContainerNo;
                    // Size Type (G)
                    worksheet.Cell($"G{startContainerRow}").Value = container.SizeType;
                    // DeliveryDate (L)
                    worksheet.Cell($"L{startContainerRow}").Value = container.DeliveryDate;
                    // GateOutDate(R)
                    worksheet.Cell($"R{startContainerRow}").Value = container.GateOutDate;
                    // CurrentReeferTempUnit(U)
                    worksheet.Cell($"U{startContainerRow}").Value = container.CurrentReeferTempUnit;
                    // InspectionNm(I)
                    worksheet.Cell($"I{startContainerRow}").Value = container.InspectionNm;
                    // InspectionDate(J)
                    worksheet.Cell($"J{startContainerRow}").Value = container.InspectionDate;

                    for (int j = 0; j < sealCount; j++)
                    {
                        // Column E - Seal
                        worksheet.Cell($"H{currentRow}").Value = (j < seals.Count) ? seals[j] : "";
                        ApplyRowStyling(worksheet, currentRow);
                        currentRow++;
                    }

                    // Imo(S)
                    if (!string.IsNullOrWhiteSpace(container.Imo))
                        worksheet.Range($"S{startContainerRow}:S{currentRow - 1}").Merge().Value = container.Imo;
                    // Un(T)
                    if (!string.IsNullOrWhiteSpace(container.Un))
                        worksheet.Range($"T{startContainerRow}:T{currentRow - 1}").Merge().Value = container.Un;
                }

                // Merge booking-level cells across all container rows
                WriteBookingLevelData(worksheet, data, startBookingRow, rowNo, currentRow - 1);
                rowNo++;
            }

            // Apply border to the table area
            if (currentRow > 4)
            {
                worksheet.Range(
                    Ms015ExcelRowColumn.BondedLedgerTableStartRow,
                    Ms015ExcelRowColumn.BondedLedgerTableStartColumn,
                    currentRow - 1,
                    Ms015ExcelRowColumn.BondedLedgerTableEndColumn
                )
                .Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);
            }
        }

        private void ApplyRowStyling(IXLWorksheet worksheet, int row)
        {
            for (char col = 'A'; col <= 'Z'; col++)
            {
                var cell = worksheet.Cell($"{col}{row}");
                cell.Style.Font.FontSize = 9;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                cell.Style.Alignment.WrapText = true;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
        }

        private void WriteBookingLevelData(IXLWorksheet worksheet, BondedLedgerReport data, int fromRow, int rowNo, int? toRow = null)
        {
            int endRow = toRow ?? fromRow;

            worksheet.Range($"A{fromRow}:A{endRow}").Merge().Value = rowNo;
            worksheet.Range($"B{fromRow}:B{endRow}").Merge().Value = data.FreigtFormCd;
            worksheet.Range($"C{fromRow}:C{endRow}").Merge().Value = data.BookingNo;
            worksheet.Range($"K{fromRow}:K{endRow}").Merge().Value = data.CommodityNmJpn;
            worksheet.Range($"M{fromRow}:M{endRow}").Merge().Value = data.OperatorNmJpn;
            worksheet.Range($"N{fromRow}:N{endRow}").Merge().Value = data.PermissionNo;
            worksheet.Range($"O{fromRow}:O{endRow}").Merge().Value = data.PermissionDate;
            worksheet.Range($"P{fromRow}:P{endRow}").Merge().Value = data.LdListNo;
            worksheet.Range($"Q{fromRow}:Q{endRow}").Merge().Value = data.LdListDate;
            worksheet.Range($"V{fromRow}:V{endRow}").Merge().Value = data.Remarks;
        }

        private void SetupBondedLedgerWorkSheet(IXLWorksheet worksheet, List<BondedLedgerReport> bondedLedgerReportList)
        {
            int containerRowCount = bondedLedgerReportList.Sum(x => x.ContainerInfoList.Count());

            int startRow = Ms015ExcelRowColumn.BondedLedgerTableStartRow;
            int endRow = startRow + containerRowCount;

            int startCol = Ms015ExcelRowColumn.BondedLedgerTableStartColumn;
            int endCol = Ms015ExcelRowColumn.BondedLedgerTableEndColumn;

            worksheet.Range(startRow, startCol, endRow, endCol).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);

            // Page setup for printing
            worksheet.PageSetup.PaperSize = XLPaperSize.LedgerPaper;
            worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
            worksheet.PageSetup.FitToPages(1, bondedLedgerReportList.Count);
            worksheet.PageSetup.AddVerticalPageBreak(endCol);
        }

        public async ValueTask<Stream> BookingContainerExcelWriter(List<BookingContainerReport> bookingContainerList, BookingContainerReportHeader bookingContainerHeader)
        {
            XLWorkbook workBook = new XLWorkbook();

            await CreateBookingContainerExcelWrite(workBook, bookingContainerList, bookingContainerHeader);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private async ValueTask CreateBookingContainerExcelWrite(XLWorkbook workBook, List<BookingContainerReport> bookingContainerList, BookingContainerReportHeader bookingContainerHeader)
        {
            var worksheet = workBook.AddWorksheet();

            CreateBookingContainerTableHeader(worksheet, bookingContainerHeader);
            CreateBookingContainerColumnHeader(worksheet);
            CreateBookingContainerTableData(worksheet, bookingContainerList);
            SetupBookingContainerWorkSheet(worksheet, bookingContainerList);
        }

        private void CreateBookingContainerTableHeader(IXLWorksheet worksheet, BookingContainerReportHeader bookingContainerHeader)
        {
            #region // Table Header
            const int firstRow = 1, secondRow = 2;

            // Set default font
            worksheet.Style.Font.FontName = "ＭＳ ゴシック";

            // --- First Row Headers ---
            worksheet.Cell($"A{firstRow}").Value = "BOOKING CONTAINER LIST";
            worksheet.Range($"A{firstRow}:T{firstRow}").Merge().Style
                  .Font.SetBold().Font.SetFontSize(18)
                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            worksheet.Cell($"T{secondRow}").Style
                  .Border.SetRightBorder(XLBorderStyleValues.Thin);

            // --- Second Row Header/Values ---
            var cells = new (string CellRef, string Value)[]
            {
                ($"A{secondRow}", "本船 " +bookingContainerHeader.ShippingName),
                ($"E{secondRow}", "VOY " + bookingContainerHeader.VoyageNo),
                ($"L{secondRow}", "船社 " +bookingContainerHeader.ShippingCd),
            };

            foreach (var (cellRef, value) in cells)
            {
                var cell = worksheet.Cell(cellRef);
                cell.Value = value;
                cell.Style.Font.FontSize = 9;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                cell.Style.Border.SetLeftBorder(XLBorderStyleValues.Thin);
            }
            #endregion
        }

        private void CreateBookingContainerColumnHeader(IXLWorksheet worksheet)
        {
            const int headerRow = 3;
            const string fontName = "ＭＳ ゴシック";
            const int fontSize = 9;

            var columns = new (string Column, double Width, string Header)[]
            {
                ("A", 8.29, "船社"),
                ("B", 10.71, "BOOKING"),
                ("C", 18.0, "乙仲"),
                ("D", 18.0, "荷主"),
                ("E", 18.0, "品名"),
                ("F", 11.57, "コンテナ番号"),
                ("G", 7.29, "ゲート搬入"),
                ("H", 10.71, "Seel No"),
                ("I", 2.86, "SZ"),
                ("J", 2.86, "TP"),
                ("K", 3.14, "F/E"),
                ("L", 12.71, "ロケーション"),
                ("M", 6.57, "POD"),
                ("N", 6.57, "F.Dest"),
                ("O", 8.29, "GW"),
                ("P", 8.29, "IMDG"),
                ("Q", 8.29, "UN"),
                ("R", 8.29, "設定温度"),
                ("S", 8.29, "O/D"),
                ("T", 8.29, "Remark"),
            };

            foreach (var (col, width, title) in columns)
            {
                worksheet.Column(col).Width = width;

                var cell = worksheet.Cell($"{col}{headerRow}");
                cell.Value = title;

                cell.Style.Font.FontName = fontName;
                cell.Style.Font.FontSize = fontSize;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
        }

        private void CreateBookingContainerTableData(IXLWorksheet worksheet, List<BookingContainerReport> bookingContainerList)
        {
            int currentRow = 4;

            foreach (var data in bookingContainerList)
            {
                foreach (var container in data.BookingContainerInfoList)
                {
                    var seals = container.Seal ?? new List<string>();
                    int sealCount = Math.Max(seals.Count, 1);
                    int startRow = currentRow;

                    // Container No (F)
                    worksheet.Cell($"F{startRow}").Value = container.ContainerNo;
                    // GateInDate (G)
                    worksheet.Cell($"G{startRow}").Value = container.GateInDate;
                    // Size (I)
                    worksheet.Cell($"I{startRow}").Value = container.Size;
                    // Type(J)
                    worksheet.Cell($"J{startRow}").Value = container.Type;
                    // FreightFormCd(K)
                    worksheet.Cell($"K{startRow}").Value = container.FreightFormCd;
                    // Location(L)
                    worksheet.Cell($"L{startRow}").Value = container.Location;
                    // Pod(M)
                    worksheet.Cell($"M{startRow}").Value = container.Pod;
                    // FinalDestinationCd(N)
                    worksheet.Cell($"N{startRow}").Value = container.FinalDestinationCd;
                    // GrossWeight(O)
                    worksheet.Cell($"O{startRow}").Value = container.GrossWeight;
                    // ReeferTemp(O)
                    worksheet.Cell($"R{startRow}").Value = container.ReeferTemp;
                    // Remarks(T)
                    worksheet.Cell($"T{startRow}").Value = container.Remarks;

                    for (int j = 0; j < sealCount; j++)
                    {
                        // Column H - Seal
                        worksheet.Cell($"H{currentRow}").Value = (j < seals.Count) ? seals[j] : "";

                        // Apply styling
                        for (char col = 'A'; col <= 'Z'; col++)
                        {
                            var cell = worksheet.Cell($"{col}{currentRow}");
                            cell.Style.Font.FontSize = 9;
                            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        }
                        currentRow++;
                    }
                    // Imo(P)
                    if (!string.IsNullOrWhiteSpace(container.Imdg))
                        worksheet.Range($"P{startRow}:P{currentRow - 1}").Merge().Value = container.Imdg;
                    // Un(Q)
                    if (!string.IsNullOrWhiteSpace(container.Un))
                        worksheet.Range($"Q{startRow}:Q{currentRow - 1}").Merge().Value = container.Un;
                    // Od(S)
                    if (!string.IsNullOrWhiteSpace(container.Od))
                        worksheet.Range($"S{startRow}:S{currentRow - 1}").Merge().Value = container.Od;

                    // Merge A ~ E
                    worksheet.Range($"A{startRow}").Value = data.ShippingCd;
                    worksheet.Range($"B{startRow}").Value = data.BookingNo;
                    worksheet.Range($"C{startRow}").Value = data.ForwarderNm;
                    worksheet.Range($"D{startRow}").Value = data.ShipperNm;
                    worksheet.Range($"E{startRow}").Value = data.ConsigneeNm;
                }
            }

            worksheet.Range(Ms015ExcelRowColumn.BookingContainerTableStartRow, Ms015ExcelRowColumn.BondedLedgerTableStartColumn, currentRow - 1, Ms015ExcelRowColumn.BookingContainerTableEndColumn).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);
        }

        private void SetupBookingContainerWorkSheet(IXLWorksheet worksheet, List<BookingContainerReport> bookingContainerList)
        {
            // Page setup for printing
            worksheet.PageSetup.PaperSize = XLPaperSize.LedgerPaper;
            worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
            worksheet.PageSetup.FitToPages(1, bookingContainerList.Count);
            worksheet.PageSetup.AddVerticalPageBreak(Ms015ExcelRowColumn.BookingContainerTableEndColumn);
        }
    }
}
