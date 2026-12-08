using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class Dcl02TransactionService : IDcl02TransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public Dcl02TransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveDcl02Async(MstNaccsDcl02 naccsDcl02, MstContainer mstContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Entry(naccsDcl02).State = EntityState.Added;
                await _context.SaveChangesAsync();

                if (naccsDcl02.ReqId != 0)
                {
                    await SaveMstNaccsSendReqAsync(naccsDcl02);
                    await UpdateMstContainerInformationAsync(naccsDcl02, mstContainer);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask SaveMstNaccsSendReqAsync(MstNaccsDcl02 naccsDcl02)
        {
            var naccsSendReq = new MstNaccsSendReq();

            naccsSendReq.ReqId = naccsDcl02.ReqId;
            naccsSendReq.OperatorCd = naccsDcl02.OperatorCd;
            naccsSendReq.NaccsCd = naccsDcl02.NaccsCd;
            naccsSendReq.StatFlg = 1;
            naccsSendReq.LastUpdatedByCd = "DCL02_UI";
            naccsSendReq.CreateDt = DateTime.Now;
            naccsSendReq.UpdateDt = DateTime.Now;

            _context.Entry(naccsSendReq).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsDcl02 naccsDcl02, MstContainer mstContainer)
        {
            mstContainer.ReqId = naccsDcl02.ReqId;
            mstContainer.NaccsCd = naccsDcl02.NaccsCd;
            mstContainer.NaccsSendDt = naccsDcl02.NaccsSendDt;
            mstContainer.NaccsProcessFlg = 0;
            mstContainer.UpdateDt = DateTime.Now;

            _context.Entry(mstContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
