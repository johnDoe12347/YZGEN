using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class ImiTransactionService : IImiTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public ImiTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveImiInformationAsync(MstNaccsImi naccsImi, int portScheduleId)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.MstNaccsImis.Add(naccsImi);
                await _context.SaveChangesAsync();

                if (naccsImi.ReqId != 0)
                {
                    await CreateNaccsSendReqInformationAsync(naccsImi);
                    await UpdateMstPortscheduleInfoAsync(naccsImi, portScheduleId);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateNaccsSendReqInformationAsync(MstNaccsImi naccsImi)
        {
            var naccsSendReq = new MstNaccsSendReq()
            {
                ReqId = naccsImi.ReqId,
                OperatorCd = naccsImi.OperatorCd,
                NaccsCd = naccsImi.NaccsCd,
                StatFlg = 1,
                LastUpdatedByCd = "IMI_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.MstNaccsSendReqs.Add(naccsSendReq);
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstPortscheduleInfoAsync(MstNaccsImi naccsImi, int portScheduleId)
        {
            var result = await TryGetPortScheduleAsync(portScheduleId);
            if (result.sameDataExists)
                await UpdateAsync(result.currentPortSchedule, naccsImi);
        }

        private async ValueTask UpdateAsync(MstPortschedule? currentPortSchedule, MstNaccsImi naccsImi)
        {
            currentPortSchedule.NaccsCd = naccsImi.NaccsCd;
            currentPortSchedule.ReqId = naccsImi.ReqId;
            currentPortSchedule.NaccsSendDt = naccsImi.NaccsSendDt;
            currentPortSchedule.NaccsProcessFlg = 0;
            currentPortSchedule.UpdateDt = DateTime.Now;

            _context.Entry(currentPortSchedule).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstPortschedule? currentPortSchedule)> TryGetPortScheduleAsync(int portScheduleId)
        {
            var targetPortSchedule = await _context.MstPortschedules.FindAsync(portScheduleId);
            return (targetPortSchedule is not null, targetPortSchedule);
        }
    }
}
