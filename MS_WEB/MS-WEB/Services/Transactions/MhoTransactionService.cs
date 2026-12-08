using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class MhoTransactionService : IMhoTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public MhoTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveMhoInformationAsync(MstNaccsMho naccsMho, MstInspection inspection)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Entry(naccsMho).State = EntityState.Added;
                await _context.SaveChangesAsync();

                if (naccsMho.ReqId != 0)
                {
                    await CreateNaccsSendReqInformationAsync(naccsMho);
                    await CreateMstInspectionInformationAsync(inspection);
                }

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateNaccsSendReqInformationAsync(MstNaccsMho naccsMho)
        {
            var naccsSendReq = new MstNaccsSendReq()
            {
                ReqId = naccsMho.ReqId,
                OperatorCd = naccsMho.OperatorCd,
                NaccsCd = naccsMho.NaccsCd,
                StatFlg = 1,
                LastUpdatedByCd = "MHO_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
                DeleteFlg = 0
            };

            _context.Entry(naccsSendReq).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateMstInspectionInformationAsync(MstInspection inspection)
        {
            var result = await TryGetInspectionAsync(inspection);
            if (result.sameDataExists)
                await UpdateInspectionAsync(result.currentInspection, inspection);
            else
                await CreateInspectionAsync(inspection);
        }

        private async ValueTask UpdateInspectionAsync(MstInspection? currentInspection, MstInspection inspection)
        {
            currentInspection.ContainerInfoId = inspection.ContainerInfoId;
            currentInspection.SamplePermitNo = inspection.SamplePermitNo;
            currentInspection.TakeOutStartDate = inspection.TakeOutStartDate;
            currentInspection.TakeOutEndDate = inspection.TakeOutEndDate;
            currentInspection.InspectionCompletionDate = inspection.InspectionCompletionDate;
            currentInspection.InspectionEndDt = inspection.InspectionEndDt;
            currentInspection.InspectionDate = inspection.InspectionDate;
            currentInspection.UpdateDt = DateTime.Now;
            currentInspection.LastUpdatedByCd = inspection.LastUpdatedByCd;

            _context.Entry(currentInspection).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateInspectionAsync(MstInspection inspection)
        {
            _context.Entry(inspection).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstInspection? currentInspection)> TryGetInspectionAsync(MstInspection mstInspection)
        {
            var targetInspection = await _context.MstInspections.FindAsync(mstInspection.InspectionId);

            return (targetInspection is not null, targetInspection);
        }
    }
}
