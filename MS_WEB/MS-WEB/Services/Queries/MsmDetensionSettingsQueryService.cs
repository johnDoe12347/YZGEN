using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmDetensionSettingsQueryService : IMsmDetensionSettingsQueryService
    {
        private readonly AomiMsContext _context;

        public MsmDetensionSettingsQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmDetensionSetting>> FetchAllAsync()
        {
            return await _context.MsmDetensionSettings
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<MsmDetensionSetting?> FetchByShippingCode(string shippingCode, string containerSize, string containerType)
        {
            return await _context.MsmDetensionSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(detensionSetting =>
                    detensionSetting.DeleteFlg == 0
                    && detensionSetting.ShippingCd == shippingCode
                    && detensionSetting.ContainerSize == containerSize
                    && detensionSetting.ContainerType == containerType);
        }
    }
}
