using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.QueryServices
{
    public class PortSchedulesQueryService : IPortSchedulesQueryService
    {
        private readonly MSWeb01Context _context;

        public PortSchedulesQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<MstPortschedule?> FetchByIdAsync(int id)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(schedule => schedule.DeleteFlg.HasValue && schedule.DeleteFlg.Value == 0)
                .SingleOrDefaultAsync(x => x.PortScheduleId == id);
        }

        public async ValueTask<List<MstPortschedule>> FetchByEtaAsync(DateTime requestDate)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(schedule => schedule.DeleteFlg.HasValue && schedule.DeleteFlg.Value == 0)
                .Where(schedule => requestDate.Date <= schedule.Eta && schedule.Eta < requestDate.Date.AddDays(1))
                .ToListAsync();
        }

    }
}
