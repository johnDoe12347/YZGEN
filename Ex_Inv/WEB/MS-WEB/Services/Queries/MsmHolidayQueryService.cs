using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmHolidayQueryService : IMsmHolidayQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmHolidayQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmHoliday>> FetchAllAsync()
        {
            return await _context.MsmHolidays
                .AsNoTracking()
                .ToListAsync();
        }

        public async ValueTask<List<MsmHoliday>> FetchByWorkingDateGateIn(DateTime workingDateGateIn)
        {
            return await _context.MsmHolidays
                .AsNoTracking()
                .Where(x => x.Date >= workingDateGateIn)
                .ToListAsync();
        }

        public async ValueTask<bool> FetchByEta(DateTime eta)
        {
            return await _context.MsmHolidays
                .AsNoTracking()
                .AnyAsync(x => x.Date == eta);
        }

        public async ValueTask<bool> FetchByDsListDate(DateTime dsListDate)
        {
            return await _context.MsmHolidays
               .AsNoTracking()
               .AnyAsync(x => x.Date == dsListDate);
        }
    }
}
