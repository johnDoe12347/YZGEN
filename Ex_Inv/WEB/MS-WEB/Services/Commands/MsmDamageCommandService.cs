using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.CommandServices
{
    public class MsmDamageCommandService : IMsmDamageCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MsmDamageCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveDamagePartsContentsAsync(MsmDamage damage)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetDamageAsync(damage);

            if (result.sameDataExists)
                await UpdateAsync(result.currentDamage, damage);
            else
                await CreateAsync(damage);
        }

        private async ValueTask CreateAsync(MsmDamage damage)
        {
            damage.DeleteFlg = 0;
            damage.CreateDt = DateTime.Now;
            damage.LastUpdatedByCd = damage.LastUpdatedByCd;

            _context.Entry(damage).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmDamage currentDamage, MsmDamage editedDamage)
        {
            currentDamage.DamagePartsContentsNmEng = editedDamage.DamagePartsContentsNmEng;
            currentDamage.DamagePartsContentsNmJpn = editedDamage.DamagePartsContentsNmJpn;
            currentDamage.DeleteFlg = 0;
            currentDamage.LastUpdatedByCd = editedDamage.LastUpdatedByCd;
            currentDamage.UpdateDt = DateTime.Now;

            _context.Entry(currentDamage).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmDamage? currentDamage)> TryGetDamageAsync(MsmDamage damage)
        {
            var targetDamage = await _context.MsmDamages
                .SingleOrDefaultAsync(x =>
                    x.DamagePartsContentsDiv == damage.DamagePartsContentsDiv
                    && x.DamagePartsContentsCd == damage.DamagePartsContentsCd
                );

            return (targetDamage is not null, targetDamage);
        }

        public async ValueTask DeleteDamagePartsContentsAsync(List<MsmDamage> damageList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var Damage in damageList)
                await ExecuteDeleteAsync(Damage);
        }

        private async ValueTask ExecuteDeleteAsync(MsmDamage damage)
        {
            var result = await TryGetDamageAsync(damage);

            if (!result.sameDataExists)
                return;

            result.currentDamage.DeleteFlg = 1;
            result.currentDamage.UpdateDt = DateTime.Now;
            result.currentDamage.LastUpdatedByCd = damage.LastUpdatedByCd;

            _context.Entry(result.currentDamage).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
