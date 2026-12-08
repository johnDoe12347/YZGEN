using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CcxTransactionService : ICcxTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public CcxTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveCcxInformationAsync(MstNaccsCcx naccsCcx, MstContainer mstContainer)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Entry(naccsCcx).State = EntityState.Added;
                await _context.SaveChangesAsync();

                if (naccsCcx.ReqId != 0)
                {
                    await CreateNaccsSendReqInformationAsync(naccsCcx);
                    await UpdateMstContainerInformationAsync(naccsCcx, mstContainer);
                }

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateNaccsSendReqInformationAsync(MstNaccsCcx naccsCcx)
        {
            var naccsSendReq = new MstNaccsSendReq()
            {
                ReqId = naccsCcx.ReqId,
                OperatorCd = naccsCcx.OperatorCd,
                NaccsCd = naccsCcx.NaccsCd,
                StatFlg = 1,
                LastUpdatedByCd = "CCX_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.Entry(naccsSendReq).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsCcx naccsCcx, MstContainer mstContainer)
        {
            mstContainer.ReqId = naccsCcx.ReqId;
            mstContainer.NaccsCd = naccsCcx.NaccsCd;
            mstContainer.NaccsSendDt = naccsCcx.NaccsSendDt;
            mstContainer.NaccsProcessFlg = 0;
            mstContainer.UpdateDt = DateTime.Now;

            _context.Entry(mstContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
