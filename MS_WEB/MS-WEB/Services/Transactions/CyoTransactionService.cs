using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CyoTransactionService : ICyoTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public CyoTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveCyoAsync(MstNaccsCyo naccsCyo, MstContainer mstContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Entry(naccsCyo).State = EntityState.Added;
                await _context.SaveChangesAsync();

                if (naccsCyo.ReqId != 0)
                {
                    await SaveMstNaccsSendReqAsync(naccsCyo);
                    await UpdateMstContainerInformationAsync(naccsCyo, mstContainer);
                }

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask SaveMstNaccsSendReqAsync(MstNaccsCyo naccsCyo)
        {
            var naccsSendReq = new MstNaccsSendReq();

            naccsSendReq.ReqId = naccsCyo.ReqId;
            naccsSendReq.OperatorCd = naccsCyo.OperatorCd;
            naccsSendReq.NaccsCd = naccsCyo.NaccsCd;
            naccsSendReq.StatFlg = 1;
            naccsSendReq.LastUpdatedByCd = "CYO_UI";
            naccsSendReq.CreateDt = DateTime.Now;
            naccsSendReq.UpdateDt = DateTime.Now;

            _context.Entry(naccsSendReq).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsCyo naccsCyo, MstContainer mstContainer)
        {
            mstContainer.ReqId = naccsCyo.ReqId;
            mstContainer.NaccsCd = naccsCyo.NaccsCd;
            mstContainer.NaccsSendDt = naccsCyo.NaccsSendDt;
            mstContainer.NaccsProcessFlg = 0;
            mstContainer.UpdateDt = DateTime.Now;

            _context.Entry(mstContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
