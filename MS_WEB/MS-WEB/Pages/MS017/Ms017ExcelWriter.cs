using ClosedXML.Excel;
using MS_WEB.Shared.Extensions;
using static MS_WEB.Pages.MS015.Ms015ExcelWriter;

namespace MS_WEB.Pages.MS017
{
    public class Ms017ExcelWriter : IMs017ExcelWriter
    {
        public async ValueTask<Stream> ExcelWriter(List<ContainerDetail> containerDetailsList)
        {
            XLWorkbook workBook = new XLWorkbook();

            await CreateExcelWrite(workBook, containerDetailsList);

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private async ValueTask CreateExcelWrite(XLWorkbook workBook, List<ContainerDetail> containerDetailsList)
        {
            var worksheet = workBook.Worksheets.Add("Container Detail List");
            var startRow = 1;

            CreateTableHeader(worksheet, startRow);
            CreateColumnHeader(worksheet, startRow);
            CreateTableData(worksheet, containerDetailsList, startRow);
            SetupWorkSheet(worksheet, containerDetailsList);
        }

        private void CreateTableData(IXLWorksheet worksheet, List<ContainerDetail> containerDetailsList, int startRow)
        {
            var currentRow = startRow + 2;
            foreach (var item in containerDetailsList)
            {
                worksheet.Cell($"A{currentRow}").Value = item.VanInSeq;
                worksheet.Cell($"B{currentRow}").Value = item.ContainerNo;
                worksheet.Cell($"C{currentRow}").Value = item.ContainerSize;
                worksheet.Cell($"D{currentRow}").Value = item.ContainerType;
                worksheet.Cell($"E{currentRow}").Value = item.FreightformCd;
                worksheet.Cell($"F{currentRow}").Value = item.YardLocation;
                worksheet.Cell($"G{currentRow}").Value = BoolToString(item.IsVan);
                worksheet.Cell($"H{currentRow}").Value = item.RankCd;
                worksheet.Cell($"I{currentRow}").Value = item.SpecialRemarksCd;
                worksheet.Cell($"J{currentRow}").Value = BoolToString(item.IsDanger);
                worksheet.Cell($"K{currentRow}").Value = BoolToString(item.IsReffer);
                worksheet.Cell($"L{currentRow}").Value = BoolToString(item.IsPreCool);
                worksheet.Cell($"M{currentRow}").Value = BoolToString(item.IsDry);
                worksheet.Cell($"N{currentRow}").Value = BoolToString(item.IsOverSize);
                worksheet.Cell($"O{currentRow}").Value = item.PickDt.ToDateString();
                worksheet.Cell($"P{currentRow}").Value = item.PickupPlaceNm;
                worksheet.Cell($"Q{currentRow}").Value = item.CarrierJp;
                worksheet.Cell($"R{currentRow}").Value = item.Movement;
                worksheet.Cell($"S{currentRow}").Value = item.ReturnPlaceNm;
                worksheet.Cell($"T{currentRow}").Value = item.PreEmplacementDate.ToDateString();
                worksheet.Cell($"U{currentRow}").Value = item.StowReqName;

                currentRow++;
            }
        }

        private string BoolToString(bool? value)
        {
            return value.HasValue ? (value.Value ? "true" : "false") : "false";
        }

        private void SetupWorkSheet(IXLWorksheet worksheet, List<ContainerDetail> containerDetailsList)
        {
            const int endCol = 21;

            // Page setup for printing
            worksheet.PageSetup.PaperSize = XLPaperSize.LedgerPaper;
            worksheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
            worksheet.PageSetup.FitToPages(1, containerDetailsList.Count());
            worksheet.PageSetup.AddVerticalPageBreak(endCol);
        }

        private void CreateTableHeader(IXLWorksheet? worksheet, int startRow)
        {
            worksheet.Row(startRow).Height = 24;
            worksheet.Cell($"A{startRow}").Value = $"Container Detail List";
            worksheet.Range($"A{startRow}:U{startRow}").Merge().Style.Font.SetBold().Font.FontSize = 14;
            worksheet.Range($"A{startRow}:U{startRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Range($"A{startRow}:U{startRow}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }

        private void CreateColumnHeader(IXLWorksheet worksheet, int startRow)
        {
            var headerRow = startRow + 1;
            const string fontName = "ＭＳ ゴシック";
            const int fontSize = 9;

            var columns = new (string Column, double Width, string Header)[]
            {
                ("A", 4.14, "SEQ"),
                ("B", 12.50, "コンテナNo."),
                ("C", 4.43, "SZ"),
                ("D", 4.43, "TP"),
                ("E", 4.43, "F/E"),
                ("F", 11, "ロケーション"),
                ("G", 6.30, "VAN指定"),
                ("H", 6.30, "ランク"),
                ("I", 11, "貨物種別(SRC)"),
                ("J", 7.71, "危険品"),
                ("K", 7.71, "Reefer"),
                ("L", 11, "プレクーリング"),
                ("M", 7.71, "As Dry"),
                ("N", 11, "オーバーサイズ"),
                ("O", 9.80, "ピック日"),
                ("P", 9.80, "ピック場所"),
                ("Q", 7.71, "ドレイ"),
                ("R", 7.71, "VAN詰場所"),
                ("S", 12.50, "搬入CY"),
                ("T", 11, "早期搬入可能日"),
                ("U", 7.71, "UD/OD"),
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
    }
}
