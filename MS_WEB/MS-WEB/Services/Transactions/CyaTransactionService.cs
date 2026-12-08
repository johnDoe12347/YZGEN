using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CyaTransactionService : ICyaTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public CyaTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveCyaInformationAsync(MstNaccsCya naccsCya, MstContainer mstContainer)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await CreateCyaInfomationAsync(naccsCya);
                await CreateNaccsSendReqInformationAsync(naccsCya.OperatorCd, naccsCya.ReqId);
                await UpdateMstContainerInformationAsync(naccsCya, mstContainer);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateCyaInfomationAsync(MstNaccsCya naccsCya)
        {
            _context.MstNaccsCyas.Add(naccsCya);
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateNaccsSendReqInformationAsync(string operatorCd, int reqId)
        {
            var naccsSendReq = new MstNaccsSendReq()
            {
                ReqId = reqId,
                OperatorCd = operatorCd,
                NaccsCd = "CYA",
                StatFlg = 1,
                LastUpdatedByCd = "CYA_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.MstNaccsSendReqs.Add(naccsSendReq);
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsCya naccsCya, MstContainer mstContainer)
        {
            mstContainer.ReqId = naccsCya.ReqId;
            mstContainer.NaccsCd = naccsCya.NaccsCd;
            mstContainer.NaccsSendDt = naccsCya.NaccsSendDt;
            mstContainer.NaccsProcessFlg = 0;
            mstContainer.UpdateDt = DateTime.Now;

            _context.Entry(mstContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
