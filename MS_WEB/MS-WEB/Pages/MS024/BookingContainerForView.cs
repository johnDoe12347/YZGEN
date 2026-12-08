using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS024
{
    public class BookingContainerForView
    {
        public int BookingId { get; set; }
        public int PortScheduleId { get; set; }
        public string? VesselCd { get; set; }
        public string? VesselNmJpn { get; set; }
        public string? VoyageNo { get; set; }
        public string? BookingNo { get; set; }
        public string? ShippingCd { get; set; }

        public BookingContainerForView() { }

        public BookingContainerForView(MstBooking booking)
        {
            BookingId = booking.BookingId;
            PortScheduleId = booking.PortScheduleId ?? 0;
            VesselCd = booking.VesselCd;
            VoyageNo = booking.VoyageNo;
            BookingNo = booking.BookingNo;
            ShippingCd = booking.ShippingCd;
        }

        public BookingContainerForView(MstBooking booking, MsmVessel vessel)
            : this(booking)
        {
            VesselNmJpn = vessel.VesselNmJpn;
            VesselTextColor = vessel.TextColor;
            VesselBackColor = vessel.BackColor;
        }

        public BookingContainerForView(MstBooking booking, MsmVessel vessel, MstPortschedule portschedule)
            : this(booking, vessel)
        {
            VoyageTextColor = portschedule.TextColorExp;
            VoyageBackColor = portschedule.BackColorExp;
        }

        public string? VoyageBackColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_backColorExp) ? DefaultColor.BackColor : _backColorExp;
            }
            set
            {
                _backColorExp = value;
            }
        }
        private string? _backColorExp { get; set; }

        public string? VoyageTextColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_textColorExp) ? DefaultColor.TextColor : _textColorExp;
            }
            set
            {
                _textColorExp = value;
            }
        }
        private string? _textColorExp { get; set; }

        public string? VesselBackColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_backColor) ? DefaultColor.BackColor : _backColor;
            }
            set
            {
                _backColor = value;
            }
        }
        private string? _backColor { get; set; }

        public string? VesselTextColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_textColor) ? DefaultColor.TextColor : _textColor;
            }
            set
            {
                _textColor = value;
            }
        }
        private string? _textColor { get; set; }

        public string? BookingNoBackColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_bookingNoBackColor) ? DefaultColor.BackColor : _bookingNoBackColor;
            }
            set
            {
                _bookingNoBackColor = value;
            }
        }
        private string? _bookingNoBackColor { get; set; }
    }
}
