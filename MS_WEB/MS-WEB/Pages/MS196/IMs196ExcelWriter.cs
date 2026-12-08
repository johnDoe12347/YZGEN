using ClosedXML.Excel;

namespace MS_WEB.Pages.MS196
{
    public interface IMs196ExcelWriter
    {
        public ValueTask<Stream> ExcelWriter(XLWorkbook workBook, ExportExcelData exportContainerList);
    }
}
