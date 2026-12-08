using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;

namespace MS_WEB.Services.CommandServices
{
    public class MsmDamageCombinationCommandService : IMsmDamageCombinationCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;
        private readonly IMsmDamageCombinationQueryService _MsmDamageCombinationQueryService;

        public MsmDamageCombinationCommandService(
            IDbContextFactory<MSWeb01Context> factory,
            IMsmDamageCombinationQueryService MsmDamageCombinationQueryService)
        {
            _factory = factory;
            _MsmDamageCombinationQueryService = MsmDamageCombinationQueryService;
        }

        public async ValueTask SaveAsync(List<MsmDamageCombination> damageCombinationList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var damageCombination in damageCombinationList)
                await ValidateDamageCombinationAsync(damageCombination, CrudMode.Create);

            foreach (var damageCombination in damageCombinationList)
            {
                var result = await TryGetDamageAsync(damageCombination);
                if (result.sameDataExists)
                    await UpdateAsync(result.currentDamage, damageCombination);
                else
                    await CreateAsync(damageCombination);
            }
        }

        public async ValueTask UpdateAsync(List<MsmDamageCombination> selectedDamageCombinationList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var Damage in selectedDamageCombinationList)
                await ValidateDamageCombinationAsync(Damage, CrudMode.Update);

            List<MsmDamageCombination> _msmDamageCombinationToRemoveList = await _context.MsmDamageCombinations
                .Where(x =>
                    x.DamagePointCd == selectedDamageCombinationList.First().DamagePointCd
                    && x.DamagePartsCd == selectedDamageCombinationList.First().DamagePartsCd)
                .ToListAsync();

            _context.MsmDamageCombinations.RemoveRange(_msmDamageCombinationToRemoveList);
            await _context.SaveChangesAsync();

            foreach (var damageCombination in selectedDamageCombinationList)
            {
                MsmDamageCombination damageCombinationToSave = new MsmDamageCombination();
                damageCombinationToSave.DamagePointCd = damageCombination.DamagePointCd;
                damageCombinationToSave.DamagePartsCd = damageCombination.DamagePartsCd;
                damageCombinationToSave.DamageContentsCd = damageCombination.DamageContentsCd;
                damageCombinationToSave.CreateDt = DateTime.Now;
                damageCombinationToSave.UpdateDt = damageCombinationToSave.CreateDt;
                damageCombinationToSave.LastUpdatedByCd = damageCombination.LastUpdatedByCd;
                damageCombinationToSave.DeleteFlg = 0;

                _context.Entry(damageCombinationToSave).State = EntityState.Added;
                await _context.SaveChangesAsync();
            }
        }

        private async ValueTask CreateAsync(MsmDamageCombination damage)
        {
            damage.DeleteFlg = 0;
            damage.CreateDt = DateTime.Now;
            damage.LastUpdatedByCd = damage.LastUpdatedByCd;

            _context.Entry(damage).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmDamageCombination currentDamage, MsmDamageCombination editedDamage)
        {
            currentDamage.DamagePointCd = editedDamage.DamagePointCd;
            currentDamage.DamagePartsCd = editedDamage.DamagePartsCd;
            currentDamage.DamageContentsCd = editedDamage.DamageContentsCd;
            currentDamage.LastUpdatedByCd = editedDamage.LastUpdatedByCd;
            currentDamage.UpdateDt = DateTime.Now;
            currentDamage.DeleteFlg = 0;

            _context.Entry(currentDamage).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmDamageCombination? currentDamage)> TryGetDamageAsync(MsmDamageCombination damageCombination)
        {
            var targetDamage = await _context.MsmDamageCombinations
                .SingleOrDefaultAsync(x =>
                    x.DamagePointCd == damageCombination.DamagePointCd
                    && x.DamagePartsCd == damageCombination.DamagePartsCd
                    && x.DamageContentsCd == damageCombination.DamageContentsCd
                );

            return (targetDamage is not null, targetDamage);
        }

        public async ValueTask DeleteAsync(List<MsmDamageCombination> damageList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var damage in damageList)
                await ValidateDamageCombinationAsync(damage, CrudMode.Delete);

            foreach (var damage in damageList)
                await ExecuteDeleteAsync(damage);
        }

        private async ValueTask ExecuteDeleteAsync(MsmDamageCombination damage)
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

        private async ValueTask ValidateDamageCombinationAsync(MsmDamageCombination damageCombination, CrudMode crudMode)
        {
            if (crudMode == CrudMode.Create)
            {
                if (await _MsmDamageCombinationQueryService.HasSameDamageCombinationAsync(damageCombination.DamagePointCd, damageCombination.DamagePartsCd, damageCombination.DamageContentsCd))
                    throw new InvalidOperationException("既に存在するため、保存できません。");
            }
            else
            {
                if (damageCombination.UpdateDt != null)
                {
                    if (!await _MsmDamageCombinationQueryService.HasSameDamageCombinationAsync(damageCombination.DamagePointCd, damageCombination.DamagePartsCd, damageCombination.DamageContentsCd, damageCombination.UpdateDt))
                        throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
                }
                else
                {
                    if (!await _MsmDamageCombinationQueryService.HasSameDamageCombinationAsync(damageCombination.DamagePointCd, damageCombination.DamagePartsCd, damageCombination.DamageContentsCd))
                        throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
                }
            }
        }
    }
}
