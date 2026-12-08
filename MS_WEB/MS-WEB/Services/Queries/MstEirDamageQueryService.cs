using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstEirDamageQueryService: IMstEirDamageQueryService
    {
        private readonly AomiMsContext _context;

        public MstEirDamageQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MstEirDamage>> FetchByEirIdAsync(int eirId)
        {
            return await _context.MstEirDamages
                .AsNoTracking()
                .Where(mstEirDamage => mstEirDamage.IsDeleted == false
                       && mstEirDamage.EirId == eirId)
                .ToListAsync();
        }
    }
}
