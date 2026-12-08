using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstEdiMonitorService : IMstEdiMonitorService
    {
        private readonly AomiMsContext _context;

        public MstEdiMonitorService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MstEdiMonitor>> FetchByEdiTypeOperatorCdProcessTimeFromAndToAsync(string ediType, string operatorCd, DateTime? processTimeFrom, DateTime? processTimeTo)
        {
            var mstEdiMonitors = _context.MstEdiMonitors
                    .AsNoTracking()
                    .OrderByDescending(mstEdiMonitor => mstEdiMonitor.MessegeId)
                    .Where(mstEdiMonitor =>
                        mstEdiMonitor.DeleteFlg == 0
                        && mstEdiMonitor.EdiType == ediType
                        && mstEdiMonitor.ProcessTime != null
                        && mstEdiMonitor.ProcessTime >= processTimeFrom
                        && mstEdiMonitor.ProcessTime <= processTimeTo);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstEdiMonitors = mstEdiMonitors.Where(mstEdiMonitor => mstEdiMonitor.OperatorCd == operatorCd);

            return await mstEdiMonitors.ToListAsync();
        }
    }
}
