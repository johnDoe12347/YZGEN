using ClosedXML.Excel;

namespace MS_WEB.Pages.MS046
{
    public interface IMs046ExcelWriter
    {
        public Stream ExcelWriter(XLWorkbook workBook, List<ExportExcelInformation> excelItemList);
    }
}
