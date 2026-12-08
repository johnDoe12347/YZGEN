using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CarryOutScheduleRegisterTransactionService : ICarryOutScheduleRegisterTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;
        private DateTime updateDt;

        public CarryOutScheduleRegisterTransactionService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(List<MstContainer> containerList, MstContainer containerUpdate, int portScheduleId, DateTime? gateOutPlanDate, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            updateDt = DateTime.Now;

            foreach (var container in containerList)
            {
                var result = await TryGetContainerAsync(container);

                if (result.sameDataExists)
                {
                    result.currentContainer.ReturnPlaceCd = containerUpdate.ReturnPlaceCd;
                    result.currentContainer.ReturnPreplace = containerUpdate.ReturnPreplace;
                    result.currentContainer.UpdateDt = updateDt;
                    result.currentContainer.LastUpdatedByCd = containerUpdate.LastUpdatedByCd;

                    _context.Entry(result.currentContainer).State = EntityState.Modified;
                }
            }

            await SaveMstPermissionAsync(containerList, portScheduleId, gateOutPlanDate, userName);
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstContainer? currentContainer)> TryGetContainerAsync(MstContainer container)
        {
            var targetContainer = await _context.MstContainers.FindAsync(container.ContainerInfoId);
            return (targetContainer is not null, targetContainer);
        }

        private async ValueTask SaveMstPermissionAsync(List<MstContainer> containerListForUpdate, int portScheduleId, DateTime? gateOutPlanDate, string userName)
        {
            MstPermission? mstPermission = null;

            for (int i = 0; i < containerListForUpdate.Count(); i++)
            {
                var mstContainer = await FetchContainerInfoByContainerInfoIdAsync(containerListForUpdate[i].ContainerInfoId);

                foreach (var bl in mstContainer.Bls)
                {
                    mstPermission = await FetchPermissionInfoByBlIdAsync(bl.BlId);
                    
                    if (mstPermission is null)
                    {
                        mstPermission = new MstPermission();
                        mstPermission.PortScheduleId = portScheduleId;
                        mstPermission.ContainerInfoId = containerListForUpdate[i].ContainerInfoId;
                        mstPermission.ContainerNo = mstContainer.ContainerNo;
                        mstPermission.BlId = bl.BlId;
                        mstPermission.BlNo = bl.BlNo;
                        mstPermission.ImpOrExp = 1;
                        mstPermission.CreateDt = updateDt;
                        mstPermission.GateOutPlanDate = gateOutPlanDate;
                        mstPermission.DeleteFlg = 0;

                        _context.Entry(mstPermission).State = EntityState.Added;
                    }
                    else
                    {
                        mstPermission.GateOutPlanDate = gateOutPlanDate;
                        mstPermission.UpdateDt = updateDt;
                        mstPermission.LastUpdatedByCd = userName;
                        mstPermission.DeleteFlg = 0;

                        _context.Entry(mstPermission).State = EntityState.Modified;
                    }
                }
            }
        }

        private async ValueTask<MstContainer> FetchContainerInfoByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .SingleOrDefaultAsync(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<MstPermission?> FetchPermissionInfoByBlIdAsync(int blId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .SingleOrDefaultAsync(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.BlId == blId);
        }
    }
}
