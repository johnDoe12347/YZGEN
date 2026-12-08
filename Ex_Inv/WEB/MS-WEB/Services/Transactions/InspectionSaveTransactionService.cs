using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class InspectionSaveTransactionService : IInspectionSaveTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public InspectionSaveTransactionService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MstInspection mstInspection, MstContainer mstContainer, MstPermission? mstPermission)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetInspectionAsync(mstInspection);

            if (result.sameDataExists)
                await UpdateAsync(result.currentInspection, mstInspection, mstContainer);
            else
                await CreateAsync(mstInspection);

            UpdateContainer(mstContainer, mstInspection);
            UpdatePermission(mstPermission, mstInspection);

            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateAsync(MstInspection mstInspection)
        {
            mstInspection.DeleteFlg = 0;
            mstInspection.CreateDt = DateTime.Now;

            _context.Entry(mstInspection).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MstInspection currentInspection, MstInspection mstInspection, MstContainer mstContainer)
        {
            currentInspection.PortScheduleId = mstContainer.PortScheduleId;
            currentInspection.ContainerInfoId = mstContainer.ContainerInfoId;
            currentInspection.OperatorCd = mstInspection.OperatorCd;
            currentInspection.OperatorNmJpn = mstInspection.OperatorNmJpn;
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
            currentInspection.InspectionCompletionDate = mstInspection.InspectionEndDt?.Date;
            currentInspection.InspectionEndDt = mstInspection.InspectionEndDt;
            currentInspection.SamplePermitNo = mstInspection.SamplePermitNo;
            currentInspection.ContinuationInspectionFlg = mstInspection.ContinuationInspectionFlg;
            currentInspection.Remarks = mstInspection.Remarks;
            //currentInspection.LastUpdatedByCd = mstInspection.LastUpdatedByCd;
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
            //mstContainer.LastUpdatedByCd = mstInspection.LastUpdatedByCd;
            mstContainer.UpdateDt = DateTime.Now;

            _context.Entry(mstContainer).State = EntityState.Modified;
        }

        private void UpdatePermission(MstPermission? mstPermission, MstInspection mstInspection)
        {
            if (mstPermission != null)
            {
                mstPermission.InspectionReturnStateFlg = mstInspection.WithoutReturnFlg == 1 ? 0 : 1;

                _context.Entry(mstPermission).State = EntityState.Modified;
            }
        }
    }
}
