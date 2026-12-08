using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS020
{
    public class FGUnarrivedContainer
    {
        public string BookingNo { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ShippingCd { get; set; }
        public string CarryOutDate { get; set; }

        public string BackColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_shippingLineBackColor) ? DefaultColor.BackColor : _shippingLineBackColor;
            }
            set
            {
                _shippingLineBackColor = value;
            }
        }
        private string? _shippingLineBackColor;

        public string TextColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_shippingLineTextColor) ? DefaultColor.TextColor : _shippingLineTextColor;
            }
            set
            {
                _shippingLineTextColor = value;
            }
        }
        private string? _shippingLineTextColor;
    }
}
