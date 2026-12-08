using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS007
{
    public class BlDataForGridView
    {
        public BlDataForGridView() { }
        public BlDataForGridView(MstBl mstBl, MsmShippingLine msmShippingLine)
        {
            BlId = mstBl.BlId;
            BlNo = mstBl.BlNo;
            ShippingCd = mstBl.ShippingCd;
            ConsigneeNm = mstBl.ConsigneeNm;
            CommodityNmJpn = mstBl.CommodityNmJpn;
            ForwarderCd = mstBl.ForwarderCd;
            Pol = mstBl.Pol;
            CargoWeight = Convert.ToInt32(mstBl.CargoWeight);
            Measurement = mstBl.Measurement;
            Quantity = mstBl.Quantity;
            PackageCd = mstBl.PackageCd;
            UpdateDt = mstBl.UpdateDt;

            if (msmShippingLine != null)
            {
                if (!string.IsNullOrWhiteSpace(msmShippingLine.TextColor))
                    _shippingLineTextColor = msmShippingLine.TextColor;

                if (!string.IsNullOrWhiteSpace(msmShippingLine.BackColor))
                    _shippingLineBackColor = msmShippingLine.BackColor;
            }
        }

        public int BlId { get; set; }
        public string BlNo { get; set; }
        public string ShippingCd { get; set; }
        public string ConsigneeNm { get; set; }
        public string CommodityNmJpn { get; set; }
        public string ForwarderCd { get; set; }
        public string Pol { get; set; }
        public int? CargoWeight { get; set; }
        public int? Measurement { get; set; }
        public int? Quantity { get; set; }
        public string PackageCd { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string LastUpdatedByCd { get; set; }

        private string _shippingLineBackColor;
        private string _shippingLineTextColor;

        public string ShippingLineBackColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_shippingLineBackColor) ? DefaultColor.BackColor : _shippingLineBackColor;
            }
        }

        public string ShippingLineTextColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_shippingLineTextColor) ? DefaultColor.TextColor : _shippingLineTextColor;
            }
        }
    }
}
