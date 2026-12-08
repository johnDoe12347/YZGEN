using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstContainerDemageDetailsQueryService : IMstContainerDemageDetailsQueryService
    {
        private readonly AomiMsContext _context;

        public MstContainerDemageDetailsQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MstContainerDamageDetail>> FetchAllContainerListByContainerNoAsync(int containerDemangeId)
        {
            return await _context.MstContainerDamageDetails
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ContainerDamageId == containerDemangeId)
                .OrderByDescending(x => x.ContainerDamageId)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainerDamageDetail>> FetchAllContainerDemageListByContainerNoAsync(int containerDemangeId)
        {
            return await _context.MstContainerDamageDetails
                .AsNoTracking()
                .Where(x =>
                    x.ContainerDamageId == containerDemangeId)
                .OrderByDescending(x => x.ContainerDamageId)
                .ToListAsync();
        }
    }
}
