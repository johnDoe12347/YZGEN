using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CclTransactionService : ICclTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public CclTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveCclAsync(MstNaccsCcl naccsCcl, MstPortschedule selectedPortschedule)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Entry(naccsCcl).State = EntityState.Added;
                await _context.SaveChangesAsync();

                if (naccsCcl.ReqId != 0)
                {
                    await SaveMstNaccsSendReqAsync(naccsCcl);
                    await UpdateMstPortscheduleInfoAsync(naccsCcl, selectedPortschedule);
                }

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask SaveMstNaccsSendReqAsync(MstNaccsCcl naccsCcl)
        {
            var naccsSendReq = new MstNaccsSendReq()
            {
                ReqId = naccsCcl.ReqId,
                OperatorCd = naccsCcl.OperatorCd,
                NaccsCd = naccsCcl.NaccsCd,
                StatFlg = 1,
                LastUpdatedByCd = "CCL_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.MstNaccsSendReqs.Add(naccsSendReq);
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstPortscheduleInfoAsync(MstNaccsCcl naccsCcl, MstPortschedule selectedPortschedule)
        {
            selectedPortschedule.NaccsCd = naccsCcl.NaccsCd;
            selectedPortschedule.ReqId = naccsCcl.ReqId;
            selectedPortschedule.NaccsSendDt = naccsCcl.NaccsSendDt;
            selectedPortschedule.NaccsProcessFlg = 0;
            selectedPortschedule.UpdateDt = DateTime.Now;

            _context.Entry(selectedPortschedule).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
