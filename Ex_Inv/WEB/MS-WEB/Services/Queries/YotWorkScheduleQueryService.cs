using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class YotWorkScheduleQueryService : IYotWorkScheduleQueryService
    {
        private readonly MSWeb01Context _context;

        public YotWorkScheduleQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<YotWorkSchedule>> FetchInByWorkStateCdAsync(string workStateCd)
        {
            return await _context.YotWorkSchedules
                .AsNoTracking()
                .Where(c => c.DeleteFlg == 0)
                .Where(c => c.WorkStateCd == workStateCd)
                .ToListAsync();
        }

        public async ValueTask<List<YotWorkSchedule>> FetchInByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.YotWorkSchedules
                .AsNoTracking()
                .Where(c => c.DeleteFlg == 0)
                .Where(c => c.ContainerInfoId == containerInfoId)
                .ToListAsync();
        }

        public async ValueTask<bool> IsUsingSameContainerAsync(int containerInfoId)
        {
            return await _context.YotWorkSchedules
                .AnyAsync(yotWorkScheule =>
                    yotWorkScheule.DeleteFlg == 0
                    && yotWorkScheule.ContainerInfoId == containerInfoId);
        }

        public async ValueTask<YotWorkSchedule> FetchByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.YotWorkSchedules
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.DeleteFlg == 0
                    && c.ContainerInfoId == containerInfoId);
        }

        public async ValueTask<bool> IsUsingSameForwardingContainerAsync(int containerInfoId)
        {
            string operationCd = "PI";
            return await _context.YotWorkSchedules
                .AsNoTracking()
                .AnyAsync(c =>
                    c.DeleteFlg == 0
                    && c.ContainerInfoId == containerInfoId
                    && c.OperationCd == operationCd);
        }
    }
}
