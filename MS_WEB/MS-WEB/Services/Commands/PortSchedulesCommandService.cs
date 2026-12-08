using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.CommandServices
{
    public class PortSchedulesCommandService : IPortSchedulesCommandService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public PortSchedulesCommandService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MstPortschedule portschedule)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetPortScheduleAsync(portschedule);
            if (result.sameDataExists)
                await UpdateAsync(result.currentPortSchedule, portschedule);
            else
                await CreateAsync(portschedule);
        }

        public async ValueTask DeleteAsync(MstPortschedule portschedule)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetPortScheduleAsync(portschedule);
            if (!result.sameDataExists)
                return;

            var deletedPortSchedule = result.currentPortSchedule;
            deletedPortSchedule.DeleteFlg = 1;
            _context.Entry(deletedPortSchedule).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateAsync(MstPortschedule portschedule)
        {
            _context.Entry(portschedule).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MstPortschedule currentPortSchedule, MstPortschedule editedPortSchedule)
        {
            currentPortSchedule.Eta = editedPortSchedule.Eta;
            currentPortSchedule.Etb = editedPortSchedule.Etb;
            currentPortSchedule.WorkStartDt = editedPortSchedule.WorkStartDt;
            currentPortSchedule.WorkEndDt = editedPortSchedule.WorkEndDt;
            currentPortSchedule.Etd = editedPortSchedule.Etd;
            currentPortSchedule.EstimatedTimeOfUnberthing = editedPortSchedule.EstimatedTimeOfUnberthing;
            currentPortSchedule.BitNo = editedPortSchedule.BitNo;
            currentPortSchedule.StartBit = editedPortSchedule.StartBit;
            currentPortSchedule.EndBit = editedPortSchedule.EndBit;
            currentPortSchedule.BridgeBitMovingDirectionBit = editedPortSchedule.BridgeBitMovingDirectionBit;
            currentPortSchedule.BridgeBitMovingDistance = editedPortSchedule.BridgeBitMovingDistance;
            currentPortSchedule.UpdateDt = DateTime.Now;

            _context.Entry(currentPortSchedule).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstPortschedule? currentPortSchedule)> TryGetPortScheduleAsync(MstPortschedule portschedule)
        {
            var targetPortSchedule = await _context.MstPortschedules.FindAsync(portschedule.PortScheduleId);
            return (targetPortSchedule is not null, targetPortSchedule);
        }

    }
}
