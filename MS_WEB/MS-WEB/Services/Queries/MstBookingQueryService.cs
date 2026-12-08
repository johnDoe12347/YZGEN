using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.User.OperatorCodes;

namespace MS_WEB.Services.Queries
{
    public class MstBookingQueryService : IMstBookingQueryService
    {
        private readonly AomiMsContext _context;

        public MstBookingQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<MstBooking?> FetchOneByIdAsync(int bookingId)
        {
            return await _context.MstBookings
                .SingleOrDefaultAsync(b => b.BookingId == bookingId);
        }

        public async ValueTask<List<MstBooking>> FetchByOperatorCdAndPortScheduleIdsAsync(string operatorCd, List<int> portScheduleIds)
        {
            var mstBookings = _context.MstBookings
                .AsNoTracking()
                .Where(mstBooking => mstBooking.DeleteFlg == 0
                && mstBooking.PortScheduleId.HasValue && portScheduleIds.Contains(mstBooking.PortScheduleId.Value));

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBookings = mstBookings.Where(mstBooking => mstBooking.OperatorCd == operatorCd);

            return await mstBookings.ToListAsync();
        }

        public async ValueTask<MstBooking?> FetchByBookingCdAndOperatorCdAsync(int bookingCd, string operatorCd)
        {
            var mstBookings = _context.MstBookings
                .AsNoTracking()
                .Where(mstBooking => mstBooking.BookingId == bookingCd
                && mstBooking.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBookings = mstBookings.Where(mstBooking => mstBooking.OperatorCd == operatorCd);

            return await mstBookings.SingleOrDefaultAsync();
        }

        public async ValueTask<MstBooking?> FetchByBookingNoAndOperatorCdAsync(string? bookingNo, string operatorCd)
        {
            var mstBookings = _context.MstBookings
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.BookingNo == bookingNo);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBookings = mstBookings.Where(x => x.OperatorCd == operatorCd);

            return await mstBookings.FirstOrDefaultAsync();
        }

        public async ValueTask<MstBooking> FetchByBookingIdAsync(int bookingId)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.BookingId == bookingId);
        }

        public async ValueTask<MstBooking> FetchByBookingNosync(string bookingNo)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(b => b.DeleteFlg == 0)
                .Where(b => b.BookingNo == bookingNo)
                .SingleOrDefaultAsync();
        }

        public async ValueTask<List<MstBooking>> FetchByOperatorCdAsync(string operatorCd)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(mstBooking =>
                    mstBooking.DeleteFlg == 0
                    && mstBooking.OperatorCd == operatorCd)
                .ToListAsync();
        }

        public async ValueTask<MstBooking> FetchByPortscheduleIdAndOperatorCdAndBookingIdAsync(int portscheduleId, string operatorCd, int bookingId)
        {
            var mstBooking = _context.MstBookings
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portscheduleId
                    && x.BookingId == bookingId);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBooking = mstBooking.Where(x => x.OperatorCd == operatorCd);

            return await mstBooking.FirstOrDefaultAsync();
        }

        public async ValueTask<MstBooking> FetchByBookingIdAndOperatorCdAsync(int bookingId, string operatorCd)
        {
            var mstBookings = _context.MstBookings
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.BookingId == bookingId);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBookings = mstBookings.Where(x => x.OperatorCd == operatorCd);

            return await mstBookings.SingleOrDefaultAsync();
        }

        public async ValueTask<List<MstBooking>> FetchByPortScheduleIdAndOperatorCdAsync(int portScheduleId, string operatorCd)
        {
            var mstBooking = _context.MstBookings
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .Where(x => x.PortScheduleId == portScheduleId);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBooking = mstBooking.Where(x => x.OperatorCd == operatorCd);

            return await mstBooking.ToListAsync();
        }

        public async ValueTask<List<MstBooking>> FetchBookingContainerChangeListAsync(string? shippingCode, string operatorCode)
        {
            var mstBooking = _context.MstBookings
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .Where(x => x.ShippingCd == shippingCode);

            if (User.CannotQueryAcrossOperators(operatorCode))
                mstBooking = mstBooking.Where(x => x.OperatorCd == operatorCode);

            return await mstBooking.ToListAsync();
        }

        public async ValueTask<List<MstBooking>> FetchByPortscheduleIdListAsync(List<int> portscheduleIdList)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(mstBooking =>
                    mstBooking.DeleteFlg == 0
                    && mstBooking.PortScheduleId != null
                    && portscheduleIdList.Contains(mstBooking.PortScheduleId ?? 0))
                .ToListAsync();
        }

        public async ValueTask<List<MstBooking>> FetchAllBookingAsync()
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<bool> HasSameBookingAsync(int? bookingId, string operatorCd, DateTime? updateDt)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .AnyAsync(x =>
                    x.DeleteFlg == 0
                    && (bookingId == null
                        || x.BookingId == bookingId)
                    && x.OperatorCd == operatorCd
                    && x.UpdateDt == updateDt);
        }

        public async ValueTask<bool> HasSameBookingNumberAsync(MstPortschedule portschedule, IEnumerable<MstBooking> bookings)
        {
            var bookingNumbers = bookings
                .Select(b => b.BookingNo);

            return await _context.MstBookings
                .AsNoTracking()
                .AnyAsync(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portschedule.PortScheduleId
                    && bookingNumbers.Any(no => no == x.BookingNo));
        }

        public async ValueTask<List<MstBooking>> FetchByBookingIdListAsync(List<int?> bookingIdList)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(mstBooking =>
                    mstBooking.DeleteFlg == 0
                    && bookingIdList.Contains(mstBooking.BookingId))
                .ToListAsync();
        }

        public async ValueTask<bool> IsUsingSameVesselAsync(string vesselCd)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .AnyAsync(mstBooking =>
                    mstBooking.DeleteFlg == 0
                    && mstBooking.VesselCd == vesselCd);
        }

        public async ValueTask<List<MstBooking>> FetchByBookingNoAndOperatorCdsync(string bookingNo, string operatorCd)
        {
            var mstBookings = _context.MstBookings
                .AsNoTracking()
                .Where(b =>
                    b.DeleteFlg == 0
                    && b.BookingNo == bookingNo
                    && b.PortScheduleId.HasValue);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBookings = mstBookings.Where(b => b.OperatorCd == operatorCd);

            return await mstBookings
                .OrderByDescending(b => b.BookingId)
                .ToListAsync();
        }

        public async ValueTask<List<MstBooking>> FetchByPortScheduleIdAsync(int portScheduleId)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(mstBooking => mstBooking.DeleteFlg == 0
                && mstBooking.PortScheduleId == portScheduleId)
                .ToListAsync();
        }

        public async ValueTask<int> FetchByBookingIdDescAsync(string inputBookingNo)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.BookingNo == inputBookingNo)
                .OrderByDescending(x => x.BookingId)
                .Select(x => x.BookingId)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<List<MstBooking>> FetchByPortScheduleIdAndBookingIdAndOperatorCdAsync(int portScheduleId, int bookingId, string operatorCd)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portScheduleId
                    && (bookingId == 0
                        || x.BookingId == bookingId)
                    && x.OperatorCd == operatorCd)
                .ToListAsync();
        }
    }
}
