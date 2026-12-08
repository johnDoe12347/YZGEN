using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using System.Linq;

namespace MS_WEB.Pages.MS028
{
    public partial class BerthMapTimeLine : ComponentBase
    {
        [Parameter]
        public DateTime StartDateTime { get; set; } = DateTime.Now;
        [Parameter]
        public List<MsmBit> Bits { get; set; } = new();
        [Parameter]
        public List<MsmBerth> Berths { get; set; } = new();
        [Parameter]
        public int DisplayDays { get; set; } = 7;

        private int _berthEndWidth = 0;

        protected override void OnParametersSet()
        {
            SetBerthEndDistance();
        }

        private void SetBerthEndDistance()
        {
            var totalBerthLength = Berths?.Sum(x => x.Length) ?? 0;
            var totalBitLength = Bits?.Sum(x => x.DistanceFromPreviousBit) ?? 0;

            if (totalBerthLength > totalBitLength)
                _berthEndWidth = totalBerthLength - totalBitLength;
            else
                _berthEndWidth = 0;
        }

    }
}
