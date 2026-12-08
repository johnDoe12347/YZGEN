using ClosedXML.Excel;

namespace MS_WEB.Pages.MS192
{
    public class Ms192ExcelReader : IMs192ExcelReader
    {
        public async ValueTask<XLWorkbook> ReadAll(string filePath)
        {
            XLWorkbook workBook = new XLWorkbook(filePath);
            return workBook;
        }
    }
}
