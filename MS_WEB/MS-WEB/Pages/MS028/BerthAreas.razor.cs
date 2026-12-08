using Microsoft.AspNetCore.Components;
using MS_WEB.Data;

namespace MS_WEB.Pages.MS028
{
    public partial class BerthAreas : ComponentBase
    {
        [Parameter]
        public List<MsmBerth> Berths { get; set; }

    }
}
