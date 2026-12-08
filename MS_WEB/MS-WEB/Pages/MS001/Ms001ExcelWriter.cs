using ClosedXML.Excel;
using MS_WEB.Data;
using Radzen;

namespace MS_WEB.Pages.MS001
{
    public class Ms001ExcelWriter : IMs001ExcelWriter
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
        private const int PageSizeBL = 45;
        private const int PageSizeSpecialContainer = 85;
        private int FullContainerStorageHeaderRow;
        private int TableDataCurrentRow;
        #endregion

        private string VesselCd { get; set; }
        private string VesselName { get; set; }
        private string VoyageName { get; set; }
        private int TotalPages { get; set; }

        public async ValueTask<Stream> ExcelWriter(List<BLCountReport> bLCountReportList, List<BLCountReportForSpecialContainer> bLCountReportForSpecialContainerList, string vesselName, string vesselCd, string impVoyageNo)
        {
            XLWorkbook workBook = new XLWorkbook();

            await CreateExcelWrite(workBook, bLCountReportList, bLCountReportForSpecialContainerList, vesselCd, vesselName, impVoyageNo);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private async ValueTask CreateExcelWrite(XLWorkbook workBook, List<BLCountReport> bLCountReportList, List<BLCountReportForSpecialContainer> bLCountReportForSpecialContainerList, string vesselName, string vesselCd, string impVoyageNo)
        {
            TotalPages = 0;

            var totalShippingCdCount = bLCountReportList.Sum(report => report.BlCountReportForShippingCdList.Count);
            var lstBlCountReportForShippingCd = bLCountReportList
                .SelectMany(report => report.BlCountReportForShippingCdList)
                .ToList();

            var blReportCount = Convert.ToInt32(Math.Ceiling((double)totalShippingCdCount / PageSizeBL));
            TotalPages = blReportCount;

            var totalSpecialContainerCount = Convert.ToInt32(Math.Ceiling((double)bLCountReportForSpecialContainerList.Count / PageSizeSpecialContainer));
            TotalPages += totalSpecialContainerCount;

            VesselCd = vesselCd;
            VesselName = vesselName;
            VoyageName = impVoyageNo;

            // Create a new sheet for each BL report page
            for (int i = 1; i <= blReportCount; i++)
            {
                // Add a new worksheet for each page
                var blCountReport = workBook.Worksheets.Add($"陸揚サマリー_{i}");
                SetupWorksheet(blCountReport);

                var currentPageReportList = GetCurrentPageReportList(bLCountReportList, lstBlCountReportForShippingCd, i);
                int startRow = 1;
                CreateFirstPage(blCountReport, currentPageReportList, ref startRow, i);
            }

            // Create a new sheet for each special container report page
            for (int i = 1; i <= totalSpecialContainerCount; i++)
            {
                // Add a new worksheet for each special container page
                var blCountReport = workBook.Worksheets.Add($"陸揚サマリー_{i + blReportCount}");
                SetupWorksheet(blCountReport);

                var currentPageReportForSpecialContainerList = bLCountReportForSpecialContainerList
                    .OrderBy(x => x.SPL)
                    .Skip(PageSizeSpecialContainer * (i - 1))
                    .Take(PageSizeSpecialContainer)
                    .ToList();

                CreateSecondPage(blCountReport, 1, currentPageReportForSpecialContainerList, i + blReportCount);
            }
        }

        private void SetupWorksheet(IXLWorksheet worksheet)
        {
            worksheet.Column("1").Width = 3;
            worksheet.Column(Ms001ExcelRowColumn.StartColumn).Width = 10;
            worksheet.Column(Ms001ExcelRowColumn.StartShippingCdColumn).Width = 10;
            worksheet.Column(Ms001ExcelRowColumn.TableEndColumn).Width = 15;
            worksheet.Column(Ms001ExcelRowColumn.StartFreightFormCdColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Columns(Ms001ExcelRowColumn.StartFreightFormCdColumn, Ms001ExcelRowColumn.EndContainerCountColumn).Width = 5;
            worksheet.PageSetup.PaperSize = XLPaperSize.LedgerPaper;
            worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
            worksheet.PageSetup.FitToPages(1, TotalPages);
        }

        private List<BLCountReport> GetCurrentPageReportList(List<BLCountReport> bLCountReportList, List<BlCountReportForShippingCd> lstBlCountReportForShippingCd, int pageIndex)
        {
            var pageSize = PageSizeBL * (pageIndex - 1);
            var currentPageBLForShippingCd = lstBlCountReportForShippingCd.OrderBy(x => x.POL).Skip(pageSize).Take(PageSizeBL).ToList();

            var currentPageReportList = bLCountReportList
                .Where(item => currentPageBLForShippingCd.Any(partial => item.POL.Contains(partial.POL)))
                .ToList();

            var blTotalRowsCount = currentPageReportList.Sum(b => b.BlCountReportForShippingCdList.Count);
            if (blTotalRowsCount > PageSizeBL)
            {
                currentPageReportList.RemoveAt(currentPageReportList.Count - 1);
            }

            return currentPageReportList;
        }

        private void CreateFirstPage(IXLWorksheet worksheet, List<BLCountReport> bLCountReportList, ref int startRow, int currentPage)
        {
            CreateTableHeader(worksheet, startRow, currentPage);
            CreateColumnHeader(worksheet, startRow);
            CreateTableData(worksheet, bLCountReportList, startRow);

            var blTotalRowsCount = bLCountReportList.Sum(b => b.BlCountReportForShippingCdList.Count);
            startRow += 12 + (2 * blTotalRowsCount);
            worksheet.PageSetup.AddHorizontalPageBreak(startRow);
            worksheet.PageSetup.AddVerticalPageBreak(Ms001ExcelRowColumn.TableEndColumn);
        }

        private void CreateSecondPage(IXLWorksheet worksheet, int secondPageStartRow, List<BLCountReportForSpecialContainer> bLCountReportForSpecialContainerList, int currentPage)
        {
            CreateTableHeaderForSecondPage(worksheet, secondPageStartRow, currentPage);
            CreateColumnHeaderForSecondPage(worksheet, secondPageStartRow);
            CreateTableDataForSecondPage(worksheet, secondPageStartRow, bLCountReportForSpecialContainerList);

            secondPageStartRow += 10 + PageSizeSpecialContainer;
            worksheet.PageSetup.AddHorizontalPageBreak(secondPageStartRow);
            worksheet.PageSetup.AddVerticalPageBreak(Ms001ExcelRowColumn.TableEndColumn);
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
            worksheet.Cell($"B{titleRow}").Value = "陸揚サマリー";
            worksheet.Range($"B{titleRow}:AC{titleRow}").Merge().Style.Font.SetBold().Font.FontSize = 20;
            worksheet.Range($"B{titleRow}:AC{titleRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var vesselRow = startRow + 7;
            worksheet.Cell($"B{vesselRow}").Value = $"本船名 : {VesselCd} {VesselName}";
            worksheet.Range($"B{vesselRow}:H{vesselRow}").Merge().Style.Font.SetBold().Font.FontSize = 14;

            worksheet.Cell($"I{vesselRow}").Value = $"輸入ＶＯＹ : {VoyageName}";
            worksheet.Range($"I{vesselRow}:M{vesselRow}").Merge().Style.Font.SetBold().Font.FontSize = 14;

            worksheet.Range($"B{dateTimeRow}:AC{dateTimeRow}").Style.Border.BottomBorder = XLBorderStyleValues.Medium;
            worksheet.Range($"B{startRow + 3}:AC{startRow + 3}").Style.Border.TopBorder = XLBorderStyleValues.Medium;
            worksheet.Row(startRow + 2).Height = 5;
        }

        private void CreateColumnHeader(IXLWorksheet blCountReport, int startrows)
        {
            #region
            var columnHeaderStartCell = startrows + 9;
            var columnHeaderEndCell = columnHeaderStartCell + 1;

            blCountReport.Cell("B" + columnHeaderStartCell).Value = "POL";
            var polRange = blCountReport.Range("B" + columnHeaderStartCell + ":B" + columnHeaderEndCell);
            polRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            polRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            polRange.Merge().Style.Font.FontSize = 12;

            blCountReport.Cell("C" + columnHeaderStartCell).Value = "船社";
            var shippingCdRange = blCountReport.Range("C" + columnHeaderStartCell + ":C" + columnHeaderEndCell);
            shippingCdRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            shippingCdRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            shippingCdRange.Merge().Style.Font.FontSize = 12;

            blCountReport.Cell("AC" + columnHeaderStartCell).Value = "W/T";
            var wtRange = blCountReport.Range("AC" + columnHeaderStartCell + ":AC" + columnHeaderEndCell);
            wtRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            wtRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            wtRange.Merge().Style.Font.FontSize = 12;

            blCountReport.Cell("D" + columnHeaderStartCell).Value = "SPL";
            blCountReport.Cell("D" + columnHeaderStartCell).Style.Font.FontSize = 12;
            blCountReport.Cell("D" + columnHeaderStartCell).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            blCountReport.Cell("D" + columnHeaderEndCell).Value = "F/E";
            blCountReport.Cell("D" + columnHeaderEndCell).Style.Font.FontSize = 12;
            blCountReport.Cell("D" + columnHeaderEndCell).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            #endregion

            /*
             * 20 FT
             */
            #region
            blCountReport.Cell("E" + columnHeaderStartCell).Value = FT_20;
            var ft20Range = blCountReport.Range("E" + columnHeaderStartCell + ":O" + columnHeaderStartCell);
            ft20Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ft20Range.Merge().Style.Font.FontSize = 12;

            blCountReport.Cell("E" + columnHeaderEndCell).Value = FR;
            blCountReport.Cell("F" + columnHeaderEndCell).Value = GP;
            blCountReport.Cell("G" + columnHeaderEndCell).Value = HG;
            blCountReport.Cell("H" + columnHeaderEndCell).Value = OQ;
            blCountReport.Cell("I" + columnHeaderEndCell).Value = OT;
            blCountReport.Cell("J" + columnHeaderEndCell).Value = RF;
            blCountReport.Cell("K" + columnHeaderEndCell).Value = TK;
            blCountReport.Cell("L" + columnHeaderEndCell).Value = XX;
            blCountReport.Cell("M" + columnHeaderEndCell).Value = DG;
            blCountReport.Cell("N" + columnHeaderEndCell).Value = OOG;
            blCountReport.Cell("O" + columnHeaderEndCell).Value = Total;
            #endregion

            /*
             * 40 FT
             */
            #region
            blCountReport.Cell("P" + columnHeaderStartCell).Value = FT_40;
            var ft40Range = blCountReport.Range("P" + columnHeaderStartCell + ":AB" + columnHeaderStartCell);
            ft40Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ft40Range.Merge().Style.Font.FontSize = 12;

            blCountReport.Cell("P" + columnHeaderEndCell).Value = FR;
            blCountReport.Cell("Q" + columnHeaderEndCell).Value = GP;
            blCountReport.Cell("R" + columnHeaderEndCell).Value = HC;
            blCountReport.Cell("S" + columnHeaderEndCell).Value = HG;
            blCountReport.Cell("T" + columnHeaderEndCell).Value = OQ;
            blCountReport.Cell("U" + columnHeaderEndCell).Value = OT;
            blCountReport.Cell("V" + columnHeaderEndCell).Value = RF;
            blCountReport.Cell("W" + columnHeaderEndCell).Value = RQ;
            blCountReport.Cell("X" + columnHeaderEndCell).Value = TK;
            blCountReport.Cell("Y" + columnHeaderEndCell).Value = XX;
            blCountReport.Cell("Z" + columnHeaderEndCell).Value = DG;
            blCountReport.Cell("AA" + columnHeaderEndCell).Value = OOG;
            blCountReport.Cell("AB" + columnHeaderEndCell).Value = Total;
            #endregion

            blCountReport.Range("E" + columnHeaderEndCell + ":AB" + columnHeaderEndCell).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            blCountReport.Range("E" + columnHeaderEndCell + ":AB" + columnHeaderEndCell).Style.Font.FontSize = 12;
        }

        private void CreateTableData(IXLWorksheet worksheet, List<BLCountReport> bLCountReportList, int startRow)
        {
            int shippingLineIndex = 0;
            int row = startRow + Ms001ExcelRowColumn.StartRow;
            int polStartRow = startRow + Ms001ExcelRowColumn.StartRow;

            foreach (var insertData in bLCountReportList)
            {
                worksheet.Cell(polStartRow, Ms001ExcelRowColumn.StartColumn).Value = insertData.POL;

                foreach (var shippingLine in insertData.BlCountReportForShippingCdList)
                {
                    int shippingLineStartRow = startRow + Ms001ExcelRowColumn.StartRow + shippingLineIndex;
                    int fullContainerStartRow = shippingLineStartRow;
                    int emptyContainerStartRow = shippingLineStartRow + 1;

                    worksheet.Cell(row, 3).Value = shippingLine.ShippingCd;

                    int row1 = fullContainerStartRow + shippingLineIndex;
                    int row2 = emptyContainerStartRow + shippingLineIndex;
                    var shippingCdRange = worksheet.Range($"C{row1}:C{row2}");
                    shippingCdRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    shippingCdRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    shippingCdRange.Merge();

                    worksheet.Cell(row1, 4).InsertData(shippingLine.BlCountReportForFullList);
                    worksheet.Cell(row2, 4).InsertData(shippingLine.BlCountReportForEmptyList);

                    shippingLineIndex++;
                    row += 2;
                }

                int polRowsCount = row - 1;
                var polRange = worksheet.Range($"B{polStartRow}:B{polRowsCount}");
                polRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                polRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                polRange.Merge();

                worksheet.Range($"AC{polStartRow}:AC{polRowsCount}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                polStartRow = row;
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

            worksheet.Range(startRow + Ms001ExcelRowColumn.TableStartRow, Ms001ExcelRowColumn.StartColumn, row - 1, Ms001ExcelRowColumn.TableEndColumn).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);
        }

        private void CreateTableHeaderForSecondPage(IXLWorksheet blCountReport, int secondPage, int currentPage)
        {
            secondPage = secondPage + 1;
            blCountReport.Cell("B" + secondPage).Value = "印刷日 : " + DateTime.Now.ToString("yyyy/MM/dd HH:mm");
            var printDateRange = blCountReport.Range("B" + secondPage + ":E" + secondPage);
            printDateRange.Merge().Style.Font.SetBold().Font.FontSize = 12;

            blCountReport.Cell("AB" + secondPage).Value = "ページ : " + currentPage + "/ " + TotalPages;
            var pageRange = blCountReport.Range("AB" + secondPage + ":AC" + secondPage);
            pageRange.Merge().Style.Font.SetBold().Font.FontSize = 12;
            pageRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

            var titleRange = secondPage + 4;
            blCountReport.Cell("B" + titleRange).Value = "陸揚サマリー";
            var titleFormatRange = blCountReport.Range("B" + titleRange + ":AC" + titleRange);
            titleFormatRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            titleFormatRange.Merge().Style.Font.SetBold().Font.FontSize = 20;

            var vesselRange = titleRange + 2;
            blCountReport.Cell("B" + vesselRange).Value = $"本船名 : {VesselCd} {VesselName}";
            var vesselNameRange = blCountReport.Range("B" + vesselRange + ":H" + vesselRange);
            vesselNameRange.Merge().Style.Font.SetBold().Font.FontSize = 14;

            blCountReport.Cell("I" + vesselRange).Value = "輸入ＶＯＹ : " + VoyageName;
            var voyNameRange = blCountReport.Range("I" + vesselRange + ":M" + vesselRange);
            voyNameRange.Merge().Style.Font.SetBold().Font.FontSize = 14;

            var containerRange = vesselRange + 1;
            blCountReport.Cell("B" + containerRange).Value = "★ SPECIAL CONTAINERS ( DG / REF / OOG / OD / UD )";
            var specialContainerRange = blCountReport.Range("B" + containerRange + ":M" + containerRange);
            specialContainerRange.Merge().Style.Font.SetBold().Font.FontSize = 14;

            var borderRange1 = blCountReport.Range("B" + secondPage + ":AC" + secondPage);
            borderRange1.Style.Border.BottomBorder = XLBorderStyleValues.Medium;

            var bolderRange = secondPage + 1;
            var borderRange2 = blCountReport.Range("B" + bolderRange + ":AC" + bolderRange);
            borderRange2.Style.Border.BottomBorder = XLBorderStyleValues.Medium;
            blCountReport.Row(bolderRange).Height = 5;
        }

        private void CreateColumnHeaderForSecondPage(IXLWorksheet blCountReport, int secondPage)
        {
            #region
            var columnHeaderRange = secondPage + 10;
            blCountReport.Cell("C" + columnHeaderRange).Value = "SPL";
            blCountReport.Cell("C" + columnHeaderRange).Style.Font.SetBold().Font.FontSize = 12;
            blCountReport.Cell("C" + columnHeaderRange).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

            blCountReport.Cell("D" + columnHeaderRange).Value = "コンテナ番号";
            var containerNoRange = blCountReport.Range("D" + columnHeaderRange + ":F" + columnHeaderRange);
            containerNoRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            containerNoRange.Merge().Style.Font.SetBold().Font.FontSize = 12;

            blCountReport.Cell("G" + columnHeaderRange).Value = "REMARKS";
            var remarkRange = blCountReport.Range("G" + columnHeaderRange + ":I" + columnHeaderRange);
            remarkRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            remarkRange.Merge().Style.Font.SetBold().Font.FontSize = 12;

            var borderRange1 = blCountReport.Range("C" + columnHeaderRange + ":J" + columnHeaderRange);
            borderRange1.Style.Border.BottomBorder = XLBorderStyleValues.Medium;
            #endregion
        }

        private void CreateTableDataForSecondPage(IXLWorksheet blCountReport, int secondPage, List<BLCountReportForSpecialContainer> bLCountReportForSpecialContainerList)
        {
            var startRow = secondPage + 11;

            foreach (var container in bLCountReportForSpecialContainerList)
            {
                #region // SPL
                blCountReport.Cell("C" + startRow).Value = container.SPL;
                var splRange = blCountReport.Range("C" + startRow);
                splRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                #endregion

                #region // Container No
                blCountReport.Cell("D" + startRow).Value = container.ContainerNo;
                var containerRange = blCountReport.Range("D" + startRow + ":F" + startRow + "");
                containerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                containerRange.Merge();
                #endregion

                #region // DangerImdg1
                blCountReport.Cell("G" + startRow).Value = container.DangerImdg1;
                var dangerImdg1Range = blCountReport.Range("G" + startRow + ":H" + startRow + "");
                dangerImdg1Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerImdg1Range.Merge();

                blCountReport.Cell("I" + startRow).Value = container.DangerUn1;
                var dangerUn1Range = blCountReport.Range("I" + startRow + ":J" + startRow + "");
                dangerUn1Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerUn1Range.Merge();
                #endregion

                #region // DangerImdg2
                blCountReport.Cell("K" + startRow).Value = container.DangerImdg2;
                var dangerImdg2Range = blCountReport.Range("K" + startRow + ":L" + startRow + "");
                dangerImdg2Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerImdg2Range.Merge();

                blCountReport.Cell("M" + startRow).Value = container.DangerUn2;
                var dangerUn2Range = blCountReport.Range("M" + startRow + ":N" + startRow + "");
                dangerUn2Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerUn2Range.Merge();
                #endregion

                #region // DangerImdg3
                blCountReport.Cell("O" + startRow).Value = container.DangerImdg3;
                var dangerImdg3Range = blCountReport.Range("O" + startRow + ":P" + startRow + "");
                dangerImdg3Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerImdg3Range.Merge();

                blCountReport.Cell("Q" + startRow).Value = container.DangerUn3;
                var dangerUn3Range = blCountReport.Range("Q" + startRow + ":R" + startRow + "");
                dangerUn3Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerUn3Range.Merge();
                #endregion

                #region // DangerImdg4
                blCountReport.Cell("S" + startRow).Value = container.DangerImdg4;
                var dangerImdg4Range = blCountReport.Range("S" + startRow + ":T" + startRow + "");
                dangerImdg4Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerImdg4Range.Merge();

                blCountReport.Cell("U" + startRow).Value = container.DangerUn4;
                var dangerUn4Range = blCountReport.Range("U" + startRow + ":V" + startRow + "");
                dangerUn4Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerUn4Range.Merge();
                #endregion

                #region // DangerImdg5
                blCountReport.Cell("W" + startRow).Value = container.DangerImdg5;
                var dangerImdg5Range = blCountReport.Range("W" + startRow + ":X" + startRow + "");
                dangerImdg5Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerImdg5Range.Merge();

                blCountReport.Cell("Y" + startRow).Value = container.DangerUn5;
                var dangerUn5Range = blCountReport.Range("Y" + startRow + ":Z" + startRow + "");
                dangerUn5Range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                dangerUn5Range.Merge();
                #endregion

                startRow++;
            }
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

        private void SetupBondedLedgerWorkSheet(IXLWorksheet worksheet, List<BondedLedgerReport> bondedLedgerReportList)
        {
            // Page setup for printing
            worksheet.PageSetup.PaperSize = XLPaperSize.LedgerPaper;
            worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
            worksheet.PageSetup.FitToPages(1, bondedLedgerReportList.Count);
            worksheet.PageSetup.AddVerticalPageBreak(Ms001ExcelRowColumn.BondedLedgerTableEndColumn);
        }

        private void CreateBondedLedgerTableData(IXLWorksheet worksheet, List<BondedLedgerReport> bondedLedgerReportList)
        {
            int currentRow = 4;
            int rowNo = 1;

            foreach (var data in bondedLedgerReportList)
            {
                int startBlRow = currentRow; // For BL No & Row No merge

                foreach (var container in data.ContainerInfoList)
                {
                    var seals = container.Seal ?? new List<string>();
                    int sealCount = Math.Max(seals.Count, 1);
                    int startContainerRow = currentRow;

                    // Container No (C)
                    worksheet.Cell($"C{startContainerRow}").Value = container.ContainerNo;
                    // Size Type (D)
                    worksheet.Cell($"D{startContainerRow}").Value = container.SizeType;
                    // InspectionNm (F)
                    worksheet.Cell($"F{startContainerRow}").Value = container.InspectionNm;
                    // InspectionDate (G)
                    worksheet.Cell($"G{startContainerRow}").Value = container.InspectionDate;
                    // Pol (H)
                    worksheet.Cell($"H{startContainerRow}").Value = container.Pol;
                    // IcoltDiv (U)
                    worksheet.Cell($"U{startContainerRow}").Value = container.IcoltDiv;
                    // DeliveryDate (Q)
                    worksheet.Cell($"Q{startContainerRow}").Value = container.DeliveryDate;
                    // DSListNo (R)
                    worksheet.Cell($"R{startContainerRow}").Value = container.DSListNo;
                    // DSListDate (S)
                    worksheet.Cell($"S{startContainerRow}").Value = container.DSListDate;
                    // IcoltPermissionNo (V)
                    worksheet.Cell($"V{startContainerRow}").Value = container.IcoltPermissionNo;
                    // IcoltPermissionDate (W)
                    worksheet.Cell($"W{startContainerRow}").Value = container.IcoltPermissionDate;
                    // GateOutReceptDate (X)
                    worksheet.Cell($"X{startContainerRow}").Value = container.GateOutReceptDate;
                    // PlaceOfArrivalNm (Y)
                    worksheet.Cell($"Y{startContainerRow}").Value = container.PlaceOfArrivalNm;


                    for (int j = 0; j < sealCount; j++)
                    {
                        // Column A - Row No
                        worksheet.Cell($"A{currentRow}").Value = rowNo;

                        // Column E - Seal
                        worksheet.Cell($"E{currentRow}").Value = (j < seals.Count) ? seals[j] : "";

                        // Prepare the list of target columns you want to handle specially
                        var targetColumns = new HashSet<string> { "I", "J", "K", "L", "M", "Y", "Z" };

                        // Build the target addresses once
                        var targetAddresses = targetColumns.Select(col => $"{col}{currentRow}").ToHashSet();

                        // Apply styling
                        for (char col = 'A'; col <= 'Z'; col++)
                        {
                            var cellAddress = $"{col}{currentRow}";
                            var cell = worksheet.Cell(cellAddress);

                            // Common styles
                            cell.Style.Font.FontSize = 9;
                            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            // Conditional styles
                            if (targetAddresses.Contains(cellAddress))
                                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            else
                                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        }
                        currentRow++;
                    }
                }

                // Merge BL No (B) and Row No (A)
                worksheet.Range($"A{startBlRow}:A{currentRow - 1}").Merge().Value = rowNo;
                worksheet.Range($"B{startBlRow}:B{currentRow - 1}").Merge().Value = data.BlNo;
                worksheet.Range($"I{startBlRow}:I{currentRow - 1}").Merge().Value = data.ShippingNmJpn;
                worksheet.Range($"J{startBlRow}:J{currentRow - 1}").Merge().Value = data.Consignee;
                worksheet.Range($"K{startBlRow}:K{currentRow - 1}").Merge().Value = data.NotifyPartyNm;
                worksheet.Range($"L{startBlRow}:L{currentRow - 1}").Merge().Value = data.Marks;
                worksheet.Range($"M{startBlRow}:M{currentRow - 1}").Merge().Value = data.CommdityNmJPN;
                worksheet.Range($"N{startBlRow}:N{currentRow - 1}").Merge().Value = data.Quantity;
                worksheet.Range($"O{startBlRow}:O{currentRow - 1}").Merge().Value = data.GrossWeight;
                worksheet.Range($"P{startBlRow}:P{currentRow - 1}").Merge().Value = data.Measurement;
                worksheet.Range($"T{startBlRow}:T{currentRow - 1}").Merge().Value = data.OperatorNmJpn;
                worksheet.Range($"Z{startBlRow}:Z{currentRow - 1}").Merge().Value = data.Remarks;

                rowNo++;
            }

            worksheet.Range(Ms001ExcelRowColumn.BondedLedgerTableStartRow, Ms001ExcelRowColumn.BondedLedgerTableStartColumn, currentRow - 1, Ms001ExcelRowColumn.BondedLedgerTableEndColumn).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);
        }

        private void CreateBondedLedgerColumnHeader(IXLWorksheet worksheet)
        {
            int headerRow = 3;
            worksheet.Row(headerRow).Height = 33;

            var columns = new[]
            {
                new { Column = "A", Header = "No.", Width = 4.71 },
                new { Column = "B", Header = "B/L No.", Width = 16.86 },
                new { Column = "C", Header = "コンテナNo.", Width = 10.86 },
                new { Column = "D", Header = "SZ/TP", Width = 5.29 },
                new { Column = "E", Header = "Seal", Width = 8.14 },
                new { Column = "F", Header = "検査", Width = 7.71 },
                new { Column = "G", Header = "検査日", Width = 5.43 },
                new { Column = "H", Header = "POL", Width = 5.0 },
                new { Column = "I", Header = "Shipper", Width = 8.86 },
                new { Column = "J", Header = "Consignee", Width = 8.29 },
                new { Column = "K", Header = "Notify", Width = 8.43 },
                new { Column = "L", Header = "Mark & No.", Width = 10.72 },
                new { Column = "M", Header = "品名", Width = 8.14 },
                new { Column = "N", Header = "個数", Width = 8.86 },
                new { Column = "O", Header = "Weight", Width = 6.43 },
                new { Column = "P", Header = "Measure", Width = 7.0 },
                new { Column = "Q", Header = "搬入\r\n年月日", Width = 8.86 },
                new { Column = "R", Header = "卸リスト番号", Width = 9.71 },
                new { Column = "S", Header = "卸リスト\r\n許可日", Width = 8.86 },
                new { Column = "T", Header = "通関業者", Width = 8.0 },
                new { Column = "U", Header = "IC/\r\nOLT", Width = 3.71 },
                new { Column = "V", Header = "IC/OLT番号", Width = 10.71 },
                new { Column = "W", Header = "IC/OLT\r\n許可・\r\n承認日", Width = 7.0 },
                new { Column = "X", Header = "搬出日", Width = 7.0 },
                new { Column = "Y", Header = "搬出先", Width = 7.43 },
                new { Column = "Z", Header = "リマーク", Width = 7.86 }
            };

            foreach (var col in columns)
            {
                var cell = worksheet.Cell($"{col.Column}{headerRow}");
                var column = worksheet.Column(col.Column);

                cell.Value = col.Header;
                cell.Style.Font.FontSize = 9;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                column.Width = col.Width;
            }

            // Optional: Add borders to header row
            worksheet.Range($"A{headerRow}:Z{headerRow}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            worksheet.Range($"A{headerRow}:Z{headerRow}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        }

        private void CreateBondedLedgerTableHeader(IXLWorksheet worksheet, BondedLedgerReportHeader bondedLedgerReportHeader)
        {
            int firstRow = 1, secondRow = 2;

            // Set row heights
            worksheet.Row(firstRow).Height = 33;
            worksheet.Row(secondRow).Height = 33;

            // Set default font
            worksheet.Style.Font.FontName = "ＭＳ ゴシック";

            // --- First Row Headers ---
            worksheet.Cell($"L{firstRow}").Value = "輸入保税台帳";
            worksheet.Range($"L{firstRow}:M{firstRow}").Style
                .Font.SetBold().Font.SetFontSize(14)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

            worksheet.Cell($"S{firstRow}").Value = "保税名称";
            worksheet.Range($"S{firstRow}").Style
                .Font.SetFontSize(9)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

            worksheet.Cell($"T{firstRow}").Value = bondedLedgerReportHeader.OperatorName;
            worksheet.Range($"T{firstRow}:V{firstRow}").Style
                .Font.SetFontSize(9)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

            // --- Second Row Header/Values ---
            var cells = new (string CellRef, string Value)[]
            {
                ($"A{secondRow}", "本船名"),
                ($"B{secondRow}", bondedLedgerReportHeader.ShippingName),
                ($"E{secondRow}", "Voy No."),
                ($"F{secondRow}", bondedLedgerReportHeader.VoyageNo),
                ($"K{secondRow}", "入港年月日"),
                ($"L{secondRow}", bondedLedgerReportHeader.Eta),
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
        }

        public async ValueTask<Stream> InspectionPlanListExcelWriter(List<InspectionPlan> planInspectionList, InspectionPlanHeader inspectionPlanHeader)
        {
            XLWorkbook workBook = new XLWorkbook();

            await CreateInspectionPlanListExcelWrite(planInspectionList, workBook, inspectionPlanHeader);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private async ValueTask CreateInspectionPlanListExcelWrite(List<InspectionPlan> planInspectionList, XLWorkbook workBook, InspectionPlanHeader inspectionPlanHeader)
        {
            var worksheet = workBook.Worksheets.Add($"植物検査品一覧表");
            SetupInspectionPlanListWorksheet(planInspectionList, worksheet);
            CreateTableHeader(worksheet, inspectionPlanHeader);
            CreateColumnHeader(worksheet);
            CreateTableData(worksheet, planInspectionList);
        }

        private void CreateTableData(IXLWorksheet worksheet, List<InspectionPlan> planInspectionList)
        {
            int currentRow = 5;

            foreach (var data in planInspectionList)
            {
                int startBlRow = currentRow;

                foreach (var container in data.ContainerInfoList)
                {
                    int startContainerRow = currentRow;

                    // Container No (H)
                    worksheet.Cell($"H{startContainerRow}").Value = container.ContainerNo;
                    // Size Type (I)
                    worksheet.Cell($"I{startContainerRow}").Value = container.SizeType;
                    // Location (J)
                    worksheet.Cell($"J{startContainerRow}").Value = container.Location;
                    // Reseal (K)
                    worksheet.Cell($"K{startContainerRow}").Value = container.Reseal;

                    // Apply styling
                    for (char col = 'A'; col <= 'K'; col++)
                    {
                        var cell = worksheet.Cell($"{col}{currentRow}");
                        cell.Style.Font.FontSize = 9;
                        cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    }

                    currentRow++;
                }

                // Column A ~ G
                worksheet.Cell($"A{startBlRow}").Value = data.BlNo;
                worksheet.Cell($"B{startBlRow}").Value = data.CommodityNmJpn;
                worksheet.Cell($"C{startBlRow}").Value = data.ConsigneeNm;
                worksheet.Cell($"D{startBlRow}").Value = data.ForwarderNM;
                worksheet.Cell($"E{startBlRow}").Value = data.Pod;
                worksheet.Cell($"F{startBlRow}").Value = data.Quantity;
                worksheet.Cell($"G{startBlRow}").Value = data.CargoWeight;
            }

            worksheet.Range(Ms001ExcelRowColumn.InspectionPlanStartRow, Ms001ExcelRowColumn.InspectionPlanStartColumn, currentRow - 1, Ms001ExcelRowColumn.InspectionPlanEndColumn).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);
        }

        private void SetupInspectionPlanListWorksheet(List<InspectionPlan> planInspectionList, IXLWorksheet worksheet)
        {
            // Page setup for printing
            worksheet.PageSetup.PaperSize = XLPaperSize.LedgerPaper;
            worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
            worksheet.PageSetup.FitToPages(1, planInspectionList.Count());
            worksheet.PageSetup.AddVerticalPageBreak(Ms001ExcelRowColumn.InspectionPlanEndColumn);
        }

        private void CreateTableHeader(IXLWorksheet worksheet, InspectionPlanHeader inspectionPlanHeader)
        {
            const int firstRow = 1, secondRow = 2, thirdRow = 3;

            // Set default font for the sheet
            worksheet.Style.Font.FontName = "ＭＳ ゴシック";

            // --- Title Row ---
            worksheet.Row(firstRow).Height = 24;
            var titleRange = worksheet.Range($"A{firstRow}:K{firstRow}");
            titleRange.Merge();
            titleRange.Value = "輸入植物検査品一覧表";
            SetStyle(titleRange, bold: true, fontSize: 14, hAlign: XLAlignmentHorizontalValues.Center, vAlign: XLAlignmentVerticalValues.Center);

            // --- Vessel Info Row ---
            worksheet.Row(secondRow).Height = 24;
            SetCell(worksheet.Cell($"A{secondRow}"), "船舶の名称", 9, XLAlignmentHorizontalValues.Center);
            SetCell(worksheet.Cell($"B{secondRow}"), $"{inspectionPlanHeader.VesselNmJpn} {inspectionPlanHeader.VoyageNo}", 9, XLAlignmentHorizontalValues.Left);

            // --- ETA & Inspection Date Row ---
            worksheet.Row(thirdRow).Height = 24;
            SetCell(worksheet.Cell($"A{thirdRow}"), "入港年月日", 9, XLAlignmentHorizontalValues.Center);
            SetCell(worksheet.Cell($"B{thirdRow}"), inspectionPlanHeader.Eta, 9, XLAlignmentHorizontalValues.Left);

            worksheet.Column("D").Width = 20.86;
            SetCell(worksheet.Cell($"D{thirdRow}"), $"検査予定日 {inspectionPlanHeader.InspectionDate}", 9, XLAlignmentHorizontalValues.Left);

            SetCell(worksheet.Cell($"H{thirdRow}"), inspectionPlanHeader.OperatorNmJpn, 9, XLAlignmentHorizontalValues.Left);
        }

        private void SetCell(IXLCell cell, string? value, double fontSize, XLAlignmentHorizontalValues hAlign, XLAlignmentVerticalValues vAlign = XLAlignmentVerticalValues.Center)
        {
            cell.Value = value ?? string.Empty;
            cell.Style.Font.FontSize = fontSize;
            cell.Style.Alignment.Horizontal = hAlign;
            cell.Style.Alignment.Vertical = vAlign;
        }

        private void SetStyle(IXLRange range, bool bold, double fontSize, XLAlignmentHorizontalValues hAlign, XLAlignmentVerticalValues vAlign)
        {
            range.Style.Font.SetBold(bold);
            range.Style.Font.FontSize = fontSize;
            range.Style.Alignment.Horizontal = hAlign;
            range.Style.Alignment.Vertical = vAlign;
        }

        private void CreateColumnHeader(IXLWorksheet worksheet)
        {
            int headerRow = 4;
            worksheet.Row(headerRow).Height = 22.50;

            var columns = new[]
            {
                new { Column = "A", Header = "船荷証券番号", Width = 24.43 },
                new { Column = "B", Header = "品名", Width = 24.43 },
                new { Column = "C", Header = "荷受人", Width =22.86 },
                new { Column = "D", Header = "代理店\r\n（乙仲）", Width = 20.86 },
                new { Column = "E", Header = "仕出港", Width = 9.43 },
                new { Column = "F", Header = "包装の数", Width = 15.43 },
                new { Column = "G", Header = "重量\r\n（KGS）", Width = 10.71 },
                new { Column = "H", Header = "コンテナ番号", Width = 13.0 },
                new { Column = "I", Header = "SIZE\r\nTYPE", Width = 7.86},
                new { Column = "J", Header = "ロケーション", Width = 12.71 },
                new { Column = "K", Header = "RESEAL NO", Width = 12.71 },
            };

            foreach (var col in columns)
            {
                var cell = worksheet.Cell($"{col.Column}{headerRow}");
                var column = worksheet.Column(col.Column);

                cell.Value = col.Header;
                cell.Style.Font.FontSize = 9;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                column.Width = col.Width;
            }

            // Optional: Add borders to header row
            worksheet.Range($"A{headerRow}:K{headerRow}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            worksheet.Range($"A{headerRow}:K{headerRow}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        }

        public async ValueTask<Stream> FullContainerStorageExcelWriter(List<FullContainerStorage> fullContainerStorageList, FullContainerStorageReportHeader fullContainerHeader)
        {
            XLWorkbook workBook = new XLWorkbook();

            await CreateFullContainerStorageExcelWrite(workBook, fullContainerStorageList, fullContainerHeader);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private async ValueTask CreateFullContainerStorageExcelWrite(XLWorkbook workBook, List<FullContainerStorage> fullContainerStorageList, FullContainerStorageReportHeader fullContainerHeader)
        {
            FullContainerStorageHeaderRow = 6;
            TableDataCurrentRow = 8;
            int total20 = 0;
            int total40 = 0;
            var worksheet = workBook.Worksheets.Add("定型");

            await CreateFullContainerStorageTableHeader(worksheet, fullContainerHeader);

            foreach (var item in fullContainerStorageList)
            {
                CreateFullContainerStorageColumnHeader(worksheet, item);
                CreateFullContainerStorageTableData(worksheet, item);
                total20 += item.TotalOverDaysOf20Ft;
                total40 += item.TotalOverDaysOf40Ft;
                SetupFullContainerStorageWorkSheet(worksheet, item.FullContainerInfoList);

                FullContainerStorageHeaderRow += item.FullContainerInfoList.Count + 3;
                TableDataCurrentRow += 4;
            }

            WriteGrandTotalOverDays(worksheet, FullContainerStorageHeaderRow - 1, total20, total40);
        }

        private void SetupFullContainerStorageWorkSheet(IXLWorksheet worksheet, List<FullContainerInfo> fullContainerInfoList)
        {
            // Page setup for printing
            worksheet.PageSetup.PaperSize = XLPaperSize.LedgerPaper;
            worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
            worksheet.PageSetup.FitToPages(1, fullContainerInfoList.Count);
            worksheet.PageSetup.AddVerticalPageBreak(Ms001ExcelRowColumn.FullContainerStorageEndColumn);
        }

        private void WriteGrandTotalOverDays(IXLWorksheet worksheet, int row, int total20, int total40)
        {
            string label = $"合計:    20FT:    {total20}        40FT:    {total40}";

            var vesselCellRange = worksheet.Range($"A{row}:F{row}");
            vesselCellRange.Merge();
            vesselCellRange.Value = label;
            vesselCellRange.Style
                .Font.SetFontSize(10)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
        }

        private void CreateFullContainerStorageTableData(IXLWorksheet worksheet, FullContainerStorage fullContainerStorage)
        {
            int startRow = TableDataCurrentRow;
            int startColumn = 1;

            foreach (var data in fullContainerStorage.FullContainerInfoList)
            {
                int col = startColumn;

                worksheet.Cell(TableDataCurrentRow, col++).Value = data.ContainerNo;
                worksheet.Cell(TableDataCurrentRow, col++).Value = data.SizeTypeHeight;
                worksheet.Cell(TableDataCurrentRow, col++).Value = data.TerminalEntryDate;
                worksheet.Cell(TableDataCurrentRow, col++).Value = data.FreeTime;
                worksheet.Cell(TableDataCurrentRow, col++).Value = data.OutDate;
                worksheet.Cell(TableDataCurrentRow, col++).Value = data.OverDays;
                if (!data.IsDirectedFreeTime())
                {
                    worksheet.Cell(TableDataCurrentRow, col++).Value = "STORAGE設定がありません";
                }

                TableDataCurrentRow++;
            }

            var vesselCellRange = worksheet.Range($"A{TableDataCurrentRow}:F{TableDataCurrentRow}");
            vesselCellRange.Merge();
            vesselCellRange.Value = fullContainerStorage.TotalOverDays;
            vesselCellRange.Style
                .Font.SetFontSize(10)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            vesselCellRange.Style.Border
                .SetOutsideBorder(XLBorderStyleValues.Thin);

            if (TableDataCurrentRow > startRow) // only apply style if there was data
            {
                var dataRange = worksheet.Range(startRow, startColumn, TableDataCurrentRow - 1, Ms001ExcelRowColumn.FullContainerStorageEndColumn);
                dataRange.Style
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                    .Border.SetInsideBorder(XLBorderStyleValues.Thin);
            }
        }

        private void CreateFullContainerStorageColumnHeader(IXLWorksheet worksheet, FullContainerStorage fullContainerStorage)
        {
            // Set vessel name and merge cells
            var vesselCellRange = worksheet.Range($"A{FullContainerStorageHeaderRow}:F{FullContainerStorageHeaderRow}");
            vesselCellRange.Merge();
            vesselCellRange.Value = fullContainerStorage.VesselName;
            vesselCellRange.Style
                .Font.SetFontSize(10)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
            vesselCellRange.Style.Border
                .SetOutsideBorder(XLBorderStyleValues.Thin);

            FullContainerStorageHeaderRow++;

            var columns = new[]
            {
                ("A", "コンテナ番号", 18.00),
                ("B", "Sz/Tp/Ht",    11.88),
                ("C", "搬入日",      11.88),
                ("D", "Free_Time",   11.88),
                ("E", "Out Date",    11.88),
                ("F", "Over Days",   11.88)
            };

            foreach (var (colLetter, header, width) in columns)
            {
                var cell = worksheet.Cell($"{colLetter}{FullContainerStorageHeaderRow}");
                cell.Value = header;
                cell.Style
                    .Font.SetFontSize(10)
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                worksheet.Column(colLetter).Width = width;
            }

            // Apply borders to the header row
            var headerRange = worksheet.Range($"A{FullContainerStorageHeaderRow}:F{FullContainerStorageHeaderRow}");
            headerRange.Style
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
        }

        private async ValueTask CreateFullContainerStorageTableHeader(IXLWorksheet worksheet, FullContainerStorageReportHeader fullContainerHeader)
        {
            int firstRow = 1, secondRow = 2, thirdRow = 3, fourthRow = 4;

            // Set row heights
            worksheet.Row(firstRow).Height = 27;

            // Set default font
            worksheet.Style.Font.FontName = "ＭＳ ゴシック";

            // --- First Row Headers ---
            worksheet.Cell($"A{firstRow}").Value = fullContainerHeader.HeaderName;
            worksheet.Range($"A{firstRow}:F{firstRow}").Merge().Style
                .Font.SetBold().Font.SetFontSize(20)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            // --- Second Row Header/Values ---
            var cells = new (string CellRef, string Value)[]
            {
                ($"A{secondRow}", fullContainerHeader.ShippingName),
                ($"A{thirdRow}", fullContainerHeader.Type),
                ($"A{fourthRow}", fullContainerHeader.OutputDate),
            };

            foreach (var (cellRef, value) in cells)
            {
                var cell = worksheet.Cell(cellRef);
                cell.Value = value;
                cell.Style.Font.FontSize = 10;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }
        }
    }

    public class Ms001ExcelRowColumn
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
        public static readonly int BondedLedgerTableEndColumn = 26;
        public static readonly int InspectionPlanStartRow = 4;
        public static readonly int InspectionPlanStartColumn = 1;
        public static readonly int InspectionPlanEndColumn = 11;
        public static readonly int FullContainerStorageEndColumn = 6;
    }
}
