using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MstBookingListExtensions
    {
        public static MstBooking? FindByBookingId(this List<MstBooking> bookingList, int bookingId)
        {
            return bookingList
                .SingleOrDefault(x => x.BookingId == bookingId);
        }

        public static string FindBookingNoByBookingId(this List<MstBooking> bookingList, int bookingId)
        {
            return bookingList
                .FirstOrDefault(x => x.BookingId == bookingId)
                .BookingNo;
        }

        public static List<string> FindByShippingCd(this List<MstBooking> bookingList, string shippingCd)
        {
            return bookingList
                .Where(b => b.ShippingCd == shippingCd)
                .Select(b => b.BookingId.ToString())
                .ToList();
        }

        public static List<string> FindBookingIdList(this List<MstBooking> mstBookingList)
        {
            return mstBookingList.Select(b => b.BookingId.ToString()).ToList();
        }

        public static List<int?> FindPortscheduleIdList(this List<MstBooking> bookingList)
        {
            return bookingList
                .Select(b => b.PortScheduleId)
                .ToList();
        }

        public static List<string>? FindShippingCdList(this List<MstBooking> bookingList)
        {
            return bookingList
                .Select(bookingList => bookingList.ShippingCd)
                .Distinct()
                .ToList();
        }

        public static MstBooking FindByPortScheduleId(this List<MstBooking> bookingList, int portScheduleId)
        {
            return bookingList
                .OrderByDescending(b => b.BookingId)
                .First(x => x.PortScheduleId == portScheduleId);
        }

        public static List<MstBooking> FindBookingListByShippingCd(this List<MstBooking> bookingList, string shippingCd)
        {
            return bookingList
                .Where(b => b.ShippingCd == shippingCd)
                .ToList();
        }
    }
}
