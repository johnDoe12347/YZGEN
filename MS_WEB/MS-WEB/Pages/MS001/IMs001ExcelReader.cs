using Microsoft.AspNetCore.Components.Forms;

namespace MS_WEB.Pages.MS001
{
    public interface IMs001ExcelReader
    {
        public ValueTask<List<FreeTimeBl>> ReadAllBl(IBrowserFile file);
        public ValueTask<List<FreeTimeContainer>> ReadAllContainer(IBrowserFile file);
        public ValueTask<List<ContainerInformation>> ReadAllRemark(IBrowserFile file);
        public ValueTask<List<BlContainer>> ReadBlContainer(IBrowserFile file);
    }
}
