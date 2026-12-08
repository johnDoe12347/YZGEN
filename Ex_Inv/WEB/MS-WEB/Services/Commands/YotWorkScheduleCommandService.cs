using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.CommandServices;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class YotWorkScheduleCommandService : IYotWorkScheduleCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public YotWorkScheduleCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask<bool> PlanningToWorkAsync(string userName, int workScheduleId)
        {
            _context = await _factory.CreateDbContextAsync();

            var ws =  await _context.YotWorkSchedules
                .Where(c => c.DeleteFlg == 0)
                .Where(c => c.WorkScheduleId == workScheduleId)
                .SingleOrDefaultAsync();

            if (ws == null) { return false; }

            ws.WorkStateCd = "0";
            ws.WorkStartDt = null;
            ws.WorkEndDt = null;
            ws.DeleteFlg = 0;
            ws.LastUpdatedByCd = userName;
            ws.UpdateDt = DateTime.Now;


            _context.Entry(ws).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async ValueTask<bool> WaitingForWorkAsync(string userName, int workScheduleId)
        {
            _context = await _factory.CreateDbContextAsync();

            var ws = await _context.YotWorkSchedules
                .Where(c => c.DeleteFlg == 0)
                .Where(c => c.WorkScheduleId == workScheduleId)
                .SingleOrDefaultAsync();

            if (ws == null) { return false; }

            ws.WorkStateCd = "1";
            ws.WorkStartDt = null;
            ws.WorkEndDt = null;
            ws.DeleteFlg = 0;
            ws.LastUpdatedByCd = userName;
            ws.UpdateDt = DateTime.Now;


            _context.Entry(ws).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async ValueTask<bool> WorkingAsync(string userName, int workScheduleId)
        {
            _context = await _factory.CreateDbContextAsync();

            var ws = await _context.YotWorkSchedules
                .Where(c => c.DeleteFlg == 0)
                .Where(c => c.WorkScheduleId == workScheduleId)
                .SingleOrDefaultAsync();

            if (ws == null) { return false; }

            ws.WorkStateCd = "2";
            ws.WorkStartDt = DateTime.Now;
            ws.WorkEndDt = null;
            ws.DeleteFlg = 0;
            ws.LastUpdatedByCd = userName;
            ws.UpdateDt = DateTime.Now;


            _context.Entry(ws).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
