using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.CommandServices
{
    public class PortSchedulesCommandService : IPortSchedulesCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public PortSchedulesCommandService(IDbContextFactory<MSWeb01Context> factory)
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
            // 以下に更新を許す項目を列挙する
            currentPortSchedule.DeleteFlg = editedPortSchedule.DeleteFlg;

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
