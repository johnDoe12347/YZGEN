using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmImdgUnQueryService : IMsmImdgUnQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmImdgUnQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmImdgUn>> FetchImdgAsync()
        {
            int imdgDiv = 1;

            return await _context.MsmImdgUns
                .AsNoTracking()
                .Where(x =>
                    x.ImdgUnDiv == imdgDiv
                    && x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmImdgUn>> FetchUnAsync()
        {
            int unDiv = 2;

            return await _context.MsmImdgUns
                .AsNoTracking()
                .Where(x =>
                    x.ImdgUnDiv == unDiv
                    && x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmImdgUn>> FetchAllAsync()
        {
            return await _context.MsmImdgUns
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<MsmImdgUn?> FetchByImdgDivAndImdgCdAsync(string ImdgUnCd)
        {
            var imdgScreenNo = 1;

            return await _context.MsmImdgUns
              .AsNoTracking()
              .FirstOrDefaultAsync(msmImdgUnQuery => msmImdgUnQuery.DeleteFlg == 0
              && msmImdgUnQuery.ImdgUnDiv == imdgScreenNo
              && msmImdgUnQuery.ImdgUnCd == ImdgUnCd);
        }

        public async ValueTask<MsmImdgUn?> FetchByUnDivAndUnCdAsync(string ImdgUnCd)
        {
            var unScreenNo = 2;

            return await _context.MsmImdgUns
              .AsNoTracking()
              .FirstOrDefaultAsync(msmImdgUnQuery => msmImdgUnQuery.DeleteFlg == 0
              && msmImdgUnQuery.ImdgUnDiv == unScreenNo
              && msmImdgUnQuery.ImdgUnCd == ImdgUnCd);
        }
    }
}
