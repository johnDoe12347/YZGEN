using Microsoft.AspNetCore.Components.Forms;

namespace MS_WEB.Pages.MS017
{
    public interface IMS017ExcelReader
    {
        public ValueTask<List<ContainerInformation>> ReadAll(IBrowserFile file);
    }
}
