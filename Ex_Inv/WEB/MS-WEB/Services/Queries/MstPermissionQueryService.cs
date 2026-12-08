using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstPermissionQueryService : IMstPermissionQueryService
    {
        private readonly MSWeb01Context _context;

        public MstPermissionQueryService(MSWeb01Context context)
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
                .SingleOrDefaultAsync(x => x.BlId == id);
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

    }
}