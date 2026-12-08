using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class DemurrageFreeTimeUpdateTransactionService : IDemurrageFreeTimeUpdateTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public DemurrageFreeTimeUpdateTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveByBlIdAsync(List<int> blIds, DateTime freeTimeStatingDate, DateTime freeTimeEndDate, int freeTimeDays, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var resultPermissionList = await FetchMstPermissionsByBlIdsAsync(blIds);
            if (resultPermissionList.Count > 0)
                await UpdateAsync(resultPermissionList, freeTimeStatingDate, freeTimeEndDate, freeTimeDays, userName);
        }

        public async ValueTask SaveByPortScheduleIdAsync(int portScheduleId, DateTime freeTimeStatingDate, DateTime freeTimeEndDate, int freeTimeDays, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var resultPermissionList = await FetchMstPermissionsByPortScheduleIdAsync(portScheduleId);
            if (resultPermissionList.Count > 0)
                await UpdateAsync(resultPermissionList, freeTimeStatingDate, freeTimeEndDate, freeTimeDays, userName);
        }

        private async ValueTask UpdateAsync(List<MstPermission> currentPermissionList, DateTime freeTimeStatingDate, DateTime freeTimeEndDate, int freeTimeDays, string userName)
        {
            UpdateMstPermission(currentPermissionList, freeTimeStatingDate, freeTimeEndDate, freeTimeDays, userName);

            var resultContainerList = await FetchMstContainersAsync(currentPermissionList);
            if (resultContainerList.Count > 0)
            {
                UpdateMstContainer(resultContainerList, freeTimeStatingDate, freeTimeEndDate, userName);
            }

            await _context.SaveChangesAsync();
        }

        private void UpdateMstPermission(List<MstPermission> currentPermissions, DateTime freeTimeStatingDate, DateTime freeTimeEndDate, int freeTimeDays, string userName)
        {
            foreach (var currentPermissionItem in currentPermissions)
            {
                currentPermissionItem.FreetimeFrom = freeTimeStatingDate;
                currentPermissionItem.FreetimeTo = freeTimeEndDate;
                currentPermissionItem.FreetimePeriod = freeTimeDays.ToString();
                currentPermissionItem.UpdateDt = DateTime.Now;
                currentPermissionItem.LastUpdatedByCd = userName;

                _context.Entry(currentPermissionItem).State = EntityState.Modified;
            }
        }

        private void UpdateMstContainer(List<MstContainer> currentContainers, DateTime freeTimeStatingDate, DateTime freeTimeEndDate, string userName)
        {
            foreach (var currentContainerItem in currentContainers)
            {
                currentContainerItem.DemurrageFreeTimeStartDate = freeTimeStatingDate;
                currentContainerItem.DemurrageFreeTimeEndDate = freeTimeEndDate;
                currentContainerItem.UpdateDt = DateTime.Now;
                currentContainerItem.LastUpdatedByCd = userName;

                _context.Entry(currentContainerItem).State = EntityState.Modified;
            }
        }

        private async ValueTask<List<MstPermission>> FetchMstPermissionsByBlIdsAsync(List<int> blIds)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && blIds.Contains(x.BlId ?? 0))
                .ToListAsync();
        }

        private async ValueTask<List<MstPermission>> FetchMstPermissionsByPortScheduleIdAsync(int portScheduleId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portScheduleId
                    && x.BlId != null)
                .ToListAsync();
        }

        private async ValueTask<List<MstContainer>> FetchMstContainersAsync(List<MstPermission>? currentPermissionList)
        {
            List<int> ContainerInfoIdList = new();

            foreach (var permissionItem in currentPermissionList)
            {
                ContainerInfoIdList.Add(permissionItem.ContainerInfoId.Value);
            }

            return await _context.MstContainers
               .Where(x =>
                   x.DeleteFlg == 0
                   && ContainerInfoIdList.Contains(x.ContainerInfoId))
               .ToListAsync();
        }

        public async ValueTask SaveByContainerInfoIdAsync(List<int> containerIds, DateTime freeTimeStatingDate, DateTime freeTimeEndDate, int freeTimeDays, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var resultPermissionList = await FetchMstPermissionsByContainerInfoIdsAsync(containerIds);
            if (resultPermissionList.Count > 0)
                await UpdateAsync(resultPermissionList, freeTimeStatingDate, freeTimeEndDate, freeTimeDays, userName);
        }

        private async ValueTask<List<MstPermission>> FetchMstPermissionsByContainerInfoIdsAsync(List<int> containerIds)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && containerIds.Contains(x.ContainerInfoId ?? 0))
                .ToListAsync();
        }
    }
}
