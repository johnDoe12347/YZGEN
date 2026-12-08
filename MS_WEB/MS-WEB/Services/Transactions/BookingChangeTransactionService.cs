using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class BookingChangeTransactionService : IBookingChangeTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factoryMs;
        private readonly IDbContextFactory<AOMICTSContext> _factoryCts;
        private AomiMsContext _contextMs;
        private AOMICTSContext _contextCts;

        public BookingChangeTransactionService(IDbContextFactory<AomiMsContext> factoryMs, IDbContextFactory<AOMICTSContext> factoryCts)
        {
            _factoryMs = factoryMs;
            _factoryCts = factoryCts;
        }

        public async ValueTask ExecuteAsync(IEnumerable<MstBooking> bookings, MstPortschedule portSchedule, string userName)
        {
            _contextMs = await _factoryMs.CreateDbContextAsync();
            _contextCts = await _factoryCts.CreateDbContextAsync();
            await SaveBookingsAsync(bookings, portSchedule, userName);
        }

        private async Task SaveBookingsAsync(IEnumerable<MstBooking> bookings, MstPortschedule portSchedule, string userName)
        {
            foreach (var booking in bookings)
            {
                var originalBooking = await _contextMs.MstBookings.FindAsync(booking.BookingId);

                if (originalBooking is not null)
                {
                    var vesselName = _contextMs.MsmVessels
                        .FirstOrDefault(x => x.VesselCd == portSchedule.VesselCd)
                        ?.VesselNmJpn
                        ?? "";

                    originalBooking.BookingNo = booking.BookingNo;
                    originalBooking.PortScheduleId = portSchedule.PortScheduleId;
                    originalBooking.VesselCd = portSchedule.VesselCd;
                    originalBooking.VoyageNo = portSchedule.ExpVoyageNo;
                    originalBooking.VesselNmJpn = vesselName;
                    originalBooking.LastUpdatedByCd = userName;
                    originalBooking.UpdateDt = DateTime.Now;

                    _contextMs.Entry(originalBooking).State = EntityState.Modified;

                    await UpdateContainerAsync(originalBooking);
                }
            }

            await _contextMs.SaveChangesAsync();
            await _contextCts.SaveChangesAsync();
        }

        private async ValueTask UpdateContainerAsync(MstBooking booking)
        {
            var containers = await _contextMs.MstContainers
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.BookingId == booking.BookingId)
                .ToListAsync();

            foreach (var mstContainer in containers)
            {
                await UpdateCtstWorkResultAsync(mstContainer, booking);

                mstContainer.PortScheduleId = booking.PortScheduleId;
                mstContainer.VesselCd = booking.VesselCd;
                mstContainer.VoyageNo = booking.VoyageNo;
                mstContainer.VesselNmJpn = booking.VesselNmJpn;
                mstContainer.LastUpdatedByCd = booking.LastUpdatedByCd;
                mstContainer.UpdateDt = DateTime.Now;

                _contextMs.Entry(mstContainer).State = EntityState.Modified;
            }
        }

        private async ValueTask UpdateCtstWorkResultAsync(MstContainer container, MstBooking newBooking)
        {
            var workResult = await _contextCts.CtstWorkResults
                .FirstOrDefaultAsync(x =>
                    x.VesselId == container.VesselCd
                    && x.LdVoyageNo == container.VoyageNo
                    && x.ContainerNo == container.ContainerNo);
            if (workResult == null)
                return;

            workResult.AlterBookingId = newBooking.BookingId;

            _contextCts.Entry(workResult).State = EntityState.Modified;
        }
    }
}
