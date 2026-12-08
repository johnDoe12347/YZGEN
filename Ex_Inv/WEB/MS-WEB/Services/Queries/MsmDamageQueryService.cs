using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmDamageQueryService : IMsmDamageQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmDamageQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmDamage>> FetchPartsAsync()
        {
            var damagePartsContentsDiv = 1;

            return await _context.MsmDamages
                .AsNoTracking()
                .Where(msmDamage =>
                    msmDamage.DamagePartsContentsDiv == damagePartsContentsDiv
                    && msmDamage.DeleteFlg == 0)
                .OrderBy(MsmDamage => MsmDamage.DamagePartsContentsCd)
                .ToListAsync();
        }

        public async ValueTask<List<MsmDamage>> FetchContentsAsync()
        {
            var damageContentsContentsDiv = 2;

            return await _context.MsmDamages
                .AsNoTracking()
                .Where(msmDamage =>
                    msmDamage.DamagePartsContentsDiv == damageContentsContentsDiv
                    && msmDamage.DeleteFlg == 0)
                .OrderBy(MsmDamage => MsmDamage.DamagePartsContentsCd)
                .ToListAsync();
        }
        
        public async ValueTask<List<MsmDamage>> FetchDamagePartsAsync()
        {
            var damagePartsDiv = 1;

            return await _context.MsmDamages
                .AsNoTracking()
                .Where(x =>
                    x.DamagePartsContentsDiv == damagePartsDiv
                    && x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmDamage>> FetchDamageContentsAsync()
        {
            var damageContentsDiv = 2;

            return await _context.MsmDamages
                .AsNoTracking()
                .Where(x =>
                    x.DamagePartsContentsDiv == damageContentsDiv
                    && x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<bool> HasSameDamagePartsAsync(string damagePartsContentsCd)
        {
            var damagePartsDiv = 1;

            return await _context.MsmDamages
                .AsNoTracking()
                .AnyAsync(x =>
                    x.DamagePartsContentsDiv == damagePartsDiv
                    && x.DamagePartsContentsCd == damagePartsContentsCd
                    && x.DeleteFlg == 0);
        }

        public async ValueTask<bool> HasSameDamagePartsAsync(string damagePartsContentsCd, DateTime? updateDt)
        {
            var damagePartsDiv = 1;

            return await _context.MsmDamages
                .AsNoTracking()
                .AnyAsync(x =>
                    x.DamagePartsContentsDiv == damagePartsDiv
                    && x.DamagePartsContentsCd == damagePartsContentsCd
                    && x.DeleteFlg == 0
                    && x.UpdateDt == updateDt);
        }

        public async ValueTask<bool> HasSameDamageContentsAsync(string damagePartsContentsCd)
        {
            var damagePartsDiv = 2;

            return await _context.MsmDamages
                .AsNoTracking()
                .AnyAsync(x =>
                    x.DamagePartsContentsDiv == damagePartsDiv
                    && x.DamagePartsContentsCd == damagePartsContentsCd
                    && x.DeleteFlg == 0);
        }

        public async ValueTask<bool> HasSameDamageContentsAsync(string damagePartsContentsCd, DateTime? updateDt)
        {
            var damagePartsDiv = 2;

            return await _context.MsmDamages
                .AsNoTracking()
                .AnyAsync(x =>
                    x.DamagePartsContentsDiv == damagePartsDiv
                    && x.DamagePartsContentsCd == damagePartsContentsCd
                    && x.DeleteFlg == 0
                    && x.UpdateDt == updateDt);
        }
    }
}
