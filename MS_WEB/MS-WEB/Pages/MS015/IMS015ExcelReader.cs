using Microsoft.AspNetCore.Components.Forms;

namespace MS_WEB.Pages.MS015
{
    public interface IMS015ExcelReader
    {
        public ValueTask<List<ContainerInformation>> ReadAll(IBrowserFile file);
    }
}
