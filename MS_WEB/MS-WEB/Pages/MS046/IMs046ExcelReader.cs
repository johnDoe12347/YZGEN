using ClosedXML.Excel;

namespace MS_WEB.Pages.MS046
{
    public interface IMs046ExcelReader
    {
        public XLWorkbook ReadAll(string filePath);
    }
}
