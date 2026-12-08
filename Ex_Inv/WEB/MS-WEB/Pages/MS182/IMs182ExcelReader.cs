using Microsoft.AspNetCore.Components.Forms;

namespace MS_WEB.Pages.MS182
{
    public interface IMs182ExcelReader
    {
        public ValueTask<Ms182ExcelContents> ReadAll(IBrowserFile file);
    }
}
