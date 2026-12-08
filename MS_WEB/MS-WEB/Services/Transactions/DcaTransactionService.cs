using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class DcaTransactionService : IDcaTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public DcaTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveDcaInformationAsync(MstNaccsDca naccsDca, IEnumerable<MstPortschedule> mstPortscheduleList)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.MstNaccsDcas.Add(naccsDca);
                await _context.SaveChangesAsync();

                if (naccsDca.ReqId != 0)
                {
                    await CreateNaccsSendReqInformationAsync(naccsDca);
                    await UpdateMstPortscheduleInfoAsync(naccsDca, mstPortscheduleList);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateNaccsSendReqInformationAsync(MstNaccsDca naccsDca)
        {
            var naccsSendReq = new MstNaccsSendReq()
            {
                ReqId = naccsDca.ReqId,
                OperatorCd = naccsDca.OperatorCd,
                NaccsCd = naccsDca.NaccsCd,
                StatFlg = 1,
                LastUpdatedByCd = "DCA_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.MstNaccsSendReqs.Add(naccsSendReq);
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstPortscheduleInfoAsync(MstNaccsDca naccsDca, IEnumerable<MstPortschedule> mstPortscheduleList)
        {
            foreach (var mstPortschedule in mstPortscheduleList)
            {
                mstPortschedule.ReqId = naccsDca.ReqId;
                mstPortschedule.NaccsCd = naccsDca.NaccsCd;
                mstPortschedule.NaccsSendDt = naccsDca.NaccsSendDt;
                mstPortschedule.NaccsProcessFlg = 0;
                mstPortschedule.UpdateDt = DateTime.Now;

                _context.Entry(mstPortschedule).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }
    }
}
