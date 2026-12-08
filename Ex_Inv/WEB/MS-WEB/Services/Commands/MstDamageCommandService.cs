using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MstDamageCommandService : IMstDamageCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MstDamageCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(List<MstDamage> mstDamageList, int RequestContainerInfoId, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            List<int> damageIdList = new List<int>();

            foreach (var item in mstDamageList)
            {
                var result = await TryGetDamageAsync(item);

                if (result.sameDataExists)
                    await UpdateAsync(result.currentDamage, item, userName);
                else
                    await CreateAsync(item);

                damageIdList.Add(item.DamageId);
            }

            await DeleteAsync(RequestContainerInfoId, damageIdList);
        }

        private async ValueTask<(bool sameDataExists, MstDamage? currentDamage)> TryGetDamageAsync(MstDamage damage)
        {
            var targetDamage = await _context.MstDamages
                .FindAsync(damage.DamageId);

            return (targetDamage is not null, targetDamage);
        }

        private async ValueTask CreateAsync(MstDamage mstDamage)
        {
            mstDamage.DeleteFlg = 0;
            mstDamage.CreateDt = DateTime.Now;

            _context.Entry(mstDamage).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MstDamage currentDamage, MstDamage editedDamge, string userName)
        {
            currentDamage.DeleteFlg = editedDamge.DeleteFlg;
            currentDamage.DamageCleanDiv = editedDamge.DamageCleanDiv;
            currentDamage.DamageCleanCostDiv = editedDamge.DamageCleanCostDiv;
            currentDamage.DamagePointDtlCd = editedDamge.DamagePointDtlCd;
            currentDamage.DamageSplitCd = editedDamge.DamageSplitCd;
            currentDamage.DamagePartsCd = editedDamge.DamagePartsCd;
            currentDamage.DamageContentsCd = editedDamge.DamageContentsCd;
            currentDamage.DamageRemark = editedDamge.DamageRemark;
            currentDamage.DamageRepairDiv = editedDamge.DamageRepairDiv;
            currentDamage.DamageRepairCostDiv = editedDamge.DamageRepairCostDiv;
            currentDamage.LastUpdatedByCd = userName;
            currentDamage.UpdateDt = DateTime.Now;

            _context.Entry(currentDamage).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask DeleteAsync(int requestContainerInfoId, List<int> damageIdList)
        {
            var targetDeleteList = await _context.MstDamages
                .Where(damage =>
                    damage.ContainerInfoId == requestContainerInfoId
                    && !damageIdList.Contains(damage.DamageId))
                .ToListAsync();

            _context.MstDamages.RemoveRange(targetDeleteList);
            await _context.SaveChangesAsync();
        }
    }
}
