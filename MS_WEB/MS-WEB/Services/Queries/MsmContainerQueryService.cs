using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmContainerQueryService : IMsmContainerQueryService
    {
        private readonly AomiMsContext _context;

        public MsmContainerQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmContainer>> FetchAllAsync()
        {
            return await _context.MsmContainers
                .AsNoTracking()
                .Where(msmContainer => msmContainer.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmContainer>> FetchSocContainersAsync()
        {
            return await _context.MsmContainers
                .AsNoTracking()
                .Where(c
                    => c.DeleteFlg == 0
                    && c.IsSoc == true)
                .ToListAsync();
        }

        public async ValueTask<MsmContainer?> FetchByContainerNoAsync(MstContainer mstContainer)
        {
            return await _context.MsmContainers
                .AsNoTracking()
                .SingleOrDefaultAsync(msmContainer => msmContainer.DeleteFlg == 0
                && msmContainer.ContainerNo == mstContainer.ContainerNo);
        }

        public async ValueTask<MsmContainer> FetchByContainerNoAsync(string containerNo)
        {
            return await _context.MsmContainers
                .AsNoTracking()
                .SingleOrDefaultAsync(msmContainer =>
                    msmContainer.DeleteFlg == 0
                    && msmContainer.ContainerNo == containerNo);
        }

        public async ValueTask<List<MsmContainer>> FetchAllContainerAsync()
        {
            return await _context.MsmContainers
                .AsNoTracking()
                .Where(msmContainer => msmContainer.DeleteFlg == 0)
                .OrderBy(msmContainer => msmContainer.ContainerNo)
                .ToListAsync();
        }

        public async ValueTask<List<string>> FetchContainerNoAsync()
        {
            return await _context.MsmContainers
                .AsNoTracking()
                .Where(c => c.DeleteFlg == 0)
                .Select(c => c.ContainerNo)
                .ToListAsync();
        }

        public async ValueTask<bool> HasSameContainerAsync(string containerNo)
        {
            return await _context.MsmContainers
                .AsNoTracking()
                .AnyAsync(msmContainer =>
                    msmContainer.DeleteFlg == 0
                    && msmContainer.ContainerNo == containerNo);
        }

        public async ValueTask<List<MsmContainer>> FetchByTosCstContainerNoListAsync(List<string> toscstContainerNoList)
        {
            return await _context.MsmContainers
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && toscstContainerNoList.Contains(x.ContainerNo))
                .ToListAsync();
        }
    }
}
