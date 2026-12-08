using ClosedXML.Excel;

namespace MS_WEB.Pages.MS176
{
    public interface IMs176ExcelWriter
    {
        public ValueTask<Stream> ExcelWriter(List<ContainerInventoryListForCsv> containerInventoryList, string shippingNameEng);
        public ValueTask PrepareDataForWHLYearly(XLWorkbook excelWorkbook,List<CurrentYearOfDate> currentYearOfDateList,YearlyExportData yearlyExportData, bool isWorkEndDateToday);
        public ValueTask<Stream> ReportOutputExcelWriterForIAL(XLWorkbook excelWorkbook, List<ReportOutputForIAL> reportOutputForIALList);
        public ValueTask<Stream> ReportOutputExcelWriterForSTM(XLWorkbook excelWorkbook, List<ReportOutputForSTM> reportOutputForSTMList,List<ReportOutputForBookedVolume> reportOutputForBookedVolumeList, string shippingNameEng);
        public ValueTask<Stream> ReportOutputExcelWriterForWHL(XLWorkbook excelWorkbook, List<ReportOutputForWHL> reportOutputForWHLList);
        public ValueTask<Stream> ReportOutputExcelWriterForYML(XLWorkbook excelWorkbook, List<ReportOutputForYML> reportOutputForYMLList);
    }
}
