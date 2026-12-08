using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class YotWorkResultsQueryService : IYotWorkResultsQueryService
    {
        private readonly AomiMsContext _context;

        public YotWorkResultsQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<YotWorkResult>> FetchByContainerNosAsync(List<string> containerInfoIdList, string operationCd, string workStateCd)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .Where(x => x.WorkEndDt.HasValue)
                .Where(x => x.OperationCd == operationCd)
                .Where(x => x.WorkStateCd == workStateCd)
                .Where(x => containerInfoIdList.Contains(x.ContainerInfoId.ToString()))
                .ToListAsync();
        }
    }
}
