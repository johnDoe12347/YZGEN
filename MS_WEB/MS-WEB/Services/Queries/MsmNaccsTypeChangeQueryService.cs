using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmNaccsTypeChangeQueryService : IMsmNaccsTypeChangeQueryService
    {
        private readonly AomiMsContext _context;

        public MsmNaccsTypeChangeQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<MsmNaccsTypeChange> FetchByContainerSizeContainerTypeAndContainerHeightAsync(string containerSize, string containerType, string containerHeight)
        {
            return await _context.MsmNaccsTypeChanges
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.AomiContainerSizeCd == containerSize
                    && x.AomiContainerHeightCd == containerHeight
                    && x.AomiContainerTypeCd == containerType);
        }

        public async ValueTask<MsmNaccsTypeChange> FetchBySizeHeightAndTypeAsync(string naccssize, string naccsheight, string naccstype)
        {
            return await _context.MsmNaccsTypeChanges
               .AsNoTracking()
               .FirstOrDefaultAsync(x =>
                   x.DeleteFlg == 0
                   && x.NaccsContainerSizeCd == naccssize
                   && x.NaccsContainerHeightCd == naccsheight
                   && x.NaccsContainerTypeCd == naccstype);
        }

        public async ValueTask<bool> FetchBySizeHeightAsync(string naccssize, string naccsheight)
        {
            return await _context.MsmNaccsTypeChanges
               .AsNoTracking()
               .AnyAsync(x =>
                   x.DeleteFlg == 0
                   && x.NaccsContainerSizeCd == naccssize
                   && x.NaccsContainerHeightCd == naccsheight);
        }

        public async ValueTask<bool> FetchByTypeAsync(string naccstype)
        {
            return await _context.MsmNaccsTypeChanges
               .AsNoTracking()
               .AnyAsync(x =>
                   x.DeleteFlg == 0
                   && x.NaccsContainerTypeCd == naccstype);
        }

        public async ValueTask<MsmNaccsTypeChange?> FetchByContainerSizeAndContainerTypeAsync(string containerSize, string containerType)
        {
            var naccsContainerHeightCd = "2";

            var query = _context.MsmNaccsTypeChanges
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.AomiContainerSizeCd == containerSize
                    && x.AomiContainerTypeCd == containerType);

            if (containerType is "GP" or "OT" or "FR" or "XX")
                query = query.Where(x => x.NaccsContainerHeightCd == naccsContainerHeightCd);

            return await query.FirstOrDefaultAsync();
        }

        public async ValueTask<MsmNaccsTypeChange> FetchByContainerSizeContainerHeightAsync(string containerSize, string containerHeight)
        {
            return await _context.MsmNaccsTypeChanges
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.AomiContainerSizeCd == containerSize
                    && x.AomiContainerHeightCd == containerHeight);
        }

        public async ValueTask<MsmNaccsTypeChange> FetchByContainerTypeAsync(string containerType)
        {
            return await _context.MsmNaccsTypeChanges
               .AsNoTracking()
               .FirstOrDefaultAsync(x =>
                   x.DeleteFlg == 0
                   && x.AomiContainerTypeCd == containerType);
        }
    }
}
