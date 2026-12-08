using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstBookingQueryService : IMstBookingQueryService
    {
        private readonly MSWeb01Context _context;

        public MstBookingQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MstBooking>> FetchAllAsync()
        {
            return await _context.MstBookings
                //.Include(booking => booking.MstPortschedule)
                //.Include(booking => booking.MsmVessel)
                .ToListAsync();
        }

        public async ValueTask<MstBooking?> FetchOneByIdAsync(int bookingId)
        {
            return await _context.MstBookings
                .SingleOrDefaultAsync(b => b.BookingId == bookingId);
        }

        public async ValueTask<List<MstBooking>> FetchByOperatorCdAndPortScheduleIdsAsync(string operatorCd, List<int> portScheduleIds)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(mstBooking => mstBooking.DeleteFlg == 0
                && mstBooking.OperatorCd == operatorCd
                && mstBooking.PortScheduleId.HasValue && portScheduleIds.Contains(mstBooking.PortScheduleId.Value))
                .ToListAsync();
        }

        public async ValueTask<MstBooking?> FetchByBookingCdAndOperatorCdAsync(int bookingCd, string operatorCd)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(mstBooking => mstBooking.BookingId == bookingCd
                && mstBooking.OperatorCd == operatorCd
                && mstBooking.DeleteFlg == 0)
                .SingleOrDefaultAsync();
        }

        public async ValueTask<MstBooking?> FetchByBookingNoAndOperatorCdAsync(string? bookingNo, string operatorCd)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.BookingNo == bookingNo)
                .Where(x => x.OperatorCd == operatorCd)
                .FirstOrDefaultAsync();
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
            return await _context.MstBookings
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portscheduleId
                    && x.OperatorCd == operatorCd
                    && x.BookingId == bookingId);
        }

        public async ValueTask<MstBooking> FetchByBookingIdAndOperatorCdAsync(int bookingId, string operatorCd)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.BookingId == bookingId
                    && x.OperatorCd == operatorCd);
        }

        public async ValueTask<List<MstBooking>> FetchByPortScheduleIdAndOperatorCdAsync(int portScheduleId, string operatorCd)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .Where(x => x.PortScheduleId == portScheduleId)
                .Where(x => x.OperatorCd == operatorCd)
                .ToListAsync();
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
            return await _context.MstBookings
                .AsNoTracking()
                .Where(b =>
                    b.DeleteFlg == 0
                    && b.BookingNo == bookingNo
                    && b.OperatorCd == operatorCd
                    && b.PortScheduleId.HasValue)
                .OrderByDescending(x => x.BookingId)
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

        public async ValueTask<List<MstBooking>> FetchByPortScheduleIdAndBookingNoAndOperatorCdAsync(int portScheduleId, string inputBookingNo, string operatorCd)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portScheduleId
                    && (string.IsNullOrWhiteSpace(inputBookingNo)
                        || x.BookingNo == inputBookingNo)
                    && x.OperatorCd == operatorCd)
                .ToListAsync();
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
