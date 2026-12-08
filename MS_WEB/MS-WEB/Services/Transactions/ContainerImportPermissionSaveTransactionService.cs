using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS008;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class ContainerImportPermissionSaveTransactionService : IContainerImportPermissionSaveTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;
        private readonly IMstPermissionQueryService _mstPermissionQueryService;

        public ContainerImportPermissionSaveTransactionService(
            IDbContextFactory<AomiMsContext> factory,
            IMstPermissionQueryService mstPermissionQueryService)
        {
            _factory = factory;
            _mstPermissionQueryService = mstPermissionQueryService;
        }

        public async ValueTask ExecuteAsync(ImportPermittedBlContainer importPermitedContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            await SaveContainerAsync(importPermitedContainer);
            await SavePermissionAsync(importPermitedContainer);

            await _context.SaveChangesAsync();
        }

        private async ValueTask SaveContainerAsync(ImportPermittedBlContainer importPermitedContainer)
        {
            var container = importPermitedContainer.ConvertToMstContainer();
            var result = await TryGetContainerAsync(container);
            if (!result.sameDataExists || result.currentContainer?.UpdateDt != container.UpdateDt)
            {
                throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
            }

            UpdateContainer(result.currentContainer!, container);
        }

        private async ValueTask<(bool sameDataExists, MstContainer? currentContainer)> TryGetContainerAsync(MstContainer container)
        {
            var targetContainer = await _context.MstContainers.FindAsync(container.ContainerInfoId);
            return (targetContainer is not null, targetContainer);
        }

        private void UpdateContainer(MstContainer targetContainer, MstContainer newContainer)
        {
            targetContainer.DeliveryNo = newContainer.DeliveryNo;
            targetContainer.ExtendedDemurrageFreeTimeEndDate = newContainer.ExtendedDemurrageFreeTimeEndDate;
            targetContainer.PlaceOfArrivalCd = newContainer.PlaceOfArrivalCd;
            targetContainer.PlaceOfArrivalNm = newContainer.PlaceOfArrivalNm;
            targetContainer.ReturnPlaceCd = newContainer.ReturnPlaceCd;
            targetContainer.ReturnPreplace = newContainer.ReturnPreplace;
            targetContainer.Remarks = newContainer.Remarks;
            targetContainer.LastUpdatedByCd = newContainer.LastUpdatedByCd;
            targetContainer.UpdateDt = DateTime.Now;

            _context.Entry(targetContainer).State = EntityState.Modified;
        }

        private async ValueTask SavePermissionAsync(ImportPermittedBlContainer importPermitedContainer)
        {
            var permission = importPermitedContainer.ConvertToMstPermission();

            var list = await _mstPermissionQueryService.FetchByContainersInfoIdAsync(importPermitedContainer.ContainerInfoId);
            if (!list.Any(p => p.PermitId == permission.PermitId && p.UpdateDt == permission.UpdateDt))
            {
                throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
            }

            foreach (var item in list)
            {
                UpdatePermission(item, permission);
            }
        }

        private void UpdatePermission(MstPermission targetPermission, MstPermission newPermission)
        {
            targetPermission.GateOutForbidFlg = newPermission.GateOutForbidFlg;
            targetPermission.GateOutWhetherFlg = newPermission.GateOutWhetherFlg;
            targetPermission.DemurrageFrom = newPermission.DemurrageFrom;
            targetPermission.DemurrageTo = newPermission.DemurrageTo;
            targetPermission.DemurrageDt = newPermission.DemurrageDt;
            targetPermission.DemurrageRecycleFlg = newPermission.DemurrageRecycleFlg;
            targetPermission.LastUpdatedByCd = newPermission.LastUpdatedByCd;
            targetPermission.UpdateDt = DateTime.Now;

            _context.Entry(targetPermission).State = EntityState.Modified;
        }
    }
}
