using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmCustomsOfficeQueryService : IMsmCustomsOfficeQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmCustomsOfficeQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmCustomsOffice>> FetchAllAsync()
        {
            return await _context.MsmCustomsOffices
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }

    }
}
