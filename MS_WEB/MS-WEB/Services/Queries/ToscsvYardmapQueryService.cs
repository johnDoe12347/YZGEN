using Microsoft.EntityFrameworkCore;
using MS_WEB.Data.Link;
using MS_WEB.Services.Interfaces;
namespace MS_WEB.Services.Queries
{
    public class ToscsvYardmapQueryService : IToscsvYardmapQueryService
    {
        private readonly IDbContextFactory<AOMILINKContext> _factory;
        private readonly List<decimal> _storageStatusCdList = new() { 1, 5, 7 };

        public ToscsvYardmapQueryService(IDbContextFactory<AOMILINKContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask<List<ToscsvYardmap>> FetchYardContainer()
        {
            using var context = await _factory.CreateDbContextAsync();


            return await context.ToscsvYardmaps
                .AsNoTracking()
                .Where(x => _storageStatusCdList.Contains(x.StoragestatusCd))
                .ToListAsync();
        }

        public async ValueTask<ToscsvYardmap> FindByContainerNo(string containerNo)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.ToscsvYardmaps
                .AsNoTracking()
                .Where(x => x.ContainerNo.Trim() == containerNo.Trim())
                .FirstOrDefaultAsync();
        }

        public async ValueTask<ToscsvYardmap> FindYardContainer(string containerNo)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.ToscsvYardmaps
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.ContainerNo.Trim() == containerNo.Trim()
                    && _storageStatusCdList.Contains(x.StoragestatusCd));
        }

    }
}
