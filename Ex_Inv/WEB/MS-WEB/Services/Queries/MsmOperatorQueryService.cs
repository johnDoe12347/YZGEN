using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmOperatorQueryService : IMsmOperatorQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmOperatorQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmOperator>> FetchAllAsync()
        {
            return await _context.MsmOperators
                .AsNoTracking()
                .Where(msmOperator => msmOperator.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<MsmOperator> FetchByOperatorCdAsync(string operatorCd)
        {
            return await _context.MsmOperators
                .AsNoTracking()
                .SingleOrDefaultAsync(msmOperator =>
                    msmOperator.OperatorCd == operatorCd
                    && msmOperator.DeleteFlg == 0);
        }

        public async ValueTask<bool> HasSameOperatorAsync(string operatorCd)
        {
            return await _context.MsmOperators
                .AsNoTracking()
                .AnyAsync(msmOperator =>
                    msmOperator.OperatorCd == operatorCd
                    && msmOperator.DeleteFlg == 0);
        }
    }
}