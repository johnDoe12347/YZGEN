using ClosedXML.Excel;

namespace MS_WEB.Pages.MS196
{
    public interface IMs196ExcelReader
    {
        public ValueTask<XLWorkbook> ReadAll(string filePath);
    }
}
