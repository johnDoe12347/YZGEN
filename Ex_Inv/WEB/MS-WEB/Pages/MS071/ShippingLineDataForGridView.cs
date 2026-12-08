using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS071
{
    public class ShippingLineDataForGridView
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
        public string? DefaultReturnPlaceCd { get; set; }
        public bool? IsRequiredOutputEdiWithoutScacCode { get; set; }
        public bool? IsRequiredAutoCodecoSending { get; set; }
        public TimeSpan? AutoCodecoSendingInterval { get; set; }
        public bool? IsRequiredAutoCoarriSending { get; set; }
        public TimeSpan? AutoCoarriSendingInterval { get; set; }
        public bool IsRequiredAutoCodecoAndCoarriSending
        {
            get => IsRequiredAutoCodecoSending.GetValueOrDefault()
                && IsRequiredAutoCoarriSending.GetValueOrDefault();
            set
            {
                IsRequiredAutoCodecoSending = value;
                IsRequiredAutoCoarriSending = value;

                if (!value)
                {
                    AutoCodecoSendingInterval = null;
                    AutoCoarriSendingInterval = null;
                }
            }
        }

        public DateTime AutoCodecoAndCoarriSendingInterval
        {
            get
            {
                var time = (TimeSpan)AutoCodecoSendingInterval.GetValueOrDefault();
                return _autoCodecoAndCoarriSendingInterval.Date.Add(time);
            }
            set
            {
                _autoCodecoAndCoarriSendingInterval = value;
                AutoCodecoSendingInterval = value.TimeOfDay;
                AutoCoarriSendingInterval = value.TimeOfDay;
            }
        }
        public int? DeleteFlg { get; set; }

        private string? _textColor;
        private string? _backColor;
        private DateTime _autoCodecoAndCoarriSendingInterval = DateTime.Now;
        public string TextWithBackgroundColor { get; set; }

        public ShippingLineDataForGridView() { }

        public ShippingLineDataForGridView(MsmShippingLine shippingLine)
        {
            ShippingCd = shippingLine.ShippingCd;
            ShippingNmEng = shippingLine.ShippingNmEng;
            ShippingNmJpn = shippingLine.ShippingNmJpn;
            NaccsCd = shippingLine.NaccsCd;
            _backColor = shippingLine.BackColor;
            _textColor = shippingLine.TextColor;
            AdminAddress = shippingLine.AdminAddress;
            NmOfRepresentative = shippingLine.NmOfRepresentative;
            IsRequiredOutputEdiWithoutScacCode = shippingLine.IsRequiredOutputEdiWithoutScacCode.GetValueOrDefault();
            IsRequiredAutoCodecoSending = shippingLine.IsRequiredAutoCodecoSending.GetValueOrDefault();
            AutoCodecoSendingInterval = shippingLine.AutoCodecoSendingInterval;
            IsRequiredAutoCoarriSending = shippingLine.IsRequiredAutoCoarriSending.GetValueOrDefault();
            AutoCoarriSendingInterval = shippingLine.AutoCoarriSendingInterval;
            DefaultReturnPlaceCd = shippingLine.DefaultReturnPlaceCd;
            DeleteFlg = shippingLine.DeleteFlg;
            TextWithBackgroundColor = "Text";
        }

        public ShippingLineDataForGridView Clone()
        {
            return new ShippingLineDataForGridView
            {
                ShippingCd = this.ShippingCd,
                ShippingNmEng = this.ShippingNmEng,
                ShippingNmJpn = this.ShippingNmJpn,
                NaccsCd = this.NaccsCd,
                BackColor = this.BackColor,
                TextColor = this.TextColor,
                AdminAddress = this.AdminAddress,
                NmOfRepresentative = this.NmOfRepresentative,
                IsRequiredOutputEdiWithoutScacCode = this.IsRequiredOutputEdiWithoutScacCode,
                IsRequiredAutoCodecoSending = this.IsRequiredAutoCodecoSending,
                AutoCodecoSendingInterval = this.AutoCodecoSendingInterval,
                IsRequiredAutoCoarriSending = this.IsRequiredAutoCoarriSending,
                AutoCoarriSendingInterval = this.AutoCoarriSendingInterval,
                DefaultReturnPlaceCd = this.DefaultReturnPlaceCd,
                DeleteFlg = this.DeleteFlg
            };
        }

        public MsmShippingLine ConvertToMsmShippingLine(string userName)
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
                IsRequiredOutputEdiWithoutScacCode = this.IsRequiredOutputEdiWithoutScacCode,
                IsRequiredAutoCodecoSending = this.IsRequiredAutoCodecoSending,
                AutoCodecoSendingInterval = this.AutoCodecoSendingInterval,
                IsRequiredAutoCoarriSending = this.IsRequiredAutoCoarriSending,
                AutoCoarriSendingInterval = this.AutoCoarriSendingInterval,
                DefaultReturnPlaceCd = this.DefaultReturnPlaceCd,
                DeleteFlg = this.DeleteFlg,
                LastUpdatedByCd = userName
            };
        }
    }
}
