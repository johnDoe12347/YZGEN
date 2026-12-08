using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmBitsQueryService : IMsmBitsQueryService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;

        public MsmBitsQueryService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask<List<MsmBit>> FetchAllAsync()
        {
            using var context = await _factory.CreateDbContextAsync();
            return await context.MsmBits.ToListAsync();
        }

    }
}
