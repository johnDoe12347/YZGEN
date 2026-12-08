using MS_WEB.Data;

namespace MS_WEB.Pages.GT003
{
    public class BlAndBookingForGridView
    {
        public BlAndBookingForGridView() { }

        public BlAndBookingForGridView(MstBooking mstBooking)
        {
            BlAndBookingNo = mstBooking.BookingNo;
            ShippingCd = mstBooking.ShippingCd;
            ShippingNmEng = mstBooking.ShippingNmEng;
            Pol = mstBooking.Pol;
            Pod = mstBooking.Pod;
            FinalDestinationCd = mstBooking.FinalDestinationCd;
            Remarks = mstBooking.Remarks;
            RemarksAdd = mstBooking.RemarksAdd;
        }

        public BlAndBookingForGridView(MstBl bl)
        {
            BlAndBookingNo = bl.BlNo;
            ShippingCd = bl.ShippingCd;
            ShippingNmEng = bl.ShippingNmEng;
            Pol = bl.Pol;
            Pod = bl.Pod;
            FinalDestinationCd = bl.FinalDestinationCd;
            Remarks = bl.Remarks;
            RemarksAdd = bl.RemarksAdd;
        }

        public BlAndBookingForGridView(MstContainer container)
        {
            ShippingCd = container.ShippingCd;
            ShippingNmEng = container.ShippingNmJpn;
            Pol = container.Pol;
            Pod = container.Pod;
            FinalDestinationCd = container.FinalDestinationCd;
            Remarks = container.Remarks;
            RemarksAdd = container.Remarks;
        }

        public string? BlAndBookingNo { get; set; }
        public string? ShippingCd { get; set; }
        public string? ShippingNmEng { get; set; }
        public string? Pol { get; set; }
        public string? Pod { get; set; }
        public string? FinalDestinationCd { get; set; }
        public string? Remarks { get; set; }
        public string? RemarksAdd { get; set; }
    }
}
