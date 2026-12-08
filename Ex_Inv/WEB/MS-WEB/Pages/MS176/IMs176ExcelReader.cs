using ClosedXML.Excel;

namespace MS_WEB.Pages.MS176
{
    public interface IMs176ExcelReader
    {
        public ValueTask<XLWorkbook> ReadAll(string templateAbsoluteFilePath);
    }
}
