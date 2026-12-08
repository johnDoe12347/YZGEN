using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class ToscstContainerLocationQueryService : IToscstContainerLocationQueryService
    {
        private readonly AOMILINKContext _context;

        public ToscstContainerLocationQueryService(AOMILINKContext context)
        {
            _context = context;
        }

        public async ValueTask<List<ToscstContainerLocation>> FetchByStorageStatusCd()
        {
            return await _context.ToscstContainerLocations
                .AsNoTracking()
                .Where(x => x.StoragestatusCd == 1)
                .ToListAsync();
        }
    }
}
