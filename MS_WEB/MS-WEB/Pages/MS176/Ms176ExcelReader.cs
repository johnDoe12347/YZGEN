using ClosedXML.Excel;

namespace MS_WEB.Pages.MS176
{
    public class Ms176ExcelReader : IMs176ExcelReader
    {
        public async ValueTask<XLWorkbook> ReadAll(string filePath)
        {
            try
            {
                XLWorkbook workBook = new XLWorkbook(filePath);
                return workBook;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
