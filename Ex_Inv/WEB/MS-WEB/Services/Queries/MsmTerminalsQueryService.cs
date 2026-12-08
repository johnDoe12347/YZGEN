using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmTerminalsQueryService : IMsmTerminalsQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmTerminalsQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmTerminal>> FetchAllAsync()
        {
            return await _context.MsmTerminals
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }
    }
}
