using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmShippingLinesQueryService : IMsmShippingLinesQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmShippingLinesQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmShippingLine>> FetchAllAsync()
        {
            return await _context.MsmShippingLines
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }
    }
}
