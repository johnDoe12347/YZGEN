using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmDrayQueryService : IMsmDrayQueryService
    {
        private readonly AomiMsContext _context;

        public MsmDrayQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmDray>> FetchAllAsync(string operatorCd)
        {
            var drayList = _context.MsmDrays
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                drayList = drayList.Where(mstBl => mstBl.OperatorCd == operatorCd);

            return await drayList.ToListAsync();
        }
    }
}
