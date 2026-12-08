using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmVesselQueryService : IMsmVesselQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmVesselQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmVessel>> FetchAllAsync()
        {
            return await _context.MsmVessels
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<MsmVessel> FetchByVesselCdAsync(string vesselCd)
        {
            return await _context.MsmVessels
                .AsNoTracking()
                .SingleOrDefaultAsync(x => 
                    x.DeleteFlg == 0
                    && x.VesselCd == vesselCd);
        }

        public async ValueTask<List<MsmVessel>> FetchByVesselCdListAsync(List<string> vesselCdList)
        {
            return await _context.MsmVessels
                .AsNoTracking()
                .Where(msmVessel =>
                    msmVessel.DeleteFlg == 0
                    && vesselCdList.Contains(msmVessel.VesselCd))
                .ToListAsync();
        }
        
        public async ValueTask<bool> HasSameVesselAsync(string vesselCd)
        {
            return await _context.MsmVessels
                .AsNoTracking()
                .AnyAsync(msmVessel =>
                    msmVessel.VesselCd == vesselCd
                    && msmVessel.DeleteFlg == 0);
        }
    }
}
