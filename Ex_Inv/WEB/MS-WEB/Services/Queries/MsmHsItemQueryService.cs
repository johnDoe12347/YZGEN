using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmHsItemQueryService : IMsmHsItemQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmHsItemQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmHsItem>> FetchAllAsync()
        {
            return await _context.MsmHsItems
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<MsmHsItem> FetchByHsCdAsync(string hsCd)
        {
            return await _context.MsmHsItems
                .AsNoTracking()
                .Where(x => x.HsCd == hsCd)
                .Where(x => x.DeleteFlg == 0)
                .SingleOrDefaultAsync();
        }

        public async ValueTask<bool> HasSameHsItemAsync(string hsCd)
        {
            return await _context.MsmHsItems
                .AsNoTracking()
                .AnyAsync(msmHsItems =>
                    msmHsItems.DeleteFlg == 0
                    && msmHsItems.HsCd == hsCd);
        }
    }
}
