using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstPermissionsQueryService : IMstPermissionsQueryService
    {
        private readonly MSWeb01Context _context;

        public MstPermissionsQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<MstPermission?> FetchByIdAsync(int id)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .SingleOrDefaultAsync(x => x.BlId == id);
        }

        public async ValueTask<List<MstPermission>> FetchByPortScheduleIdAsync(int portScheduleId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .Where(x => x.PortScheduleId == portScheduleId)
                .ToListAsync();
        }
    }
}
