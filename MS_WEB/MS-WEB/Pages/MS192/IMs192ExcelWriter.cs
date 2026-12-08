using ClosedXML.Excel;

namespace MS_WEB.Pages.MS192
{
    public interface IMs192ExcelWriter
    {
        public ValueTask<Stream> ExcelWriter(XLWorkbook workBook, AdminChangeRequest adminChangeRequest, List<ExportExcelData> exportContainerList);
    }
}
