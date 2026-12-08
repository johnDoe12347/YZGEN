using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Services.Queries
{
    public class MstPermissionQueryService : IMstPermissionQueryService
    {
        private readonly AomiMsContext _context;

        public MstPermissionQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<MstPermission?> FetchImportPermissionAsync(MstBl bl, MstContainer container)
        {
            var importNo = 1;

            return await _context.MstPermissions
                .AsNoTracking()
                .SingleOrDefaultAsync(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.ImpOrExp == importNo
                    && mstPermission.PortScheduleId == container.PortScheduleId
                    && mstPermission.BlId == bl.BlId
                    && mstPermission.ContainerInfoId == container.ContainerInfoId);
        }

        public async ValueTask<MstPermission?> FetchPermissionAsync(MstBl bl, MstContainer container)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .SingleOrDefaultAsync(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.PortScheduleId == container.PortScheduleId
                    && mstPermission.BlId == bl.BlId
                    && mstPermission.ContainerInfoId == container.ContainerInfoId);
        }

        public async ValueTask<MstPermission> FetchByPermitIdAsync(int permitId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.PermitId == permitId)
                .SingleOrDefaultAsync();
        }

        public async ValueTask<List<MstPermission>> FetchByBlIdAsync(int blId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.BlId == blId)
                .ToListAsync();
        }

        public async ValueTask<List<MstPermission>> FetchByBookingIdAsync(int bookingId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.BookingId == bookingId)
                .ToListAsync();
        }

        public async ValueTask<MstPermission> FetchByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }

        public async ValueTask<List<MstPermission>> FetchAllAsync()
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .ToListAsync();
        }

        public async ValueTask<MstPermission> FetchByContainerInfoIdAndPortscheduleIdAsync(int containerInfoId, int portscheduleId)
        {
            return await _context.MstPermissions
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.DeleteFlg == 0
                && x.ImpOrExp == 2
                && x.ContainerInfoId == containerInfoId
                && x.PortScheduleId == portscheduleId);
        }

        public async ValueTask<bool> HasSamePermissionAsync(int permissionId, DateTime? updateDt)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .AnyAsync(x =>
                    x.PermitId == permissionId
                    && x.UpdateDt == updateDt);
        }

        public async ValueTask<MstPermission?> FetchByIdAsync(int id)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .FirstOrDefaultAsync(x => x.BlId == id);
        }

        public async ValueTask<List<MstPermission>> FetchByPortScheduleIdAsync(int portScheduleId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .Where(x => x.PortScheduleId == portScheduleId)
                .ToListAsync();
        }

        public async ValueTask<List<MstPermission>> FetchByContainersInfoIdAsync(int containerInfoId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.ContainerInfoId == containerInfoId)
                .ToListAsync();
        }

        public async ValueTask<bool> IsUsingSameContainerAsync(int containerInfoId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .AnyAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }

        public async ValueTask<List<MstPermission>> FetchByContainerInfoIdListAsync(List<int> containerInfoIdList)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.ContainerInfoId != null
                    && containerInfoIdList.Contains(mstPermission.ContainerInfoId ?? 0))
                .ToListAsync();
        }

        public async ValueTask<List<MstPermission>> FetchByContainerInfoIdAndDsListAsync(List<int> containerInfoIdList)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.ContainerInfoId != null
                    && containerInfoIdList.Contains(mstPermission.ContainerInfoId ?? 0)
                    && !string.IsNullOrWhiteSpace(mstPermission.DsListNo))
                .ToListAsync();
        }

        public async ValueTask<MstPermission> FetchByContainerInfoIdAndImpOrExpAsync(int containerInfoId, int impOrExp)
        {
            return await _context.MstPermissions
                .FirstOrDefaultAsync(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.ContainerInfoId == containerInfoId
                    && mstPermission.ImpOrExp == impOrExp);
        }

        public async ValueTask<MstPermission?> FetchExportPermissionAsync(MstContainer container)
        {
            var exportNo = 2;

            return await _context.MstPermissions
                .AsNoTracking()
                .SingleOrDefaultAsync(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.ImpOrExp == exportNo
                    && mstPermission.PortScheduleId == container.PortScheduleId
                    && mstPermission.BookingId == container.BookingId
                    && mstPermission.ContainerInfoId == container.ContainerInfoId);
        }

        public async ValueTask<List<MstPermission>> FetchByReexportPeriodAsync(DateTime? reexportPeriodTo)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && ((reexportPeriodTo == null && mstPermission.ReExportPeriodTo == null)
                        || (reexportPeriodTo != null && mstPermission.ReExportPeriodTo < reexportPeriodTo)))
                .ToListAsync();
        }

        public async ValueTask<List<MstPermission>> FetchAllMstPermissionAsync()
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(mstPermission => mstPermission.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MstPermission>> FetchExportPermissionListAsync(List<int> containerInfoIds, List<int?> bookingIds, List<int?> portscheduleIds)
        {
            var exportNo = 2;

            return await _context.MstPermissions
                .AsNoTracking()
                .Where(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.ImpOrExp == exportNo
                    && portscheduleIds.Contains(mstPermission.PortScheduleId.GetValueOrDefault())
                    && bookingIds.Contains(mstPermission.BookingId.GetValueOrDefault())
                    && containerInfoIds.Contains(mstPermission.ContainerInfoId.GetValueOrDefault()))
                .ToListAsync();
        }

        public async ValueTask<List<MstPermission>> FetchImportPermissionListAsync(List<int> containerInfoIds, List<int?> portscheduleIds, List<int> blIds)
        {
            var importNo = 1;

            return await _context.MstPermissions
                .AsNoTracking()
                .Where(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.ImpOrExp == importNo
                    && portscheduleIds.Contains(mstPermission.PortScheduleId)
                    && blIds.Contains(mstPermission.BlId.GetValueOrDefault())
                    && containerInfoIds.Contains(mstPermission.ContainerInfoId.GetValueOrDefault()))
                .ToListAsync();
        }

        public async ValueTask<MstPermission> FetchByGateOutReceptDateAndPlacardNoAsync(string placardNo)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .OrderByDescending(mstPermission => mstPermission.GateOutReceptDate)
                .FirstOrDefaultAsync(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.PlacardNo == placardNo
                    && EF.Functions.DateDiffDay(mstPermission.GateOutReceptDate, DateTime.Now.Date) == 0);
        }

        public async ValueTask<MstPermission> FetchByContainerNoAndGateInReceptDateAsync(string containerNo, DateTime gateInDate)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .FirstOrDefaultAsync(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.ContainerNo == containerNo
                    && EF.Functions.DateDiffMinute(mstPermission.GateInReceptDate.Value, gateInDate) == 0);
        }

        public async ValueTask<MstPermission> FetchByContainerNoAndGateOutDateAsync(string containerNo, DateTime gateOutDate)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .FirstOrDefaultAsync(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.ContainerNo == containerNo
                    && EF.Functions.DateDiffMinute(mstPermission.GateOutDate.Value, gateOutDate) == 0);
        }

        public async ValueTask<MstPermission> FetchBlIdAsync(int blId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .FirstOrDefaultAsync(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.BlId == blId);
        }

        public async ValueTask<List<MstPermission>> FetchBilledContainerPermissionsAsync(IEnumerable<MstPortschedule> mstPortschedules)
        {
            var pids = mstPortschedules.Select(p => p.PortScheduleId);

            return await _context.MstPermissions
                .AsNoTracking()
                .Where(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && pids.Contains(mstPermission.PortScheduleId.GetValueOrDefault()))
                .ToListAsync();
        }

        public async ValueTask<List<MstPermission>> FetchByPortScheduleIdAndLdListNoAsync(int portScheduleId, string ldListNo)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.PortScheduleId == portScheduleId
                    && mstPermission.LdListNo == ldListNo)
                .ToListAsync();
        }
    }
}