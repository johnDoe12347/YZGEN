using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstNaccsQueryService : IMstNaccsQueryService
    {
        private readonly MSWeb01Context _context;

        public MstNaccsQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MstNacc>> FetchByProcessTimeFromAndToAsync(DateTime processTimeFrom, DateTime processTimeTo)
        {
            return await _context.MstNaccs
                .AsNoTracking()
                .Where(mstNaccs =>
                    mstNaccs.DeleteFlg == 0
                    && mstNaccs.ProcessTime != null
                    && mstNaccs.ProcessTime >= processTimeFrom
                    && mstNaccs.ProcessTime <= processTimeTo)
                .ToListAsync();
        }

        public async ValueTask<bool> HasSameNaccsAsync(int naccsId, DateTime? updateDt)
        {
            return await _context.MstNaccs
                .AsNoTracking()
                .AnyAsync(mstNaccs =>
                    mstNaccs.DeleteFlg == 0
                    && mstNaccs.NaccsId == naccsId
                    && (mstNaccs.NaccsType == 1
                        || mstNaccs.NaccsType == 2
                        || mstNaccs.NaccsType == 3)
                    && mstNaccs.UpdateDt == updateDt);
        }
    }
}
