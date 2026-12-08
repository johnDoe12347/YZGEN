using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmCommonChangeQueryService : IMsmCommonChangeQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmCommonChangeQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<MsmCommonChange> FetchByContainerSizeAndTypeAndHeightAsync(MsmContainer container)
        {
            return await _context.MsmCommonChanges
                .Where(commonChange => commonChange.DeleteFlg == 0
                && commonChange.CommonDiv == "ST"
                && commonChange.Value1 == container.ContainerSizeCd
                && commonChange.Value2 == container.ContainerTypeCd
                && commonChange.Value3 == container.ContainerHeightCd)
                .FirstOrDefaultAsync();
        }
        
        public async ValueTask<MsmCommonChange> FetchByContainerSizeAndTypeAndHeightAsync(MstContainer container)
        {
            return await _context.MsmCommonChanges
                .Where(commonChange => commonChange.DeleteFlg == 0
                && commonChange.CommonDiv == "ST"
                && commonChange.Value1 == container.ContainerSize
                && commonChange.Value2 == container.ContainerType
                && commonChange.Value3 == container.ContainerHeight)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<List<MsmCommonChange>> FetchAllAsync()
        {
            return await _context.MsmCommonChanges
                .AsNoTracking()
                .Where(msmCommonChange => msmCommonChange.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<bool> HasSameCommonChangesAsync(string commonDiv, string commonCd)
        {
            return await _context.MsmCommonChanges
                .AsNoTracking()
                .AnyAsync(msmCommonChange => 
                    msmCommonChange.DeleteFlg == 0
                    && msmCommonChange.CommonDiv == commonDiv
                    && msmCommonChange.CommonCd == commonCd);
        }
    }
}
