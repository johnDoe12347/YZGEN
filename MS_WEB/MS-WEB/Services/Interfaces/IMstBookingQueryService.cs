using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstBookingQueryService
    {
        public ValueTask<MstBooking?> FetchOneByIdAsync(int bookingId);
        public ValueTask<List<MstBooking>> FetchByOperatorCdAndPortScheduleIdsAsync(string operatorCd, List<int> portScheduleIds);
        public ValueTask<MstBooking?> FetchByBookingCdAndOperatorCdAsync(int bookingCd, string operatorCd);
        public ValueTask<MstBooking?> FetchByBookingNoAndOperatorCdAsync(string? bookingNo, string operatorCd);
        public ValueTask<MstBooking> FetchByBookingIdAsync(int bookingId);
        public ValueTask<MstBooking> FetchByBookingNosync(string bookingNo);
        public ValueTask<List<MstBooking>> FetchByOperatorCdAsync(string operatorCd);
        public ValueTask<MstBooking> FetchByPortscheduleIdAndOperatorCdAndBookingIdAsync(int portscheduleId, string operatorCd, int bookingId);
        public ValueTask<List<MstBooking>> FetchByPortScheduleIdAndOperatorCdAsync(int portScheduleId, string operatorCd);
        public ValueTask<List<MstBooking>> FetchBookingContainerChangeListAsync(string? shippingCode, string operatorCode);
        public ValueTask<List<MstBooking>> FetchByPortscheduleIdListAsync(List<int> portscheduleIdList);
        public ValueTask<List<MstBooking>> FetchAllBookingAsync();
        public ValueTask<bool> HasSameBookingAsync(int? bookingId, string operatorCd, DateTime? updateDt);
        public ValueTask<bool> HasSameBookingNumberAsync(MstPortschedule portschedule, IEnumerable<MstBooking> bookings);
        public ValueTask<MstBooking> FetchByBookingIdAndOperatorCdAsync(int bookingId, string operatorCd);
        public ValueTask<List<MstBooking>> FetchByBookingIdListAsync(List<int?> bookingIdList);
        public ValueTask<bool> IsUsingSameVesselAsync(string vesselCd);
        public ValueTask<List<MstBooking>> FetchByBookingNoAndOperatorCdsync(string bookingNo, string operatorCd);
        public ValueTask<List<MstBooking>> FetchByPortScheduleIdAsync(int portScheduleId);
        public ValueTask<int> FetchByBookingIdDescAsync(string inputBookingNo);
        public ValueTask<List<MstBooking>> FetchByPortScheduleIdAndBookingIdAndOperatorCdAsync(int portScheduleId, int bookingId, string operatorCd);
    }
}
