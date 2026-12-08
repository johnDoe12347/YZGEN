using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS183;
using MS_WEB.Pages.MS192;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MstPermissionCommandService : IMstPermissionCommandService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;
        private readonly IMstPermissionQueryService _mstPermissionQueryService;

        public MstPermissionCommandService(
            IDbContextFactory<AomiMsContext> factory,
            IMstPermissionQueryService mstPermissionQueryService)
        {
            _factory = factory;
            _mstPermissionQueryService = mstPermissionQueryService;
        }

        public async ValueTask SaveAsync(IEnumerable<MstPermission> permissions)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var permission in permissions)
                await SaveAsync(permission);
        }

        public async ValueTask DeleteAsync(MstPermission permission)
        {
            _context = await _factory.CreateDbContextAsync();

            var originalPermission = await _context.MstPermissions
                .FirstOrDefaultAsync(c => c.ContainerInfoId == permission.ContainerInfoId
                && c.DeleteFlg == 0);
            if (originalPermission is null) return;

            originalPermission.DeleteFlg = 1;
            originalPermission.UpdateDt = DateTime.Now;
            _context.Entry(originalPermission).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveAsync(MstPermission permission)
        {
            _context = await _factory.CreateDbContextAsync();

            await ValidatePermissionAsync(permission);

            var result = await TryGetPermissionAsync(permission);
            if (result.sameDataExists)
                await UpdateAsync(result.currentPermission, permission);
            else
                await CreateAsync(permission);
        }

        private async ValueTask CreateAsync(MstPermission permission)
        {
            permission.DeleteFlg = 0;
            permission.CreateDt = DateTime.Now;
            permission.UpdateDt = DateTime.Now;

            _context.Entry(permission).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MstPermission currentPermission, MstPermission editedPermission)
        {
            currentPermission.BookingId = editedPermission.BookingId;
            currentPermission.BookingNo = editedPermission.BookingNo;
            currentPermission.EpPermitFlg = editedPermission.EpPermitFlg;
            currentPermission.PermitDate = editedPermission.PermitDate;
            currentPermission.VanCount = editedPermission.VanCount;
            currentPermission.VanWeight = editedPermission.VanWeight;
            currentPermission.VanCapacity = editedPermission.VanCapacity;
            currentPermission.AclCount = editedPermission.AclCount;
            currentPermission.AclWeight = editedPermission.AclWeight;
            currentPermission.AclCapacity = editedPermission.AclCapacity;
            currentPermission.LastUpdatedByCd = editedPermission.LastUpdatedByCd;
            currentPermission.UpdateDt = DateTime.Now;

            _context.Entry(currentPermission).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstPermission? currentPermission)> TryGetPermissionAsync(MstPermission permission)
        {
            var targetPermission = await _context.MstPermissions.FindAsync(permission.PermitId);
            return (targetPermission is not null, targetPermission);
        }

        private async ValueTask ValidatePermissionAsync(MstPermission mstPermission)
        {
            if (mstPermission.PermitId > 0 && !await _mstPermissionQueryService.HasSamePermissionAsync(mstPermission.PermitId, mstPermission.UpdateDt))
                throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
        }

        public async ValueTask MS010SaveAsync(List<MstBl> mstBlList, DateTime? reckoningDate, DateTime? endDate, int freetimePeriod)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var bl in mstBlList)
            {
                foreach (var container in bl.Containers)
                {
                    var result = await TryGetPermissionAsync(bl, container);
                    if (result.sameDataExists)
                        await MS010UpdateAsync(result.currentPermission, reckoningDate, endDate, freetimePeriod);
                    else
                        await MS010CreateAsync(bl, container, reckoningDate, endDate, freetimePeriod);
                }
            }
        }

        private async ValueTask MS010CreateAsync(MstBl bl, MstContainer container, DateTime? reckoningDate, DateTime? endDate, int freetimePeriod)
        {
            var createDate = DateTime.Now;

            MstPermission permission = new()
            {
                PortScheduleId = bl.PortScheduleId,
                ContainerInfoId = container.ContainerInfoId,
                ContainerNo = container.ContainerNo,
                BlId = bl.BlId,
                BlNo = bl.BlNo ?? "",
                ImpOrExp = 1,
                FreetimeStateFlg = 1,
                FreetimeFrom = reckoningDate,
                FreetimeTo = endDate,
                FreetimePeriod = freetimePeriod.ToString(),
                CreateDt = createDate,
                UpdateDt = createDate,
                DeleteFlg = 0
            };

            _context.Entry(permission).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask MS010UpdateAsync(MstPermission permission, DateTime? reckoningDate, DateTime? endDate, int freetimePeriod)
        {
            var updateDate = DateTime.Now;

            permission.FreetimeStateFlg = 1;
            permission.FreetimeFrom = reckoningDate;
            permission.FreetimeTo = endDate;
            permission.FreetimePeriod = freetimePeriod.ToString();
            permission.UpdateDt = updateDate;
            permission.DeleteFlg = 0;

            _context.Entry(permission).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstPermission? currentPermission)> TryGetPermissionAsync(MstBl bl, MstContainer container)
        {
            var targetPermission = await _context.MstPermissions
                .SingleAsync(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.PortScheduleId == bl.PortScheduleId
                    && mstPermission.BlId == bl.BlId
                    && mstPermission.ContainerInfoId == container.ContainerInfoId
                    && mstPermission.ImpOrExp == 1);

            return (targetPermission is not null, targetPermission);
        }

        public async ValueTask SaveDischargeListPermissionNoAndDateAsync(Pages.MS180.ImportContainer importContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetPermissionAsync(importContainer);
            if (result.sameDataExists)
                await UpdaterDischargeListPermissionNoAndDateAsync(result.currentPermission, importContainer);
            else
                await CreateDischargeListPermissionAsync(importContainer);

        }

        private async ValueTask<(bool sameDataExists, MstPermission? currentPermission)> TryGetPermissionAsync(Pages.MS180.ImportContainer importContainer)
        {
            var targetPermission = await _context.MstPermissions.FindAsync(importContainer.PermitId);
            return (targetPermission is not null, targetPermission);
        }

        private async ValueTask UpdaterDischargeListPermissionNoAndDateAsync(MstPermission currentPermission, Pages.MS180.ImportContainer importContainer)
        {
            currentPermission.DsListNo = importContainer.DischargeListPermissionNo;
            currentPermission.DsListDate = importContainer.DischargeListPermissionDate;
            currentPermission.LastUpdatedByCd = importContainer.LastUpdatedByCd;
            currentPermission.UpdateDt = DateTime.Now;

            _context.Entry(currentPermission).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateDischargeListPermissionAsync(Pages.MS180.ImportContainer importContainer)
        {
            MstPermission permission = new();
            permission.ContainerInfoId = importContainer.InfoId;
            permission.PortScheduleId = importContainer.PortScheduleId;
            permission.ContainerNo = importContainer.No;
            permission.BlId = importContainer.BlId;
            permission.BlNo = importContainer.BlNo;
            var importNo = 1;
            permission.ImpOrExp = importNo;
            permission.DsListNo = importContainer.DischargeListPermissionNo;
            permission.DsListDate = importContainer.DischargeListPermissionDate;
            permission.DeleteFlg = 0;
            permission.LastUpdatedByCd = importContainer.LastUpdatedByCd;
            permission.CreateDt = DateTime.Now;

            _context.Entry(permission).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveLoadingListPermissionNoAndDateAsync(Pages.MS181.ExportContainer exportContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetPermissionAsync(exportContainer);
            if (result.sameDataExists)
                await UpdaterLoadingListPermissionNoAndDateAsync(result.currentPermission, exportContainer);
            else
                await CreateLoadingListPermissionAsync(exportContainer);
        }

        private async ValueTask<(bool sameDataExists, MstPermission? currentPermission)> TryGetPermissionAsync(Pages.MS181.ExportContainer exportContainer)
        {
            var targetPermission = await _context.MstPermissions.FindAsync(exportContainer.PermitId);
            return (targetPermission is not null, targetPermission);
        }

        private async ValueTask UpdaterLoadingListPermissionNoAndDateAsync(MstPermission currentPermission, Pages.MS181.ExportContainer exportContainer)
        {
            currentPermission.LdListNo = exportContainer.LoadingListPermissionNo;
            currentPermission.LdListDate = exportContainer.LoadingListPermissionDate;
            currentPermission.LastUpdatedByCd = exportContainer.LastUpdatedByCd;

            currentPermission.UpdateDt = DateTime.Now;

            _context.Entry(currentPermission).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateLoadingListPermissionAsync(Pages.MS181.ExportContainer exportContainer)
        {
            MstPermission permission = new();
            permission.ContainerInfoId = exportContainer.InfoId;
            permission.PortScheduleId = exportContainer.PortScheduleId;
            permission.ContainerNo = exportContainer.No;
            permission.BookingId = exportContainer.BookingId;
            permission.BookingNo = exportContainer.BookingNo;
            var exportNo = 2;
            permission.ImpOrExp = exportNo;
            permission.LdListNo = exportContainer.LoadingListPermissionNo;
            permission.LdListDate = exportContainer.LoadingListPermissionDate;
            permission.DeleteFlg = 0;
            permission.LastUpdatedByCd = exportContainer.LastUpdatedByCd;
            permission.CreateDt = DateTime.Now;

            _context.Entry(permission).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        public async ValueTask MS183UpdateAsync(List<ReexportPeriodDataForGridView> reExportContainerList, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var reExportContainer in reExportContainerList)
            {
                if (!string.IsNullOrWhiteSpace(reExportContainer.ReexportPeriodFrom) && !string.IsNullOrWhiteSpace(reExportContainer.ReexportPeriodTo))
                {
                    var mstPermissionList = await _context.MstPermissions
                        .Where(mstPermission =>
                            mstPermission.DeleteFlg == 0
                            && mstPermission.ContainerInfoId == reExportContainer.ContainerInfoId)
                        .ToListAsync();

                    if (mstPermissionList.Any())
                    {
                        foreach (var mstPermission in mstPermissionList)
                        {
                            mstPermission.ContainerInfoId = reExportContainer.ContainerInfoId;
                            mstPermission.ReExportPeriodFrom = Convert.ToDateTime(reExportContainer.ReexportPeriodFrom);
                            mstPermission.ReExportPeriodTo = Convert.ToDateTime(reExportContainer.ReexportPeriodTo);
                            mstPermission.DeleteFlg = 0;
                            mstPermission.LastUpdatedByCd = userName;
                            mstPermission.UpdateDt = DateTime.Now;

                            _context.Entry(mstPermission).State = EntityState.Modified;
                        }
                    }
                    else
                    {
                        var mstPermission = new MstPermission();
                        mstPermission.ContainerInfoId = reExportContainer.ContainerInfoId;
                        mstPermission.ContainerNo = reExportContainer.ContainerNo;
                        mstPermission.PortScheduleId = reExportContainer.PortScheduledId;
                        mstPermission.BlId = reExportContainer.BlId;
                        mstPermission.BookingId = reExportContainer.BookingId;
                        mstPermission.PermitDate = Convert.ToDateTime(reExportContainer.ReexportPermissionDate);
                        mstPermission.PermitNo = reExportContainer.ReexportPermissionNo;
                        mstPermission.ReExportPeriodFrom = Convert.ToDateTime(reExportContainer.ReexportPeriodFrom);
                        mstPermission.ReExportPeriodTo = Convert.ToDateTime(reExportContainer.ReexportPeriodTo);
                        mstPermission.DeleteFlg = 0;
                        mstPermission.LastUpdatedByCd = userName;
                        mstPermission.CreateDt = DateTime.Now;

                        _context.Entry(mstPermission).State = EntityState.Added;
                    }

                    await _context.SaveChangesAsync();
                }
            }
        }

        public async ValueTask SaveImportGateOutPermissionAsync(MstPermission permission)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetPermissionAsync(permission);
            if (result.sameDataExists)
                await UpdateImportPermissionAsync(result.currentPermission, permission);
            else
                await CreateImportPermissionAsync(permission);
        }

        private async ValueTask CreateImportPermissionAsync(MstPermission permission)
        {
            permission.DeleteFlg = 0;
            permission.ImpOrExp = 1; // 輸入
            permission.CreateDt = DateTime.Now;
            permission.UpdateDt = DateTime.Now;

            _context.Entry(permission).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateImportPermissionAsync(MstPermission currentPermission, MstPermission editedPermission)
        {
            currentPermission.GateOutWhetherFlg = editedPermission.GateOutWhetherFlg;
            currentPermission.DoPermitFlg = editedPermission.DoPermitFlg;
            currentPermission.DoStateFlg = editedPermission.DoStateFlg;
            currentPermission.DoDate = editedPermission.DoDate;
            currentPermission.ForcedOutStateFlg = editedPermission.ForcedOutStateFlg;
            currentPermission.UpdateDt = DateTime.Now;
            currentPermission.LastUpdatedByCd = editedPermission.LastUpdatedByCd;
            currentPermission.DeleteFlg = 0;

            _context.Entry(currentPermission).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask MS192UpdateAsync(ContainerList container, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var mstPermission = await _context.MstPermissions
                .Where(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.ContainerInfoId == container.ContainerInfoId)
                .FirstOrDefaultAsync();

            if (mstPermission == null)
            {
                mstPermission = new()
                {
                    ContainerInfoId = container.ContainerInfoId,
                    DeliveryDate = Convert.ToDateTime(container.DeliveryDate),
                    DeleteFlg = 0,
                    LastUpdatedByCd = userName,
                    CreateDt = DateTime.Now
                };

                _context.Entry(mstPermission).State = EntityState.Added;
            }
            else
            {
                mstPermission.ContainerInfoId = container.ContainerInfoId;
                mstPermission.DeliveryDate = Convert.ToDateTime(container.DeliveryDate);
                mstPermission.DeleteFlg = 0;
                mstPermission.LastUpdatedByCd = userName;
                mstPermission.UpdateDt = DateTime.Now;

                _context.Entry(mstPermission).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        public async ValueTask MS014SaveAsync(MstPermission permission)
        {
            _context = await _factory.CreateDbContextAsync();

            await ValidatePermissionAsync(permission);

            var result = await TryGetPermissionAsync(permission);
            if (result.sameDataExists)
                await MS014UpdateAsync(result.currentPermission, permission);
            else
                await CreateAsync(permission);
        }

        private async ValueTask MS014UpdateAsync(MstPermission? currentPermission, MstPermission permission)
        {
            currentPermission.BookingId = permission.BookingId;
            currentPermission.BookingNo = permission.BookingNo;
            currentPermission.ContainerInfoId = permission.ContainerInfoId;
            currentPermission.ContainerNo = permission.ContainerNo;
            currentPermission.PermitNo = permission.PermitNo;
            currentPermission.PermitDate = permission.PermitDate;
            currentPermission.VanCount = permission.VanCount;
            currentPermission.VanWeight = permission.VanWeight;
            currentPermission.VanCapacity = permission.VanCapacity;
            currentPermission.AclCount = permission.AclCount;
            currentPermission.AclWeight = permission.AclWeight;
            currentPermission.AclCapacity = permission.AclCapacity;
            currentPermission.LastUpdatedByCd = permission.LastUpdatedByCd;
            currentPermission.UpdateDt = DateTime.Now;

            _context.Entry(currentPermission).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveExtendedFreeTimeAsync(MstPermission permission)
        {
            _context = await _factory.CreateDbContextAsync();

            var targetPermission = await _context.MstPermissions.FindAsync(permission.PermitId);
            if (targetPermission == null)
                return;

            targetPermission.DemurrageFrom = permission.DemurrageFrom;
            targetPermission.DemurrageTo = permission.DemurrageTo;
            targetPermission.DemurrageDt = permission.DemurrageDt;
            targetPermission.DemurrageRecycleFlg = permission.DemurrageRecycleFlg;
            targetPermission.UpdateDt = DateTime.Now;
            targetPermission.LastUpdatedByCd = permission.LastUpdatedByCd;

            _context.Entry(targetPermission).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        public async ValueTask UpdateFreeTimeBlAsync(List<MstPermission> permissionList)
        {
            _context = await _factory.CreateDbContextAsync();

            var updateTime = DateTime.Now;

            foreach (var permission in permissionList)
            {
                var mstPermissionList = await _context.MstPermissions
                    .Where(mstPermission => mstPermission.DeleteFlg == 0 && mstPermission.BlId == permission.BlId).ToListAsync();

                foreach (var mstPermission in mstPermissionList)
                {
                    var targetPermission = await _context.MstPermissions.FindAsync(mstPermission.PermitId);
                    if (targetPermission == null)
                        return;

                    targetPermission.FreetimePeriod = permission.FreetimePeriod;
                    targetPermission.FreetimeFrom = permission.FreetimeFrom;
                    targetPermission.FreetimeTo = permission.FreetimeTo;
                    targetPermission.UpdateDt = updateTime;
                    targetPermission.LastUpdatedByCd = permission.LastUpdatedByCd;

                    _context.Entry(targetPermission).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }
            }
        }

        public async ValueTask UpdateFreeTimeContainerAsync(List<MstPermission> permissionList)
        {
            _context = await _factory.CreateDbContextAsync();

            var updateTime = DateTime.Now;

            foreach (var permission in permissionList)
            {
                var mstPermission = await _context.MstPermissions
                    .Where(mstPermission =>
                        mstPermission.DeleteFlg == 0
                        && mstPermission.ContainerInfoId == permission.ContainerInfoId)
                    .FirstOrDefaultAsync();

                var targetPermission = await _context.MstPermissions.FindAsync(mstPermission?.PermitId);
                if (targetPermission == null)
                    return;

                targetPermission.FreetimePeriod = permission.FreetimePeriod;
                targetPermission.FreetimeFrom = permission.FreetimeFrom;
                targetPermission.FreetimeTo = permission.FreetimeTo;
                targetPermission.UpdateDt = updateTime;
                targetPermission.LastUpdatedByCd = permission.LastUpdatedByCd;

                _context.Entry(targetPermission).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }
    }
}