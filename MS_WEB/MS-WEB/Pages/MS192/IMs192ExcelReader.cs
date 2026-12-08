using ClosedXML.Excel;

namespace MS_WEB.Pages.MS192
{
    public interface IMs192ExcelReader
    {
        public ValueTask<XLWorkbook> ReadAll(string filePath);
    }
}
