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

        public static List<MstBooking> FindBookingListByBookingNo(this List<MstBooking> bookingList, string bookingNo)
        {
            return bookingList
                .Where(b => b.BookingNo == bookingNo)
                .ToList();
        }

        public static List<string>? FindVesselCdList(this List<MstBooking> bookingList)
        {
            return bookingList
                .Select(bookingList => bookingList.VesselCd)
                .Distinct()
                .ToList();
        }

        public static string FindByDrayCd(this List<MstBooking> bookingList, string drayCd)
        {
            return bookingList
                .Where(x => x.DrayCd == drayCd)
                .Select(x => x.DrayNmJpn)
                .FirstOrDefault();
        }

        public static string FindVoyageNo(this List<MstBooking> bookingList)
        {
            return bookingList
                .Select(x => x.VoyageNo)
                .Distinct()
                .FirstOrDefault();
        }
    }
}
