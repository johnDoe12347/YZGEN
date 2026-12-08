using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Pages.MS024;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;

namespace MS_WEB.Services.Transactions
{
    public class BookingContainerChangeTransactionService : IBookingContainerChangeTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factoryMs;
        private readonly IDbContextFactory<AOMICTSContext> _factoryCts;
        private AomiMsContext _contextMs;
        private AOMICTSContext _contextCts;
        private readonly IMstBookingQueryService _mstBookingQueryService;
        private readonly IMstContainerQueryService _mstContainerQueryService;
        private readonly IMstPermissionQueryService _mstPermissionQueryService;
        private DateTime _updateDt;

        public BookingContainerChangeTransactionService(
            IDbContextFactory<AomiMsContext> factoryMs,
            IDbContextFactory<AOMICTSContext> factoryCts,
            IMstBookingQueryService mstBookingQueryService,
            IMstContainerQueryService mstContainerQueryService,
            IMstPermissionQueryService mstPermissionQueryService)
        {
            _factoryMs = factoryMs;
            _factoryCts = factoryCts;
            _mstBookingQueryService = mstBookingQueryService;
            _mstContainerQueryService = mstContainerQueryService;
            _mstPermissionQueryService = mstPermissionQueryService;
        }

        public async ValueTask UpdateBookingContainerChangeAsync(List<MstContainer> containerList, BookingContainerForView exportContainerBefore,
            BookingContainerForView exportContainerAfter, string operatorCd, int createCyoAndCya)
        {
            _contextMs = await _factoryMs.CreateDbContextAsync();
            _contextCts = await _factoryCts.CreateDbContextAsync();

            await ValidateBookingContainerAsync(exportContainerAfter.BookingId, operatorCd, exportContainerBefore.ShippingCd);

            foreach (var container in containerList)
                await ValidateContainerAsync(container.ContainerInfoId, exportContainerBefore.PortScheduleId, exportContainerBefore.BookingId, container.UpdateDt, operatorCd);

            _updateDt = DateTime.Now;

            var mstBooking = await FetchBookingsAsync(exportContainerAfter.BookingId, operatorCd);

            mstBooking.PortScheduleId = exportContainerAfter.PortScheduleId;
            mstBooking.VoyageNo = exportContainerAfter.VoyageNo;
            mstBooking.VesselCd = exportContainerAfter.VesselCd;
            mstBooking.VesselNmJpn = exportContainerAfter.VesselNmJpn;
            //mstBooking.LastUpdatedByCd = exportContainerAfter.LastUpdatedByCd;
            mstBooking.UpdateDt = _updateDt;
            var bookingNoAfter = mstBooking.BookingNo;

            _contextMs.Entry(mstBooking).State = EntityState.Modified;

            foreach (var container in containerList)
            {
                await ExecuteSaveAsync(container, exportContainerBefore, exportContainerAfter, operatorCd, createCyoAndCya, bookingNoAfter);
                await UpdateCtstWorkResultAsync(container, exportContainerAfter, bookingNoAfter);
            }

            _contextMs.SaveChanges();
            _contextCts.SaveChanges();
        }

        private async Task ValidateBookingContainerAsync(int bookingId, string operatorCd, string shippingCd)
        {
            var mstBooking = await _mstBookingQueryService.FetchByBookingIdAndOperatorCdAsync(bookingId, operatorCd);

            if (mstBooking == null)
            {
                throw new InvalidOperationException("データが見つかりません。");
            }
            else
            {
                if (mstBooking.ShippingCd != shippingCd)
                    throw new InvalidOperationException("変更前のBookingの船社と変更後のBookingの船社が異なるため、「Bookingコンテナ変更」処理ができませんでした。");
            }
        }

        private async Task ValidateContainerAsync(int containerInfoId, int portScheduleId, int bookingId, DateTime? updateDt, string operatorCd)
        {
            if (!await _mstContainerQueryService.HasSameContainerAsync(containerInfoId, portScheduleId, bookingId, updateDt, operatorCd))
                throw new InvalidOperationException("データが見つかりません。");

            if (!await _mstPermissionQueryService.IsUsingSameContainerAsync(containerInfoId))
                throw new InvalidOperationException("データが見つかりません。");
        }

        private async ValueTask ExecuteSaveAsync(MstContainer container, BookingContainerForView exportContainerBefore,
            BookingContainerForView exportContainerAfter, string operatorCd, int createCyoAndCya, string bookingNoAfter)
        {
            var mstContainer = await FetchContainerAsync(container.ContainerInfoId, exportContainerBefore.PortScheduleId, exportContainerBefore.BookingId, container.UpdateDt, operatorCd);

            mstContainer.PortScheduleId = exportContainerAfter.PortScheduleId;
            mstContainer.BookingId = exportContainerAfter.BookingId;
            mstContainer.VoyageNo = exportContainerAfter.VoyageNo;
            mstContainer.VesselCd = exportContainerAfter.VesselCd;
            mstContainer.VesselNmJpn = exportContainerAfter.VesselNmJpn;
            //mstContainer.LastUpdatedByCd = exportContainerAfter.LastUpdatedByCd;
            mstContainer.UpdateDt = _updateDt;

            _contextMs.Entry(mstContainer).State = EntityState.Modified;

            var mstPermissionList = await FetchPermissionAsync(container.ContainerInfoId);

            foreach (var mstPermission in mstPermissionList)
            {
                mstPermission.PortScheduleId = exportContainerAfter.PortScheduleId;
                mstPermission.BookingId = exportContainerAfter.BookingId;
                mstPermission.BookingNo = bookingNoAfter;
                //mstPermission.LastUpdatedByCd = exportContainerAfter.LastUpdatedByCd;
                mstPermission.UpdateDt = _updateDt;

                _contextMs.Entry(mstPermission).State = EntityState.Modified;
            }

            if (createCyoAndCya == 2)
            {
                var containerForNaccs = await FetchContainerForNaccsAsync(container.ContainerInfoId, operatorCd);
                var bookingForNaccs = await FetchBookingsAsync(containerForNaccs.BookingId, operatorCd);
                await CreateNaccsAsync(containerForNaccs, bookingForNaccs);
            }
        }

        private async Task<MstBooking> FetchBookingsAsync(int? bookingId, string operatorCd)
        {
            return await _contextMs.MstBookings
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.BookingId == bookingId
                    && x.OperatorCd == operatorCd);
        }

        private async ValueTask<MstContainer> FetchContainerAsync(int containerInfoId, int portScheduleId, int bookingId, DateTime? updateTd, string operatorCd)
        {
            return await _contextMs.MstContainers
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId
                    && x.PortScheduleId == portScheduleId
                    && x.BookingId == bookingId
                    && x.UpdateDt == updateTd
                    && x.OperatorCd == operatorCd);
        }

        private async ValueTask<List<MstPermission>> FetchPermissionAsync(int containerInfoId)
        {
            return await _contextMs.MstPermissions
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId)
                .ToListAsync();
        }

        private async ValueTask<MstContainer> FetchContainerForNaccsAsync(int containerInfoId, string operatorCd)
        {
            return await _contextMs.MstContainers
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId
                    && x.OperatorCd == operatorCd);
        }

        private async ValueTask CreateNaccsAsync(MstContainer container, MstBooking booking)
        {
            MstNacc naccsCyo = new MstNacc();

            naccsCyo.NaccsType = MswCode.NaccsType.CYO;
            naccsCyo.NaccsFolder = nameof(MswCode.NaccsType.CYO);
            naccsCyo.SendrequestFlag = 1;
            naccsCyo.ContainerInfoId = container.ContainerInfoId;
            naccsCyo.ContainerNo = container.ContainerNo;

            naccsCyo.CreateDt = _updateDt;
            naccsCyo.DeleteFlg = 0;

            _contextMs.Entry(naccsCyo).State = EntityState.Added;

            MstNacc naccsCya = new MstNacc();

            naccsCya.NaccsType = MswCode.NaccsType.CYA;
            naccsCya.NaccsFolder = nameof(MswCode.NaccsType.CYA);
            naccsCya.SendrequestFlag = 1;
            naccsCya.PortScheduleId = container.PortScheduleId;
            naccsCya.ContainerInfoId = container.ContainerInfoId;
            naccsCya.ContainerNo = container.ContainerNo;
            naccsCya.BookingId = booking.BookingId;
            naccsCya.BookingNo = booking.BookingNo;

            naccsCya.CreateDt = _updateDt;
            naccsCya.DeleteFlg = 0;

            _contextMs.Entry(naccsCya).State = EntityState.Added;
        }

        private async ValueTask UpdateCtstWorkResultAsync(MstContainer container, BookingContainerForView booking, string bookingNoAfter)
        {
            var workResult = await _contextCts.CtstWorkResults
                .FirstOrDefaultAsync(x =>
                    x.VesselId == container.VesselCd
                    && x.LdVoyageNo == container.VoyageNo
                    && x.ContainerNo == container.ContainerNo);
            if (workResult == null)
                return;

            workResult.AlterBookingId = booking.BookingId;

            _contextCts.Entry(workResult).State = EntityState.Modified;
        }
    }
}
