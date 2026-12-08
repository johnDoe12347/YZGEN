using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmGantryCraneQueryService : IMsmGantryCraneQueryService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;

        public MsmGantryCraneQueryService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask<List<MsmGantryCrane>> FetchAllAsync()
        {
            using var context = await _factory.CreateDbContextAsync();
            return await context.MsmGantryCranes.ToListAsync();
        }
    }
}
