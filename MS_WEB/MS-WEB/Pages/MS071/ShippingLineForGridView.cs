using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS071
{
    public class ShippingLineForGridView
    {
        public string ShippingCd { get; set; } = null!;
        public string? ShippingNmEng { get; set; }
        public string? ShippingNmJpn { get; set; }
        public string? NaccsCd { get; set; }
        public string BackColor
        {
            get => string.IsNullOrWhiteSpace(_backColor) ? DefaultColor.BackColor : _backColor;
            set => _backColor = value;
        }
        public string TextColor
        {
            get => string.IsNullOrWhiteSpace(_textColor) ? DefaultColor.TextColor : _textColor;
            set => _textColor = value;
        }
        public string? AdminAddress { get; set; }
        public string? NmOfRepresentative { get; set; }
        
        private string? _textColor;
        private string? _backColor;
        public string TextWithBackgroundColor { get; set; }

        public ShippingLineForGridView() { }

        public ShippingLineForGridView(MsmShippingLine shippingLine)
        {
            ShippingCd = shippingLine.ShippingCd;
            ShippingNmEng = shippingLine.ShippingNmEng;
            ShippingNmJpn = shippingLine.ShippingNmJpn;
            NaccsCd = shippingLine.NaccsCd;
            _backColor = shippingLine.BackColor;
            _textColor = shippingLine.TextColor;
            AdminAddress = shippingLine.AdminAddress;
            NmOfRepresentative = shippingLine.NmOfRepresentative;
            TextWithBackgroundColor = "Text";
        }

        public ShippingLineForGridView Clone()
        {
            return new ShippingLineForGridView
            {
                ShippingCd = this.ShippingCd,
                ShippingNmEng = this.ShippingNmEng,
                ShippingNmJpn = this.ShippingNmJpn,
                NaccsCd = this.NaccsCd,
                BackColor = this.BackColor,
                TextColor = this.TextColor,
                AdminAddress = this.AdminAddress,
                NmOfRepresentative = this.NmOfRepresentative,
            };
        }

        public MsmShippingLine ConvertToMsmShippingLine()
        {
            return new MsmShippingLine
            {
                ShippingCd = this.ShippingCd,
                ShippingNmEng = this.ShippingNmEng,
                ShippingNmJpn = this.ShippingNmJpn,
                NaccsCd = this.NaccsCd,
                BackColor = this.BackColor,
                TextColor = this.TextColor,
                AdminAddress = this.AdminAddress,
                NmOfRepresentative = this.NmOfRepresentative,
            };
        }
    }
}
