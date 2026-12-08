using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstDamageQueryService : IMstDamageQueryService
    {
        private readonly MSWeb01Context _context;

        public MstDamageQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MstDamage>> FetchInByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstDamages
                .AsNoTracking()
                .Where(c => c.DeleteFlg == 0)
                .Where(c => c.ContainerInfoId == containerInfoId)
                .ToListAsync();
        }

        public async ValueTask<MstDamage> FetchByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstDamages
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }

        public async ValueTask<List<MstDamage>> FetchDamageContainerListByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstDamages
                .AsNoTracking()
                .Where(mstDamage =>
                    mstDamage.DeleteFlg == 0
                    && mstDamage.ContainerInfoId == containerInfoId)
                .ToListAsync();
        }

        public async ValueTask<bool> HasSameDamageAsync(int damageId, DateTime? updateDt)
        {
            return await _context.MstDamages
                .AsNoTracking()
                .AnyAsync(msmDamage =>
                    msmDamage.DamageId == damageId
                    && msmDamage.UpdateDt == updateDt);
        }

        public async ValueTask<List<MstDamage>> FetchByContainerInfoIdListAsync(List<int> containerInfoIdList)
        {
            return await _context.MstDamages
                .AsNoTracking()
                .Where(mstDamage =>
                    mstDamage.DeleteFlg == 0
                    && mstDamage.ContainerInfoId != null
                    && containerInfoIdList.Contains(mstDamage.ContainerInfoId ?? 0))
                .ToListAsync();
        }

        public async ValueTask<List<MstDamage>> FetchAllAsync()
        {
            return await _context.MstDamages
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }
    }
}
