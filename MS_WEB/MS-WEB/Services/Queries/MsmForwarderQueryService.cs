using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmForwarderQueryService : IMsmForwarderQueryService
    {
        private readonly AomiMsContext _context;

        public MsmForwarderQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmForwarder>> FetchAllAsync()
        {
            return await _context.MsmForwarders
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmForwarder>> FetchForPermissionContainerAsync(string operatorCd)
        {
            var forwarders = _context.MsmForwarders
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                forwarders = forwarders.Where(forwarder => forwarder.OperatorCd == operatorCd);

            return await forwarders.ToListAsync();
        }
    }
}
