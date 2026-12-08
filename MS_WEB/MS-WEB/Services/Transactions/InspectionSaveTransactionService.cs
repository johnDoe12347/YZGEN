using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class InspectionSaveTransactionService : IInspectionSaveTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public InspectionSaveTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MstInspection mstInspection, MstContainer mstContainer, List<MstPermission>? mstPermissions, bool isUpdate)
        {
            _context = await _factory.CreateDbContextAsync();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var result = await TryGetInspectionAsync(mstInspection);

                if (result.sameDataExists && mstInspection.ContinuationInspectionFlg.GetValueOrDefault() == 0)
                    await UpdateAsync(result.currentInspection, mstInspection, mstContainer);
                else if (result.sameDataExists && mstInspection.ContinuationInspectionFlg.GetValueOrDefault() == 1 && isUpdate)
                    await UpdateAsync(result.currentInspection, mstInspection, mstContainer);
                else
                    await CreateAsync(mstInspection);

                UpdateContainer(mstContainer, mstInspection);
                UpdatePermission(mstPermissions, mstInspection);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateAsync(MstInspection mstInspection)
        {
            mstInspection = new MstInspection()
            {
                PortScheduleId = mstInspection.PortScheduleId,
                ContainerInfoId = mstInspection.ContainerInfoId,
                OperatorCd = mstInspection.OperatorCd,
                OperatorNmJpn = mstInspection.OperatorNmJpn,
                ShippingCd = mstInspection.ShippingCd,
                ShippingNmJpn = mstInspection.ShippingNmJpn,
                VesselCd = mstInspection.VesselCd,
                VesselNmJpn = mstInspection.VesselNmJpn,
                ImpOrExp = mstInspection.ImpOrExp,
                VoyageNo = mstInspection.VoyageNo,
                InspectionCd = mstInspection.InspectionCd,
                InspectionNm = mstInspection.InspectionNm,
                InspectionContentsDiv = mstInspection.InspectionContentsDiv,
                WithoutReturnFlg = mstInspection.WithoutReturnFlg,
                InspectionCompletionDate = mstInspection.InspectionCompletionDate,
                InspectionDate = mstInspection.InspectionDate,
                InspectionStartDt = mstInspection.InspectionStartDt,
                InspectionCompletionFlg = mstInspection.InspectionCompletionFlg,
                InspectionEndDt = mstInspection.InspectionEndDt,
                TakeOutStartDate = mstInspection.TakeOutStartDate,
                TakeOutEndDate = mstInspection.TakeOutEndDate,
                SamplePermitNo = mstInspection.SamplePermitNo,
                ContinuationInspectionFlg = mstInspection.ContinuationInspectionFlg,
                Remarks = mstInspection.Remarks,
                DeleteFlg = 0,
                LastUpdatedByCd = mstInspection.LastUpdatedByCd,
                CreateDt = DateTime.Now,
                NaccsProcessFlg = mstInspection.NaccsProcessFlg,
                NaccsCd = mstInspection.NaccsCd
            };

            _context.Entry(mstInspection).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MstInspection currentInspection, MstInspection mstInspection, MstContainer mstContainer)
        {
            currentInspection.PortScheduleId = mstContainer.PortScheduleId;
            currentInspection.ContainerInfoId = mstContainer.ContainerInfoId;
            currentInspection.ShippingCd = mstContainer.ShippingCd;
            currentInspection.ShippingNmJpn = mstContainer.ShippingNmJpn;
            currentInspection.VesselCd = mstContainer.VesselCd;
            currentInspection.VesselNmJpn = mstContainer.VesselNmJpn;
            currentInspection.ImpOrExp = mstContainer.ImpOrExp;
            currentInspection.VoyageNo = mstContainer.VoyageNo;
            currentInspection.InspectionCd = mstInspection.InspectionCd;
            currentInspection.InspectionNm = mstInspection.InspectionNm;
            currentInspection.InspectionContentsDiv = mstInspection.InspectionContentsDiv;
            currentInspection.WithoutReturnFlg = mstInspection.WithoutReturnFlg;
            currentInspection.InspectionCompletionFlg = mstInspection.InspectionCompletionFlg;
            currentInspection.InspectionDate = mstInspection.InspectionDate;
            currentInspection.InspectionStartDt = mstInspection.InspectionStartDt;
            currentInspection.InspectionCompletionDate = mstInspection.InspectionCompletionDate;
            currentInspection.TakeOutStartDate = mstInspection.TakeOutStartDate;
            currentInspection.TakeOutEndDate = mstInspection.TakeOutEndDate;
            currentInspection.InspectionEndDt = mstInspection.InspectionEndDt;
            currentInspection.SamplePermitNo = mstInspection.SamplePermitNo;
            currentInspection.ContinuationInspectionFlg = mstInspection.ContinuationInspectionFlg;
            currentInspection.WithoutReturnFlg = mstInspection.WithoutReturnFlg;
            currentInspection.Remarks = mstInspection.Remarks;
            currentInspection.LastUpdatedByCd = mstInspection.LastUpdatedByCd;
            currentInspection.UpdateDt = DateTime.Now;

            _context.Entry(currentInspection).State = EntityState.Modified;
        }

        private async ValueTask<(bool sameDataExists, MstInspection? currentInspection)> TryGetInspectionAsync(MstInspection mstInspection)
        {
            var targetInspection = await _context.MstInspections.FindAsync(mstInspection.InspectionId);

            return (targetInspection is not null, targetInspection);
        }

        private void UpdateContainer(MstContainer mstContainer, MstInspection mstInspection)
        {
            mstContainer.InspectionId = mstInspection.InspectionId;
            mstContainer.Reseal1 = mstContainer.Reseal1;
            mstContainer.Reseal2 = mstContainer.Reseal2;
            mstContainer.Reseal3 = mstContainer.Reseal3;
            mstContainer.Reseal4 = mstContainer.Reseal4;
            mstContainer.Reseal5 = mstContainer.Reseal5;
            mstContainer.Reseal6 = mstContainer.Reseal6;
            mstContainer.LastUpdatedByCd = mstInspection.LastUpdatedByCd;
            mstContainer.UpdateDt = DateTime.Now;

            _context.Entry(mstContainer).State = EntityState.Modified;
        }

        private void UpdatePermission(List<MstPermission>? mstPermissions, MstInspection mstInspection)
        {
            if (mstPermissions.Any())
            {
                foreach (var mstPermission in mstPermissions)
                {
                    mstPermission.InspectionReturnStateFlg = mstInspection.WithoutReturnFlg == 1 ? 0 : 1;
                    _context.Entry(mstPermission).State = EntityState.Modified;
                }
            }
        }

        public async ValueTask UpdateMstContainerAsync(MstContainer selectedContainer, MstContainer container)
        {
            _context = await _factory.CreateDbContextAsync();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                selectedContainer.Reseal1 = container.Reseal1;
                selectedContainer.Reseal2 = container.Reseal2;
                selectedContainer.Reseal3 = container.Reseal3;
                selectedContainer.Reseal4 = container.Reseal4;
                selectedContainer.Reseal5 = container.Reseal5;
                selectedContainer.Reseal6 = container.Reseal6;
                selectedContainer.LastUpdatedByCd = container.LastUpdatedByCd;
                selectedContainer.UpdateDt = DateTime.Now;
                _context.Entry(selectedContainer).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
