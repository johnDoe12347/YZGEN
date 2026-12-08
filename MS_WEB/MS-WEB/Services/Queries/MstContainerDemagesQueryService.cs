using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstContainerDemagesQueryService : IMstContainerDemagesQueryService
    {
        private readonly AomiMsContext _context;

        public MstContainerDemagesQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<MstContainerDamage> FetchByContainerNoAsync(string containerNo)
        {
            var mstContainerDamage = await _context.MstContainerDamages
                 .AsNoTracking()
                 .Where(mstContainerDamage =>
                    mstContainerDamage.ContainerNo == containerNo)
                 .OrderByDescending(mstContainer => mstContainer.Id)
                 .FirstOrDefaultAsync();

            if (mstContainerDamage == null || mstContainerDamage?.DeleteFlg == 1)
                return null;
            else
                return mstContainerDamage;
        }

        public async ValueTask<bool> HasContainerNoAsync(string containerNo)
        {
            var mstContainerDamage = await _context.MstContainerDamages
                 .AsNoTracking()
                 .Where(mstContainerDamage =>
                    mstContainerDamage.ContainerNo == containerNo)
                 .OrderByDescending(mstContainer => mstContainer.Id)
                 .FirstOrDefaultAsync();

            if (mstContainerDamage == null || mstContainerDamage?.DeleteFlg == 1)
                return false;
            else
                return true;
        }

        public async ValueTask<MstContainerDamage> FetchByContainerNoAndCreatedDateAsync(string containerNo, DateTime createdDate)
        {
            var mstContainerDamage = await _context.MstContainerDamages
                 .AsNoTracking()
                 .Where(mstContainerDamage =>
                    mstContainerDamage.ContainerNo == containerNo
                    && (mstContainerDamage.CreateDt == createdDate || mstContainerDamage.CreateDt < createdDate))
                 .OrderByDescending(mstContainer => mstContainer.Id)
                 .FirstOrDefaultAsync();

                return mstContainerDamage;
        }

        public async ValueTask<MstContainerDamage> FetchContainerDemageByContainNoAsync(string containerNo)
        {
            return await _context.MstContainerDamages
                 .AsNoTracking()
                 .Where(mstContainerDamage =>
                    mstContainerDamage.ContainerNo == containerNo)
                 .OrderByDescending(mstContainer => mstContainer.Id)
                 .FirstOrDefaultAsync();
        }
    }
}
