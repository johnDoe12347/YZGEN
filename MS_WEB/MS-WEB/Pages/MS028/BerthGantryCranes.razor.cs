using Microsoft.AspNetCore.Components;
using MS_WEB.Data;

namespace MS_WEB.Pages.MS028
{
    public partial class BerthGantryCranes : ComponentBase
    {
        [Parameter]
        public List<MsmBit> Bits { get; set; } = new();
        [Parameter]
        public List<MsmBerth> Berths { get; set; } = new();
        [Parameter]
        public List<MsmGantryCrane> GantryCranes { get; set; } = new();

        private int _totalBerthLength = 0;

        protected override void OnParametersSet()
        {
            SetContentsWidth();
        }

        private void SetContentsWidth()
        {
            _totalBerthLength = Berths?.Sum(x => x.Length) ?? 0;
        }

        private string CalculateGantryCraneRangeStyle(MsmGantryCrane gantryCrane)
        {
            var style = "display:none;";
            try
            {
                var styles = new List<string>();

                var gantryCraneRange = gantryCrane.MaxDistance - gantryCrane.MinDistance;
                styles.Add($"width:{gantryCraneRange}px;");

                styles.Add($"left:{gantryCrane.MinDistance}px;");

                style = string.Join(" ", styles);
            }
            catch (Exception ex)
            {
                style = "display:none;";
            }

            return style;
        }

    }
}
