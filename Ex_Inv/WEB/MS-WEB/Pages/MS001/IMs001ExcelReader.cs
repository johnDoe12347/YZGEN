using Microsoft.AspNetCore.Components.Forms;

namespace MS_WEB.Pages.MS001
{
    public interface IMs001ExcelReader
    {
        public ValueTask<List<FreeTimeBl>> ReadAll(IBrowserFile file);
    }
}
