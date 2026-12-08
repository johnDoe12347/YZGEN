using ClosedXML.Excel;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS046
{
    public class Ms046ExcelWriter : IMs046ExcelWriter
    {
        private string _workSheetName = "RFモニタリングシート";
        private bool _firstRender = true;

        public Stream ExcelWriter(XLWorkbook workBook, List<ExportExcelInformation> excelItemList)
        {
            foreach (var excelItem in excelItemList)
            {
                WriteDataForWorkResult(workBook, excelItem);
            }
            workBook.Worksheet(_workSheetName).Delete();
            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private void WriteDataForWorkResult(XLWorkbook workBook, ExportExcelInformation excelItem)
        {
            _firstRender = true;
            var originalWorkSheet = workBook.Worksheet(_workSheetName);
            var workSheet = originalWorkSheet.CopyTo(excelItem.ShippingCd);

            workSheet.Range("B5:G5").Value = $"OPE.{excelItem.ShippingNmJpn}/{excelItem.ImpOrExp}";
            workSheet.Cell(Ms046ExcelCellAddress.VesselCdColum).Value = $"VESSEL:{excelItem.VesselCd}";
            workSheet.Cell(Ms046ExcelCellAddress.VoyageColumn).Value = $"VOY:{excelItem.Voyage}";
            workSheet.Cell(Ms046ExcelCellAddress.EtaColumn).Value = $"ETA:{excelItem.Eta.ToString("yyyy/MM/dd")}";
            workSheet.Cell(Ms046ExcelCellAddress.OutputColumn).Value = $"OUTPUT:{DateTime.Today.Date.ToString("yyyy/MM/dd")}";
            workSheet.Cell(Ms046ExcelCellAddress.TotalContainersOf20ftColumn).Value = excelItem.TotalContainersOf20ftContainer;
            workSheet.Cell(Ms046ExcelCellAddress.TotalDaysOf20ftColumn).Value = excelItem.TotalDaysOf20ftContainer;
            workSheet.Cell(Ms046ExcelCellAddress.TotalContainersOf40ftColumn).Value = excelItem.TotalContainersOf40ftContainer;
            workSheet.Cell(Ms046ExcelCellAddress.TotalDaysOf40ftColumn).Value = excelItem.TotalDaysOf40ftContainer;

            foreach (var (reeferContainerItem, index) in excelItem.ContainerList.Select((rfContainerItem, index) => (rfContainerItem, index)))
            {
                var startItemRow = Ms046ExcelRow.StartItemRow + index;

                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.OnceLandShiftColumn).Value = reeferContainerItem.OnceLandShift;
                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.ListNumberColumn).Value = index + 1;
                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.OperetorColumn).Value = excelItem.ShippingCd;
                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.ContainerNoColumn).Value = reeferContainerItem.ContainerNo;
                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.ContainerSizeColumn).Value = int.Parse(reeferContainerItem.ContainerSize);
                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.ContainerTypeColumn).Value = reeferContainerItem.ContainerType;
                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.VentilationColumn).Value = reeferContainerItem.Ventilation;
                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.SetTemperatureColumn).Value = reeferContainerItem.SetTemperature + reeferContainerItem.ReeferUnit;
                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.StartDateColumn).Value = reeferContainerItem.StartDate.ToString("MM/dd \r\nHH:mm");
                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.StartTemperatureColumn).Value = reeferContainerItem.RecTemperature;
                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.EndDateColumn).Value = reeferContainerItem.EndDate.ToString("MM/dd \r\nHH:mm");
                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.EndTemperatureColumn).Value = reeferContainerItem.EndTemperature;
                workSheet.Cell(startItemRow, Ms046ExcelColumnAddress.DaysColumn).Value = reeferContainerItem.MeasurementDays;

                var dailyMonitoringListForOneContainer = reeferContainerItem.DailyMonitoringList.ToList();

                AddReeferMonitoringDailyRecordToExcelCells(dailyMonitoringListForOneContainer, workSheet, startItemRow);
                _firstRender = false;

                var fontSize = 8;
                var rowHieght = 21;

                workSheet.Range(startItemRow, Ms046ExcelColumnAddress.StartItemColumn, startItemRow, Ms046ExcelColumnAddress.EndItemColumn).Style
                    .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                    .Font.SetFontSize(fontSize);

                workSheet.Row(startItemRow).Height = rowHieght;
            }
        }

        private void AddReeferMonitoringDailyRecordToExcelCells(List<DailyMonitoringInformation> dailyMonitoringListForOneContainer, IXLWorksheet workSheet, int startItemRow)
        {
            foreach (var (dailiyRecordItem, index) in dailyMonitoringListForOneContainer.Select((dailiyRecordItem, index) => (dailiyRecordItem, index)))
            {
                var amColumn = Ms046ExcelColumnAddress.StartAmColumn + index + index;
                var pmColumn = Ms046ExcelColumnAddress.StartPmColumn + index + index;

                if (_firstRender)
                    workSheet.Range(Ms046ExcelRow.HeaderRow, amColumn, Ms046ExcelRow.HeaderRow, pmColumn).Value = dailiyRecordItem.MeasurementDate.ToString("yyyy/MM/dd");

                workSheet.Cell(startItemRow, amColumn).Value = dailiyRecordItem.AmTemperature;
                workSheet.Cell(startItemRow, pmColumn).Value = dailiyRecordItem.PmTemperature;
            }
        }
    }

    public class Ms046ExcelCellAddress
    {
        public static readonly string VesselCdColum = "V5";
        public static readonly string VoyageColumn = "AB5";
        public static readonly string EtaColumn = "AE5";
        public static readonly string OutputColumn = "AI5";
        public static readonly string TotalContainersOf20ftColumn = "AL3";
        public static readonly string TotalDaysOf20ftColumn = "AL4";
        public static readonly string TotalContainersOf40ftColumn = "AM3";
        public static readonly string TotalDaysOf40ftColumn = "AM4";
    }

    public class Ms046ExcelColumnAddress
    {
        public static readonly int OnceLandShiftColumn = 1;
        public static readonly int ListNumberColumn = 2;
        public static readonly int OperetorColumn = 3;
        public static readonly int ContainerNoColumn = 4;
        public static readonly int ContainerSizeColumn = 5;
        public static readonly int ContainerTypeColumn = 6;
        public static readonly int VentilationColumn = 7;
        public static readonly int SetTemperatureColumn = 8;
        public static readonly int StartDateColumn = 9;
        public static readonly int StartTemperatureColumn = 10;
        public static readonly int EndDateColumn = 11;
        public static readonly int EndTemperatureColumn = 12;
        public static readonly int DaysColumn = 13;
        public static readonly int StartAmColumn = 14;
        public static readonly int StartPmColumn = 15;
        public static readonly int StartItemColumn = 1;
        public static readonly int EndItemColumn = 41;
    }

    public class Ms046ExcelRow
    {
        public static readonly int HeaderRow = 7;
        public static readonly int StartItemRow = 9;
    }

}


