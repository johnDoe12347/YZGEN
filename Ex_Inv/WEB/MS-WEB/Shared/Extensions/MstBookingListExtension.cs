using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MstBookingListExtension
    {
        public static int FindBookingIdByPortscheduleAndOperatorCd(this List<MstBooking> bookingList, MstPortschedule portschedule, string operatorCd)
        {
            var booking = bookingList
                .FirstOrDefault(x =>
                    x.PortScheduleId == portschedule.PortScheduleId
                    && x.ShippingCd == portschedule.ShippingCd
                    && x.VesselCd == portschedule.VesselCd
                    && x.VoyageNo == portschedule.ExpVoyageNo
                    && x.OperatorCd == operatorCd);

            return booking == null ? 0 : booking.BookingId;
        }
    }
}
