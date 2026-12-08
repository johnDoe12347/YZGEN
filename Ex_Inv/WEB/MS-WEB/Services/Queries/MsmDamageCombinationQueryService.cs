using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmDamageCombinationQueryService : IMsmDamageCombinationQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmDamageCombinationQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmDamageCombination>> FetchAllAsync()
        {
            return await _context.MsmDamageCombinations
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<bool> HasSameDamageCombinationAsync(string damagePointCd, string damagePartsCd, string damageContentsCd)
        {
            return await _context.MsmDamageCombinations
                .AsNoTracking()
                .AnyAsync(x =>
                    x.DamagePointCd == damagePointCd
                    && x.DamagePartsCd == damagePartsCd
                    && x.DamageContentsCd == damageContentsCd
                    && x.DeleteFlg == 0);
        }

        public async ValueTask<bool> HasSameDamageCombinationAsync(string damagePointCd, string damagePartsCd, string damageContentsCd, DateTime? updateDt)
        {
            return await _context.MsmDamageCombinations
                .AsNoTracking()
                .AnyAsync(x =>
                    x.DamagePointCd == damagePointCd
                    && x.DamagePartsCd == damagePartsCd
                    && x.DamageContentsCd == damageContentsCd
                    && x.DeleteFlg == 0
                    && x.UpdateDt == updateDt);
        }
    }
}
