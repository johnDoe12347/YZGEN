using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstEirQueryService : IMstEirQueryService
    {
        private readonly AomiMsContext _context;

        public MstEirQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MstEir>> FetchLatest10ByContainerNoAsync(string containerNo)
        {
            return await _context.MstEirs
                .AsNoTracking()
                .Where(mstEir => mstEir.IsDeleted == false
                       && mstEir.ContainerNo == containerNo)
                .OrderByDescending(mstEir => mstEir.Id)
                .Take(10)
                .ToListAsync();
        }

        public async ValueTask<List<MstEir>> FetchByContainerNoAndCreateDtAsync(string containerNo, DateTime? createDt)
        {
            return await _context.MstEirs
                .AsNoTracking()
                .Where(mstEir => mstEir.IsDeleted == false
                       && mstEir.ContainerNo == containerNo
                       && EF.Functions.DateDiffDay(mstEir.CreatedDt, createDt) == 0)
                .OrderByDescending(mstEir => mstEir.Id)
                .Take(10)
                .ToListAsync();
        }

        public async ValueTask<MstEir> FetchByEirIdAsync(int EirId)
        {
            return await _context.MstEirs
                .AsNoTracking()
                .SingleOrDefaultAsync(mstEir => mstEir.Id == EirId && mstEir.IsDeleted == false);
        }
    }
}
