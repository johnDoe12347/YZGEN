using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstInspectionsQueryService : IMstInspectionsQueryService
    {
        private readonly MSWeb01Context _context;

        public MstInspectionsQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<MstInspection?> FetchByIdAsync(int id)
        {
            return await _context.MstInspections
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .SingleOrDefaultAsync(x => x.InspectionId == id);
        }

        public async ValueTask<List<MstInspection>> FetchByPortScheduleIdAsync(int portScheduleId)
        {
            return await _context.MstInspections
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .Where(x => x.PortScheduleId == portScheduleId)
                .ToListAsync();
        }
    }
}
