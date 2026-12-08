using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS089
{
    public class RouteDataForGridView
    {
        public RouteDataForGridView(MsmRoute route, MsmShippingLine shippingLine)
        {
            RoutesCd = route.RoutesCd;
            RoutesNm = route.RoutesNm;
            BackColor = route.BackColor;
            TextColor = route.TextColor;
            ShippingCd = route.ShippingCd;
            OperatorCd = route.OperatorCd;
            DeleteFlg = route.DeleteFlg;

            if (shippingLine != null)
            {
                _shippingLineBackColor = shippingLine.BackColor;
                _shippingLineTextColor = shippingLine.TextColor;
            }
        }

        public RouteDataForGridView() { }

        public string RoutesCd { get; set; } = null!;
        public string? RoutesNm { get; set; }
        public string? BackColor { get; set; }
        public string? TextColor { get; set; }
        public string? ShippingCd { get; set; }
        public string? OperatorCd { get; set; }
        public string Text { get; set; } = "Text";
        public int? DeleteFlg { get; set; } = 0;

        public RouteDataForGridView Clone()
        {
            return new RouteDataForGridView
            {
                RoutesCd = this.RoutesCd,
                RoutesNm = this.RoutesNm,
                BackColor = this.BackColor,
                TextColor = this.TextColor,
                ShippingCd = this.ShippingCd,
                OperatorCd = this.OperatorCd,
                ShippingLineBackColor = this.ShippingLineBackColor,
                ShippingLineTextColor = this.ShippingLineTextColor,
                DeleteFlg = this.DeleteFlg
            };
        }

        private string? _shippingLineBackColor;
        private string? _shippingLineTextColor;
        public string ShippingLineBackColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_shippingLineBackColor) == true ? DefaultColor.BackColor : _shippingLineBackColor;
            }
            set
            {
                _shippingLineBackColor = value;
            }
        }

        public string ShippingLineTextColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_shippingLineTextColor) == true ? DefaultColor.TextColor : _shippingLineTextColor;
            }
            set
            {
                _shippingLineTextColor = value;
            }
        }

        public MsmRoute ConvertToMsmRoute()
        {
            return new MsmRoute
            {
                RoutesCd = this.RoutesCd,
                RoutesNm = this.RoutesNm,
                BackColor = this.BackColor,
                TextColor = this.TextColor,
                ShippingCd = this.ShippingCd,
                OperatorCd = this.OperatorCd,
                DeleteFlg = this.DeleteFlg
            };
        }
    }
}
