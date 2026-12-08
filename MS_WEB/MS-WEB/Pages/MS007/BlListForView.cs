using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS007
{
    public class BlListForView
    {
        public int BlId { get; set; }
        public string? BlNo { get; set; }
        public string? ShippingCd { get; set; }
        public string? ConsigneeNm { get; set; }
        public string? CommodityNmJpn { get; set; }
        public string? ForwarderCd { get; set; }
        public string? Pol { get; set; }
        public int OriginalBlId {  get; set; }
        public string ShippingCdBackColor { get; set; }
        public string ShippingCdTextColor { get; set; }


        public BlListForView() { }
        public BlListForView(MstBl mstBl, MsmShippingLine? msmShippingLine)
        {

            BlId = mstBl.BlId;
            BlNo = mstBl.BlNo;
            ShippingCd = mstBl.ShippingCd;
            ConsigneeNm = mstBl.ConsigneeNm;
            CommodityNmJpn = mstBl.CommodityNmJpn;
            ForwarderCd = mstBl.ForwarderCd;
            Pol = mstBl.Pol;
            OriginalBlId = mstBl.OriginalBlId.Value;

            if (msmShippingLine != null)
            {
                ShippingCdTextColor = string.IsNullOrWhiteSpace(msmShippingLine.TextColor) ? DefaultColor.TextColor : msmShippingLine.TextColor;
                ShippingCdBackColor = string.IsNullOrWhiteSpace(msmShippingLine.BackColor) ? DefaultColor.BackColor : msmShippingLine.BackColor;
            }
            else
            {
                ShippingCdTextColor = DefaultColor.TextColor;
                ShippingCdBackColor = DefaultColor.BackColor;
            }
        }
    }
}
