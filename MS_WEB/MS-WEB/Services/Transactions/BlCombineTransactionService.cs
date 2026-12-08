using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Services.Transactions
{
    public class BlCombineTransactionService : IBlCombineTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public BlCombineTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(int originalBlId, List<int> blIdListToCombine, string operatorCd)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var mstBlListToCombine = await FetchMstBlListToCombineAsync(blIdListToCombine);
                if (mstBlListToCombine.Count != blIdListToCombine.Count)
                    return;

                await SaveMstBlAndMstBlMstContainerAsync(mstBlListToCombine, originalBlId, operatorCd);
                await SaveMstPermissionAsync(blIdListToCombine, originalBlId, operatorCd);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask<List<MstBl>> FetchMstBlListToCombineAsync(List<int> blIdListToCombine)
        {
            return await _context.MstBls
                .Include(mstBl => mstBl.Containers)
                .Where(x =>
                    x.DeleteFlg == 0
                    && blIdListToCombine.Contains(x.BlId)).ToListAsync();
        }

        private async ValueTask SaveMstBlAndMstBlMstContainerAsync(List<MstBl> mstBlListToCombine, int originalBlId, string operatorCd)
        {
            var containerList = CreateContainerList(mstBlListToCombine);

            await DeleteSplitedBlsAsync(mstBlListToCombine, operatorCd);
            await RestoreOriginalBlAsync(originalBlId, containerList, operatorCd);
        }

        private List<MstContainer> CreateContainerList(List<MstBl> mstBlListToCombine)
        {
            List<MstContainer> containerInfoIdList = new();

            foreach (var blItemToCombine in mstBlListToCombine)
            {
                foreach (var containerItem in blItemToCombine.Containers)
                    containerInfoIdList.Add(containerItem);
            }

            return containerInfoIdList;
        }

        private async ValueTask DeleteSplitedBlsAsync(List<MstBl> mstBlListToCombine, string operatorCd)
        {
            foreach (var mstBlItemToCombine in mstBlListToCombine)
            {
                mstBlItemToCombine.DeleteFlg = 1;
                mstBlItemToCombine.UpdateDt = DateTime.Now;
                mstBlItemToCombine.LastUpdatedByCd = operatorCd;

                await RemoveRelationsOfBlContainerAsync(mstBlItemToCombine, mstBlItemToCombine.Containers);
            }
        }

        private async ValueTask RemoveRelationsOfBlContainerAsync(MstBl mstBlItemToCombine, List<MstContainer> containerList)
        {
            var removedBlContainers = mstBlItemToCombine.Containers
                .Where(x => containerList.Has(x))
                .ToList();

            foreach (var removedBlContainer in removedBlContainers)
                mstBlItemToCombine.Containers.Remove(removedBlContainer);

            _context.Update(mstBlItemToCombine);
            await _context.SaveChangesAsync();
        }

        private async ValueTask RestoreOriginalBlAsync(int originalBlId, List<MstContainer> containerList, string operatorCd)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryFetchOriginalMstBlAsync(originalBlId);
            if (result.sameItemExists)
            {
                result.originalMstBl.DeleteFlg = 0;
                result.originalMstBl.UpdateDt = DateTime.Now;
                result.originalMstBl.LastUpdatedByCd = operatorCd;

                await AddRelationsOfContainerAsync(result.originalMstBl, containerList);
            }
        }

        private async ValueTask<(bool sameItemExists, MstBl? originalMstBl)> TryFetchOriginalMstBlAsync(int originalBlId)
        {
            var targetBl = await _context.MstBls
                .Include(mstBl => mstBl.Containers)
                .Where(x =>
                    x.DeleteFlg == 1
                    && x.BlId == originalBlId)
                .SingleOrDefaultAsync();

            return (targetBl is not null, targetBl);
        }

        private async ValueTask AddRelationsOfContainerAsync(MstBl originalMstBl, List<MstContainer> containerList)
        {
            var originalBlContainers = containerList
             .Where(x => !originalMstBl.Containers.Has(x))
             .ToList();

            originalMstBl.Containers.AddRange(originalBlContainers);
            _context.Update(originalMstBl);
            await _context.SaveChangesAsync();
        }

        private async ValueTask SaveMstPermissionAsync(List<int> blIdListToCombine, int originalBlId, string operatorCd)
        {
            var mstPermisionListToDelete = await FetchMstPermissionToDeleteAsync(blIdListToCombine);
            await DeletePermissionAsync(mstPermisionListToDelete, operatorCd);

            var mstPermisionListToRestore = await FetchMstPermissionToRestoreAsync(originalBlId);
            var originalMstBl = await ConfirmOriginalMstBl(originalBlId);
            await RestorePermissionAsync(mstPermisionListToRestore, originalMstBl, operatorCd);
        }

        private async ValueTask<List<MstPermission>> FetchMstPermissionToDeleteAsync(List<int> blIdListToCombine)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && blIdListToCombine.Contains(x.BlId.Value))
                .ToListAsync();
        }

        private async ValueTask DeletePermissionAsync(List<MstPermission> mstPermisionList, string operatorCd)
        {
            if (mstPermisionList.Count == 0)
                return;

            foreach (var currentPermission in mstPermisionList)
            {
                currentPermission.DeleteFlg = 1;
                currentPermission.UpdateDt = DateTime.Now;
                currentPermission.LastUpdatedByCd = operatorCd;

                _context.Entry(currentPermission).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        private async ValueTask<List<MstPermission>> FetchMstPermissionToRestoreAsync(int originalBlId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 1
                    && x.BlId.Value == originalBlId)
                .ToListAsync();
        }

        private async ValueTask<MstBl?> ConfirmOriginalMstBl(int originalBlId)
        {
            return await _context.MstBls
                .Include(mstBl => mstBl.Containers)
                .Where(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.BlId == originalBlId)
                .SingleOrDefaultAsync();
        }

        private async Task RestorePermissionAsync(List<MstPermission> mstPermisionListToRestore, MstBl originalMstBl, string operatorCd)
        {
            if (mstPermisionListToRestore.Count == 0)
                return;

            foreach (var containerItem in originalMstBl.Containers)
            {
                var currentPermission = mstPermisionListToRestore
                    .Where(x => x.ContainerInfoId == containerItem.ContainerInfoId)
                    .Single();

                currentPermission.DeleteFlg = 0;
                currentPermission.UpdateDt = DateTime.Now;
                currentPermission.LastUpdatedByCd = operatorCd;

                _context.Entry(currentPermission).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }
    }
}