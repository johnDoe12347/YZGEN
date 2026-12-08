using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmShippingLinesQueryService : IMsmShippingLinesQueryService
    {
        private readonly AomiMsContext _context;

        public MsmShippingLinesQueryService(AomiMsContext context)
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
