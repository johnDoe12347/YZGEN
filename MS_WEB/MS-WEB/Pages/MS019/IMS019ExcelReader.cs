using Microsoft.AspNetCore.Components.Forms;

namespace MS_WEB.Pages.MS019
{
    public interface IMs019ExcelReader
    {
        public ValueTask<List<ContainerInformation>> ReadAll(IBrowserFile file);
    }
}
