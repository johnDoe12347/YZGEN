using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmOperatorQueryService : IMsmOperatorQueryService
    {
        private readonly AomiMsContext _context;

        public MsmOperatorQueryService(AomiMsContext context)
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

        public async ValueTask<List<MsmOperator>> FetchOperatorByOperatorCdAsync(string operatorCd)
        {
            var msmOperators = _context.MsmOperators
                .AsNoTracking()
                .Where(msmOperator =>
                    msmOperator.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                msmOperators = msmOperators.Where(msmOperator => msmOperator.OperatorCd == operatorCd);

            return await msmOperators.ToListAsync();
        }

        public async ValueTask<MsmOperator> FetchByOperatorCdAsync(string operatorCd)
        {
            var msmOperators = _context.MsmOperators
                .AsNoTracking()
                .Where(msmOperator => msmOperator.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                msmOperators = msmOperators.Where(msmOperator => msmOperator.OperatorCd == operatorCd);

            return await msmOperators.FirstOrDefaultAsync();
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