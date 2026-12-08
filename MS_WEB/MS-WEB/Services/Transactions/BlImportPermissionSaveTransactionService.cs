using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS008;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class BlImportPermissionSaveTransactionService : IBlImportPermissionSaveTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;
        private readonly IMstPermissionQueryService _mstPermissionQueryService;

        public BlImportPermissionSaveTransactionService(
            IDbContextFactory<AomiMsContext> factory,
            IMstPermissionQueryService mstPermissionQueryService)
        {
            _factory = factory;
            _mstPermissionQueryService = mstPermissionQueryService;
        }

        public async ValueTask ExecuteAsync(ImportPermittedBlContainer importPermitedBl)
        {
            _context = await _factory.CreateDbContextAsync();

            await SaveBlAsync(importPermitedBl);
            await SavePermissionAsync(importPermitedBl);

            await _context.SaveChangesAsync();
        }

        private async ValueTask SaveBlAsync(ImportPermittedBlContainer importPermitedBl)
        {
            var bl = importPermitedBl.ConvertToMstBl();
            var result = await TryGetBlAsync(bl);
            if (!result.sameDataExists || result.currentBl?.UpdateDt != bl.UpdateDt)
            {
                throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
            }

            UpdateBl(result.currentBl!, bl);
        }

        private async ValueTask<(bool sameDataExists, MstBl? currentBl)> TryGetBlAsync(MstBl bl)
        {
            var targetBl = await _context.MstBls
                .SingleOrDefaultAsync(currentBl => currentBl.BlId == bl.BlId);
            return (targetBl is not null, targetBl);
        }

        private void UpdateBl(MstBl targetBl, MstBl newBl)
        {
            targetBl.Quantity = newBl.Quantity;
            targetBl.PackageCd = newBl.PackageCd;
            targetBl.CargoWeight = newBl.CargoWeight;
            targetBl.Measurement = newBl.Measurement;
            targetBl.ForwarderCd = newBl.ForwarderCd;
            targetBl.ForwarderNm = newBl.ForwarderNm;
            targetBl.ForwarderAddress = newBl.ForwarderAddress;
            targetBl.Remarks = newBl.Remarks;
            targetBl.LastUpdatedByCd = newBl.LastUpdatedByCd;
            targetBl.UpdateDt = DateTime.Now;

            _context.Entry(targetBl).State = EntityState.Modified;
        }

        private async ValueTask SavePermissionAsync(ImportPermittedBlContainer importPermitedBl)
        {
            var permission = importPermitedBl.ConvertToMstPermission();

            var list = await _mstPermissionQueryService.FetchByBlIdAsync(importPermitedBl.BlId);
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
            targetPermission.GateOutWhetherFlg = newPermission.GateOutWhetherFlg;
            targetPermission.DoStateFlg = newPermission.DoStateFlg;
            targetPermission.DoId = newPermission.DoId;
            targetPermission.DorDate = newPermission.DorDate;
            targetPermission.DoSendTo = newPermission.DoSendTo;
            targetPermission.DoDate = newPermission.DoDate;
            targetPermission.DoPermitFlg = newPermission.DoPermitFlg;
            targetPermission.IcoltDiv = newPermission.IcoltDiv;
            targetPermission.IcoltPermissionNo = newPermission.IcoltPermissionNo;
            targetPermission.IcoltPermissionDate = newPermission.IcoltPermissionDate;
            targetPermission.IcoltPeriodFrom = newPermission.IcoltPeriodFrom;
            targetPermission.IcoltPeriodTo = newPermission.IcoltPeriodTo;
            //targetPermission.GateOutFeeStateFlg = newPermission.GateOutFeeStateFlg;
            //targetPermission.InspectionFeeStateFlg = newPermission.InspectionFeeStateFlg;
            targetPermission.LastUpdatedByCd = newPermission.LastUpdatedByCd;
            targetPermission.UpdateDt = DateTime.Now;

            _context.Entry(targetPermission).State = EntityState.Modified;
        }
    }
}
