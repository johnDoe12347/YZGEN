using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using System.Runtime.InteropServices;

namespace MS_WEB.Pages.MS028
{
    public partial class BerthBits : ComponentBase
    {
        [Parameter]
        public List<MsmBit> Bits { get; set; } = new();
        [Parameter]
        public List<MsmBerth> Berths { get; set; } = new();

        private int _totalBerthLength = 0;

        protected override void OnParametersSet()
        {
            SetContentsWidth();
        }

        private void SetContentsWidth()
        {
            _totalBerthLength = Berths?.Sum(x => x.Length) ?? 0;
        }

        public string CalculateBitNumberPosition(MsmBit bit)
        {
            var length = bit.DistanceFromPreviousBit;
            var charWidth = 8;
            var bitNoDigit = bit.BitNo.ToString().Length;
            var leftValue = length - charWidth * bitNoDigit / 2;
            return $"left: {leftValue}px;";
        }

    }
}
