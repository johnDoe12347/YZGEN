using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class YotYardQueryService : IYotYardQueryService
    {
        private readonly MSWeb01Context _context;

        public YotYardQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<string>> FetchAllAsync()
        {
            var yardBlockIds = await _context.YotYards
                .AsNoTracking()
                .Where(yotYard => yotYard.DeleteFlg == 0)
                .OrderBy(yotYard => yotYard.YardId)
                .Select(yotYard => yotYard.YardBlockId)
                .ToListAsync();

            return yardBlockIds.Distinct()
                .Where(yardBlockId => !string.IsNullOrWhiteSpace(yardBlockId))
                .OrderBy(yardBlockId => yardBlockId)
                .ToList();
        }

        public async ValueTask<YotYard> FetchByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.YotYards
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == containerInfoId)
                .SingleOrDefaultAsync();
        }

        public async ValueTask<List<YotYard>> FetchByContainerInfoIdListAsync(List<int> containerInfoIdList)
        {
            return await _context.YotYards
                .AsNoTracking()
                .Where(yotYard =>
                    yotYard.DeleteFlg == 0
                    && yotYard.ContainerInfoId != null
                    && containerInfoIdList.Contains(yotYard.ContainerInfoId ?? 0))
                .ToListAsync();
        }

        public async ValueTask<YotYard> FetchByContainerNoAndStackStatusAsync(string? containerNo)
        {
            var stackStatus = "S";

            return await _context.YotYards
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo
                    && x.StackStatus == stackStatus);
        }

        public async ValueTask<YotYard> FetchByContainerInfoIdAndStackStatusAsync(int containerInfoId)
        {
            var stackStatus = "S";

            return await _context.YotYards
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId
                    && x.StackStatus == stackStatus);
        }

        public async ValueTask<List<YotYard>> FetchYodYardAysnc()
        {
            return await _context.YotYards
                .AsNoTracking()
                .Where(yotYard => yotYard.DeleteFlg == 0)
                .ToListAsync();
        }
    }
}
