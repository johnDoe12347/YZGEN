using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmPrintersQueryService : IMsmPrintersQueryService
    {
        private readonly AomiMsContext _context;

        public MsmPrintersQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<MsmPrinter> FetchByPrinterNoAsync(string printerNo)
        {
            return await _context.MsmPrinters
                .AsNoTracking()
                .Where(x => x.PrinterNo == printerNo
                    && x.IsDeleted == false)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<List<MsmPrinter>> FetchAllAsync()
        {
            return await _context.MsmPrinters
                .AsNoTracking()
                .Where(msmPrinter => msmPrinter.IsDeleted == false)
                .ToListAsync();
        }
    }
}
