using ClosedXML.Excel;

namespace MS_WEB.Pages.MS046
{
    public class Ms046ExcelReader : IMs046ExcelReader
    {
        public XLWorkbook ReadAll(string filePath)
        {
            XLWorkbook workBook = new XLWorkbook(filePath);
            return workBook;
        }
    }
}
