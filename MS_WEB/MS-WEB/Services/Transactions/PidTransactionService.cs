using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class PidTransactionService : IPidTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public PidTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SavePidInformationAsync(MstNaccsPid naccsPid, MstPortschedule portschedule)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.MstNaccsPids.Add(naccsPid);
                await _context.SaveChangesAsync();

                if (naccsPid.ReqId != 0)
                {
                    await CreateNaccsSendReqInformationAsync(naccsPid);
                    await UpdateMstPortscheduleInfoAsync(naccsPid, portschedule);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateNaccsSendReqInformationAsync(MstNaccsPid naccsPid)
        {
            var naccsSendReq = new MstNaccsSendReq()
            {
                ReqId = naccsPid.ReqId,
                OperatorCd = naccsPid.OperatorCd,
                NaccsCd = naccsPid.NaccsCd,
                StatFlg = 1,
                LastUpdatedByCd = "PID_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.MstNaccsSendReqs.Add(naccsSendReq);
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstPortscheduleInfoAsync(MstNaccsPid naccsPid, MstPortschedule mstPortschedule)
        {
            mstPortschedule.ReqId = naccsPid.ReqId;
            mstPortschedule.NaccsCd = naccsPid.NaccsCd;
            mstPortschedule.NaccsSendDt = naccsPid.NaccsSendDt;
            mstPortschedule.NaccsProcessFlg = 0;
            mstPortschedule.UpdateDt = DateTime.Now;

            _context.Entry(mstPortschedule).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
