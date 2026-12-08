using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmPortQueryService : IMsmPortQueryService
    {
        private readonly AomiMsContext _context;

        public MsmPortQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmPort>> FetchAllAsync()
        {
            return await _context.MsmPorts
                .AsNoTracking()
                .Where(msmPort => msmPort.DeleteFlg == 0)
                .OrderBy(msmPort => msmPort.PortCd)
                .ToListAsync();
        }

        public async ValueTask<bool> HasSamePortAsync(string portCd)
        {
            return await _context.MsmPorts
                .AsNoTracking()
                .AnyAsync(msmPort =>
                    msmPort.PortCd == portCd
                    && msmPort.DeleteFlg == 0);
        }

        public async ValueTask<List<MsmPort>> FetchByPortOfCallFlgAsync()
        {
            var portOfCallFlg = 1;

            return await _context.MsmPorts
                .AsNoTracking()
                .Where(msmPort =>
                    msmPort.DeleteFlg == 0
                    && msmPort.PortOfCallFlg == portOfCallFlg)
                .OrderBy(msmPort => msmPort.PortCd)
                .ToListAsync();
        }

        public async ValueTask<MsmPort?> FetchByUnLoCodeAsync(string unLoCode)
        {
            return await _context.MsmPorts
                .AsNoTracking()
                .FirstOrDefaultAsync(msmPort =>
                    msmPort.UnLocode == unLoCode 
                    && msmPort.DeleteFlg == 0);
        }
    }
}
