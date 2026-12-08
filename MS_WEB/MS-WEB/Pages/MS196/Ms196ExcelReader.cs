using ClosedXML.Excel;

namespace MS_WEB.Pages.MS196
{
    public class Ms196ExcelReader : IMs196ExcelReader
    {
        public async ValueTask<XLWorkbook> ReadAll(string filePath)
        {
            XLWorkbook workBook = new XLWorkbook(filePath);
            return workBook;
        }
    }
}
