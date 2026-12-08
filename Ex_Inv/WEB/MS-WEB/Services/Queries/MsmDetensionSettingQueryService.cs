using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmDetensionSettingQueryService : IMsmDetensionSettingQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmDetensionSettingQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmDetensionSetting>> FetchByShippingCdAsync(string shippingCd)
        {
            return await _context.MsmDetensionSettings
                .AsNoTracking()
                .Where(msmDetensionSetting =>
                    msmDetensionSetting.DeleteFlg == 0
                    && msmDetensionSetting.ShippingCd == shippingCd)
                .ToListAsync();
        }

        public async ValueTask<List<MsmDetensionSetting>> FetchByContainerSizeAndTypeAndShippingCdAsync(string containerSize, string containerType, string shippingCd)
        {
            return await _context.MsmDetensionSettings
                .AsNoTracking()
                .Where(msmDetensionSetting =>
                    msmDetensionSetting.DeleteFlg == 0
                    && msmDetensionSetting.ShippingCd == shippingCd
                    && msmDetensionSetting.ContainerSize == containerSize
                    && msmDetensionSetting.ContainerType == containerType)
                .ToListAsync();
        }

        public async ValueTask<List<MsmDetensionSetting>> FetchAllAsync()
        {
            return await _context.MsmDetensionSettings
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }
    }
}
