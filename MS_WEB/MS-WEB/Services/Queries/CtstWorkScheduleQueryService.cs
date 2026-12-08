using Microsoft.EntityFrameworkCore;
using MS_WEB.Data.Cts;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class CtstWorkScheduleQueryService : ICtstWorkScheduleQueryService
    {
        private readonly IDbContextFactory<AOMICTSContext> _factory;

        public CtstWorkScheduleQueryService(IDbContextFactory<AOMICTSContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask<CtstWorkSchedule> FindByContainerNo(string containerNo)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkSchedules
                .AsNoTracking()
                .Where(x => x.ContainerNo.Trim() == containerNo.Trim())
                .OrderByDescending(x => x.UpdateDt)
                .FirstOrDefaultAsync();
        }
    }
}
