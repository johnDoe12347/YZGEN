using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstPortScheduleGantoryCraneQueryService : IMstPortScheduleGantoryCraneQueryService
    {
        private readonly AomiMsContext _context;

        public MstPortScheduleGantoryCraneQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MstPortScheduleGantoryCrane>> FetchByPortScheduleIdAsync(int portScheduleId)
        {
            return await _context.MstPortScheduleGantoryCranes
                .AsNoTracking()
                .Where(x => x.MstPortscheduleId == portScheduleId).ToListAsync();
        }
    }
}
