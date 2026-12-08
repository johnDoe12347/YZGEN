using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
namespace MS_WEB.Services.Commands
{
    public class MstPortscheduleCommandService : IMstPortscheduleCommandService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public MstPortscheduleCommandService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        private async ValueTask<(bool sameDataExists, MstPortschedule? currentPortSchedule)> TryGetPortScheduleAsync(MstPortschedule portSchedule)
        {
            var targetPortSchedule = await _context.MstPortschedules.FindAsync(portSchedule.PortScheduleId);
            return (targetPortSchedule is not null, targetPortSchedule);
        }

        public async ValueTask DeleteAsync(MstPortschedule portSchedule, String userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetPortScheduleAsync(portSchedule);
            if (result.sameDataExists)
            {
                MstPortschedule currentPortschedule = result.currentPortSchedule!;
                currentPortschedule.DeleteFlg = 1;
                currentPortschedule.UpdateDt = DateTime.Now;
                currentPortschedule.LastUpdatedByCd = userName;
                _context.Entry(currentPortschedule).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }

        public async ValueTask DeleteAsync(IEnumerable<MstPortschedule> portSchedules, String userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var targetPortscheduleIds = portSchedules.Select(p => p.PortScheduleId);
            var currentPortschedules = await _context.MstPortschedules
                    .Where(p => targetPortscheduleIds.Contains(p.PortScheduleId))
                    .ToListAsync();

            var now = DateTime.Now;
            foreach (var currentPortschedule in currentPortschedules)
            {
                currentPortschedule.DeleteFlg = 1;
                currentPortschedule.UpdateDt = now;
                currentPortschedule.LastUpdatedByCd = userName;
                _context.Entry(currentPortschedule).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveCooperativeShipOperationsAsync(List<MstPortschedule> portSchedules, string userName)
        {
            foreach (var portSchedule in portSchedules)
                await SaveCooperativeShipOperationAsync(portSchedule, userName);
        }

        private async ValueTask SaveCooperativeShipOperationAsync(MstPortschedule portSchedule, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetPortScheduleAsync(portSchedule);
            if (result.sameDataExists)
                await UpdateCooperativeShipOperationAsync(result.currentPortSchedule, portSchedule, userName);
            else
                await CreateCooperativeShipOperationAsync(portSchedule, userName);
        }


        private async ValueTask CreateCooperativeShipOperationAsync(MstPortschedule portSchedule, string userName)
        {
            portSchedule.DeleteFlg = 0;
            portSchedule.LastUpdatedByCd = userName;
            portSchedule.CreateDt = DateTime.Now;
            portSchedule.UpdateDt = DateTime.Now;

            _context.Entry(portSchedule).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateCooperativeShipOperationAsync(MstPortschedule currentPortSchedule, MstPortschedule editedPortSchedule, string userName)
        {
            currentPortSchedule.LastUpdatedByCd = userName;
            currentPortSchedule.ShippingCd = editedPortSchedule.ShippingCd;
            currentPortSchedule.LocalImpVoyageNo = editedPortSchedule.LocalImpVoyageNo;
            currentPortSchedule.LocalExpVoyageNo = editedPortSchedule.LocalExpVoyageNo;
            currentPortSchedule.UpdateDt = DateTime.Now;

            _context.Entry(currentPortSchedule).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask DeleteCooperativeShipOperationsAsync(List<MstPortschedule> portSchedules, String userName)
        {
            foreach (var portSchedule in portSchedules)
            {
                var result = await TryGetPortScheduleAsync(portSchedule);

                if (result.sameDataExists)
                    await DeleteCooperativeShipOperationAsync(result.currentPortSchedule, userName);
            } 
        }

        private async ValueTask DeleteCooperativeShipOperationAsync(MstPortschedule currentPortschedule, String userName)
        {
            currentPortschedule.LastUpdatedByCd = userName;
            currentPortschedule.DeleteFlg = 1;
            currentPortschedule.UpdateDt = DateTime.Now;

            _context.Entry(currentPortschedule).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
