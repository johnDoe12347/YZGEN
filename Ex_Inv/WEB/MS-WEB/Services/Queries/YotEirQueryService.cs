using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class YotEirQueryService : IYotEirQueryService
    {
        private readonly MSWeb01Context _context;

        public YotEirQueryService(MSWeb01Context context)
        {
            _context = context;
        }
        public async ValueTask<YotEir> FetchByEirNoAsync(string eirNo)
        {
            return await _context.YotEirs
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.EirNo == eirNo);
        }
    }
}
