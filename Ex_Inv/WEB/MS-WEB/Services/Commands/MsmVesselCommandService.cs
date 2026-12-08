using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.CommandServices
{
    public class MsmVesselCommandService : IMsmVesselCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;
        private readonly IMstPortscheduleQueryService _mstPortSchedulesQueryService;
        private readonly IMstBlQueryService _mstBlQueryService;
        private readonly IMstBookingQueryService _mstBookingQueryService;
        private readonly IMstContainerQueryService _mstContainerQueryService;

        public MsmVesselCommandService(
            IDbContextFactory<MSWeb01Context> factory,
            IMstPortscheduleQueryService mstPortSchedulesQueryService,
            IMstBlQueryService mstBlQueryService,
            IMstBookingQueryService mstBookingQueryService,
            IMstContainerQueryService mstContainerQueryService)
        {
            _factory = factory;
            _mstPortSchedulesQueryService = mstPortSchedulesQueryService;
            _mstBlQueryService = mstBlQueryService;
            _mstBookingQueryService = mstBookingQueryService;
            _mstContainerQueryService = mstContainerQueryService;
        }

        public async ValueTask SaveAsync(MsmVessel vessel)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetVesselAsync(vessel);
            if (result.sameDataExists)
                await UpdateAsync(result.currentVessel, vessel);
            else
                await CreateAsync(vessel);
        }

        private async ValueTask CreateAsync(MsmVessel vessel)
        {
            vessel.DeleteFlg = 0;
            vessel.CreateDt = DateTime.Now;

            _context.Entry(vessel).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmVessel currentVessel, MsmVessel editedVessel)
        {
            currentVessel.VesselCd = editedVessel.VesselCd;
            currentVessel.VesselNmEng = editedVessel.VesselNmEng;
            currentVessel.VesselNmJpn = editedVessel.VesselNmJpn;
            currentVessel.VesselRnEng = editedVessel.VesselRnEng;
            currentVessel.CallSign = editedVessel.CallSign;
            currentVessel.ImoNo = editedVessel.ImoNo;
            currentVessel.Nationality = editedVessel.Nationality;
            currentVessel.ShippingCd = editedVessel.ShippingCd;
            currentVessel.BackColor = editedVessel.BackColor;
            currentVessel.TextColor = editedVessel.TextColor;
            currentVessel.Length = editedVessel.Length;
            currentVessel.BowToBridge = editedVessel.BowToBridge;
            currentVessel.GrossTonnage = editedVessel.GrossTonnage;
            currentVessel.PureTonnage = editedVessel.PureTonnage;
            currentVessel.InnerFlg = editedVessel.InnerFlg;
            currentVessel.DeleteFlg = editedVessel.DeleteFlg;
            currentVessel.LastUpdatedByCd = editedVessel.LastUpdatedByCd;
            currentVessel.UpdateDt = DateTime.Now;

            _context.Entry(currentVessel).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmVessel? currentVessel)> TryGetVesselAsync(MsmVessel vessel)
        {
            var targetVessel = await _context.MsmVessels.FindAsync(vessel.VesselCd);
            return (targetVessel is not null, targetVessel);
        }

        public async ValueTask DeleteAsync(List<MsmVessel> vesselList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var vessel in vesselList)
                await ValidateDeletedVesselsAsync(vessel);

            foreach (var vessel in vesselList)
                await ExecuteDeleteAsync(vessel);
        }

        private async ValueTask ExecuteDeleteAsync(MsmVessel vessel)
        {
            var result = await TryGetVesselAsync(vessel);
            if (!result.sameDataExists)
                return;

            result.currentVessel.DeleteFlg = 1;
            result.currentVessel.UpdateDt = DateTime.Now;
            result.currentVessel.LastUpdatedByCd = vessel.LastUpdatedByCd;

            _context.Entry(result.currentVessel).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask ValidateDeletedVesselsAsync(MsmVessel vessel)
        {
            if (await _mstPortSchedulesQueryService.IsUsingSameVesselAsync(vessel.VesselCd))
                throw new InvalidOperationException("選択されたデータは、本船管理等で使用されているため、削除できません。");

            if (await _mstBlQueryService.IsUsingSameVesselAsync(vessel.VesselCd))
                throw new InvalidOperationException("選択されたデータは、B/L情報等で使用されているため、削除できません。");

            if (await _mstBookingQueryService.IsUsingSameVesselAsync(vessel.VesselCd))
                throw new InvalidOperationException("選択されたデータは、Booking情報等で使用されているため、削除できません。");

            if (await _mstContainerQueryService.IsUsingSameVesselAsync(vessel.VesselCd))
                throw new InvalidOperationException("選択されたデータは、コンテナ情報等で使用されているため、削除できません。");
        }
    }
}