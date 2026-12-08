using ClosedXML.Excel;
using Microsoft.AspNetCore.Components.Forms;

namespace MS_WEB.Pages.MS183
{
    public interface IMs183ExcelReader
    {
        public ValueTask<XLWorkbook> ReadAll(string filePath);
        public ValueTask<List<ContainerInformation>> ReadAllAsync(IBrowserFile file);
    }
}
