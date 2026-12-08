using Microsoft.AspNetCore.Components;
using MS_WEB.Data;

namespace MS_WEB.Pages.MS028
{
    public partial class BerthAreaMap : ComponentBase
    {
        [Parameter]
        public List<MsmBerth> Berths { get; set; } = new();

        [Parameter]
        public int DisplayDays { get; set; } = 7;

        private int _mapHeight = 0;

        protected override void OnParametersSet()
        {
            SetMapHeight();
        }

        private void SetMapHeight()
        {
            var oneDayHeight = 193;
            _mapHeight = oneDayHeight * DisplayDays;
        }


    }
}
