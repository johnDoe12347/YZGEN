using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmBerthsQueryService : IMsmBerthsQueryService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;

        public MsmBerthsQueryService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask<List<MsmBerth>> FetchAllAsync()
        {
            using var context = await _factory.CreateDbContextAsync();
            return await context.MsmBerths.ToListAsync();
        }

        public async ValueTask<MsmBerth> FetchByNameAsync(string berthCd)
        {
            using var context = await _factory.CreateDbContextAsync();
            return await context.MsmBerths
                .AsNoTracking()
                .FirstOrDefaultAsync(berth =>
                    berth.Name == berthCd);
        }
    }
}
