using ClosedXML.Excel;

namespace MS_WEB.Pages.MS183
{
    public interface IMs183ExcelWriter
    {
        public ValueTask<Stream> ExcelWriter(XLWorkbook workBook, ReexportPeriodExtension reexportPeriodInformation, List<ReexportExcelData> reexportContainerList);
    }
}
