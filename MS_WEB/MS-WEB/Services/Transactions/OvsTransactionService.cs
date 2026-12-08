using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class OvsTransactionService : IOvsTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public OvsTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveOvsAsync(MstNaccsOv naccsOvs, MstPortschedule mstPortschedule)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Entry(naccsOvs).State = EntityState.Added;
                await _context.SaveChangesAsync();

                if (naccsOvs.ReqId != 0)
                {
                    await SaveMstNaccsSendReqAsync(naccsOvs);
                    await UpdateMstPortscheduleInfoAsync(naccsOvs, mstPortschedule);
                }

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask SaveMstNaccsSendReqAsync(MstNaccsOv naccsOvs)
        {
            var naccsSendReq = new MstNaccsSendReq()
            {
                ReqId = naccsOvs.ReqId,
                OperatorCd = naccsOvs.OperatorCd,
                NaccsCd = naccsOvs.NaccsCd,
                StatFlg = 1,
                LastUpdatedByCd = "OVS_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.Entry(naccsSendReq).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstPortscheduleInfoAsync(MstNaccsOv naccsOvs, MstPortschedule mstPortschedule)
        {
            mstPortschedule.ReqId = naccsOvs.ReqId;
            mstPortschedule.NaccsCd = naccsOvs.NaccsCd;
            mstPortschedule.NaccsSendDt = naccsOvs.NaccsSendDt;
            mstPortschedule.NaccsProcessFlg = 0;
            mstPortschedule.UpdateDt = DateTime.Now;

            _context.Entry(mstPortschedule).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
