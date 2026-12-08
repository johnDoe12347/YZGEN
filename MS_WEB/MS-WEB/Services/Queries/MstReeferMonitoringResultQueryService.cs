using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstReeferMonitoringResultQueryService : IMstReeferMonitoringResultQueryService
    {
        private readonly AomiMsContext _context;

        public MstReeferMonitoringResultQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MstReeferMonitoringResult>> FetchByContainerInfoIdAsync(List<int> containerInfoIdList)
        {
            return await _context.MstReeferMonitoringResults
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0
                    && containerInfoIdList.Contains(x.ContainerInfoId))
                .ToListAsync();
        }
    }
}
