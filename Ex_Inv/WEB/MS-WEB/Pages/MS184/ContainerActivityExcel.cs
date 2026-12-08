using ClosedXML.Excel;

namespace MS_WEB.Pages.MS184
{
    public class ContainerActivityExcel: XLWorkbook
    {
        private string[] _header = { "STATUS", "コンテナNO", "SZ", "TP", "F/E", "本船", "CALLSIGN", "輸入VOY", "輸出VOY", "ETA", "CY", "港運業者", "船社", "B/L NO", "BOOKING NO" };
        private string[] _headerDateColumn = { "DATE_DS", "CY日数", "DATE_GO", "返却先", "搬入CY", "DATE_GI", "DT日数", "DATE_LD", "DATE_PI", "DATE_PO", "ランク" };

        public ContainerActivityExcel(List<WorkingContainer> workingContainers, bool showDateColumn)
        {
            CreatExcelSheet(workingContainers, showDateColumn);
        }

        private void CreatExcelSheet(List<WorkingContainer> workingContainers,bool showDateColumn)
        {
            var worksheet = Worksheets.Add("Sheet1");
            CreateHeader(worksheet, showDateColumn);
            CreateContainerActivityList(worksheet, workingContainers, showDateColumn);
        }

        private void CreateHeader(IXLWorksheet worksheet, bool showDateColumn)
        {
            var column = 'A';
            string[] headers;
            if (showDateColumn)
            {
                headers = _header.Concat(_headerDateColumn).ToArray();
            }
            else
            {
                headers = _header;
            }

            foreach (var header in headers)
            {
                worksheet.Cell($"{column}1").Value = header;
                column++;
            }
        }

        private void CreateContainerActivityList(IXLWorksheet worksheet, List<WorkingContainer> workingContainers,bool showDateColumn)
        {
            var rowNo = 2;

            foreach (var workingContainer in workingContainers)
            {
                worksheet.Cell($"A{rowNo}").Value = workingContainer.InventoryStatus;
                worksheet.Cell($"B{rowNo}").Value = workingContainer.ContainerNo;
                worksheet.Cell($"C{rowNo}").Value = workingContainer.ContainerSize;
                worksheet.Cell($"D{rowNo}").Value = workingContainer.ContainerType;
                worksheet.Cell($"E{rowNo}").Value = workingContainer.FreightformCode;
                worksheet.Cell($"F{rowNo}").Value = workingContainer.VesselCode;
                worksheet.Cell($"G{rowNo}").Value = workingContainer.CallSign;
                worksheet.Cell($"H{rowNo}").Value = workingContainer.ImpVoyageNo;
                worksheet.Cell($"I{rowNo}").Value = workingContainer.ExpVoyageNo;
                worksheet.Cell($"J{rowNo}").Value = workingContainer.Eta?.ToString("yyyy/MM/dd");
                worksheet.Cell($"K{rowNo}").Value = workingContainer.YardBlockId;
                worksheet.Cell($"L{rowNo}").Value = workingContainer.OperatorCode;
                worksheet.Cell($"M{rowNo}").Value = workingContainer.ShippingCode;
                worksheet.Cell($"N{rowNo}").Value = workingContainer.BlNo;
                worksheet.Cell($"O{rowNo}").Value = workingContainer.BookingNo;
                if (showDateColumn)
                {
                    worksheet.Cell($"P{rowNo}").Value = workingContainer.WorkEndDateDs?.ToString("yyyy/MM/dd");
                    worksheet.Cell($"Q{rowNo}").Value = workingContainer.DaysInCy;
                    worksheet.Cell($"R{rowNo}").Value = workingContainer.WorkEndDateGo?.ToString("yyyy/MM/dd");
                    worksheet.Cell($"S{rowNo}").Value = workingContainer.ReturnPlaceCode;
                    worksheet.Cell($"T{rowNo}").Value = workingContainer.ReceiptPlaceCode;
                    worksheet.Cell($"U{rowNo}").Value = workingContainer.WorkEndDateGi?.ToString("yyyy/MM/dd");
                    worksheet.Cell($"V{rowNo}").Value = workingContainer.DaysOfDetention;
                    worksheet.Cell($"W{rowNo}").Value = workingContainer.WorkEndDateLd?.ToString("yyyy/MM/dd");
                    worksheet.Cell($"X{rowNo}").Value = workingContainer.WorkEndDatePi?.ToString("yyyy/MM/dd");
                    worksheet.Cell($"Y{rowNo}").Value = workingContainer.WorkEndDatePo?.ToString("yyyy/MM/dd");
                    worksheet.Cell($"Z{rowNo}").Value = workingContainer.RankCode;
                }

                rowNo++;
            }
        }
    }
}
