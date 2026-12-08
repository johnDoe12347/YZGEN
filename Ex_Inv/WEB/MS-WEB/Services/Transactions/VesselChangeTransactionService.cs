using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS023;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Services.Transactions
{
    public class VesselChangeTransactionService : IVesselChangeTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;
        private readonly IMstBookingQueryService _mstBookingQueryService;

        public VesselChangeTransactionService(
            IDbContextFactory<MSWeb01Context> factory,
            IMstBookingQueryService mstBookingQueryService)
        {
            _factory = factory;
            _mstBookingQueryService = mstBookingQueryService;
        }

        public async ValueTask SaveChangedVessel(VesselForView updatedVessel, string operatorCd, int naccsCyoCyaProcess, MstBooking mstBooking)
        {
            _context = await _factory.CreateDbContextAsync();

            await ValidateForOtherUsedAsync(mstBooking.BookingId, operatorCd, mstBooking.UpdateDt);

            var bookingList = await FetchBookingsAsync(updatedVessel.PortScheduleIdBefore, updatedVessel.BookingId, updatedVessel.ShippingCdBefore, operatorCd);

            var bookingIdList = new List<int>();
            var containerInfoList = new List<dynamic>();

            if (!bookingList.Any())
                throw new InvalidOperationException("データが見つかりません。");

            foreach (var booking in bookingList)
            {
                booking.VesselCd = updatedVessel.VesselCdAfter;
                booking.VoyageNo = updatedVessel.ExpVoyNoAfter;
                booking.PortScheduleId = updatedVessel.PortScheduleIdAfter;
                booking.VesselNmJpn = updatedVessel.VesselNmJpnAfter;
                //booking.LastUpdatedByCd = LoginId;
                booking.UpdateDt = DateTime.Now;

                bookingIdList.Add(booking.BookingId);

                _context.Entry(booking).State = EntityState.Modified;
            }

            foreach (var bookingId in bookingIdList)
            {
                var mstContainerList = await FetchContainersAsync(updatedVessel.PortScheduleIdBefore, bookingId, operatorCd);

                if (mstContainerList.Any())
                {
                    foreach (var mstContainer in mstContainerList)
                    {
                        mstContainer.VesselCd = updatedVessel.VesselCdAfter;
                        mstContainer.VoyageNo = updatedVessel.ExpVoyNoAfter;
                        mstContainer.PortScheduleId = updatedVessel.PortScheduleIdAfter;
                        mstContainer.VesselNmJpn = updatedVessel.VesselNmJpnAfter;
                        //mstContainer.LastUpdatedByCd = LoginId;
                        mstContainer.UpdateDt = DateTime.Now;

                        containerInfoList.Add(new
                        {
                            PortScheduleId = mstContainer.PortScheduleId,
                            ContainerInfoId = mstContainer.ContainerInfoId,
                            ContainerNo = mstContainer.ContainerNo,
                            BookingId = mstContainer.BookingId,
                            BookingNo = bookingList.FindBookingNoByBookingId(mstContainer.BookingId ?? 0)
                        });

                        _context.Entry(mstContainer).State = EntityState.Modified;
                    }
                }
            }

            if (containerInfoList.Any())
            {
                foreach (var containerItem in containerInfoList)
                {
                    var permissionResult = await FetchPermissionAsync(updatedVessel.PortScheduleIdBefore, containerItem.ContainerInfoId);

                    if (permissionResult != null)
                    {
                        permissionResult.PortScheduleId = updatedVessel.PortScheduleIdAfter;
                        //permissionResult.LastUpdatedByCd = LoginId;
                        permissionResult.UpdateDt = DateTime.Now;

                        _context.Entry(permissionResult).State = EntityState.Modified;
                    }
                }

                if (naccsCyoCyaProcess == 2)
                {
                    CreateNaccsCyoCyaAsync(containerInfoList);
                }
            }

            await _context.SaveChangesAsync();
        }

        private async Task<List<MstBooking>> FetchBookingsAsync(int portScheduleIdBefore, int? bookingId, string shippingCd, string operatorCd)
        {
            return await _context.MstBookings
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portScheduleIdBefore
                    && (bookingId == 0
                        || x.BookingId == bookingId)
                    && x.OperatorCd == operatorCd
                    && (string.IsNullOrEmpty(shippingCd) ? true : x.ShippingCd == shippingCd))
                .ToListAsync();
        }

        private async ValueTask<List<MstContainer>> FetchContainersAsync(int portScheduleIdBefore, int bookingId, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portScheduleIdBefore
                    && x.BookingId == bookingId
                    && x.OperatorCd == operatorCd)
                .ToListAsync();
        }

        private async ValueTask<MstPermission> FetchPermissionAsync(int portScheduleIdBefore, int containerInfoId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portScheduleIdBefore
                    && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask CreateNaccsCyoCyaAsync(List<dynamic> containerInfoList)
        {
            foreach (var container in containerInfoList)
            {
                var naccsCyo = new MstNacc();

                naccsCyo.NaccsType = MswCode.NaccsType.CYO;
                naccsCyo.NaccsFolder = nameof(MswCode.NaccsType.CYO);
                naccsCyo.SendrequestFlag = 1;
                naccsCyo.ContainerInfoId = container.ContainerInfoId;
                naccsCyo.ContainerNo = container.ContainerNo;

                naccsCyo.CreateDt = DateTime.Now;
                naccsCyo.DeleteFlg = 0;

                _context.Entry(naccsCyo).State = EntityState.Added;

                var naccsCya = new MstNacc();

                naccsCya.NaccsType = MswCode.NaccsType.CYA; ;
                naccsCya.NaccsFolder = nameof(MswCode.NaccsType.CYA);
                naccsCya.SendrequestFlag = 1;
                naccsCya.PortScheduleId = container.PortScheduleId;
                naccsCya.ContainerInfoId = container.ContainerInfoId;
                naccsCya.ContainerNo = container.ContainerNo;
                naccsCya.BookingId = container.BookingId;
                naccsCya.BookingNo = container.BookingNo;

                naccsCya.CreateDt = DateTime.Now;
                naccsCya.DeleteFlg = 0;

                _context.Entry(naccsCya).State = EntityState.Added;
            }
        }

        private async ValueTask ValidateForOtherUsedAsync(int? bookingId, string operatorCd, DateTime? updateDt)
        {
            if (!await _mstBookingQueryService.HasSameBookingAsync(bookingId, operatorCd, updateDt))
                throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
        }
    }
}
