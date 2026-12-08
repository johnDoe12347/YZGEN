using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmHolidayQueryService : IMsmHolidayQueryService
    {
        private readonly AomiMsContext _context;

        public MsmHolidayQueryService(AomiMsContext context)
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

        public async ValueTask<List<MsmHoliday>> FetchLast14Days(DateTime systemDate)
        {
            return await _context.MsmHolidays
                .AsNoTracking()
                .Where(x => x.Date <= systemDate)
                .ToListAsync();
        }
    }
}
