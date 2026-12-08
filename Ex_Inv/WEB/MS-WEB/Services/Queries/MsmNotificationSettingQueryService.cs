using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmNotificationSettingQueryService : IMsmNotificationSettingQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmNotificationSettingQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmNotificationSetting>> FetchAllAsync()
        {
            return await _context.MsmNotificationSettings
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmNotificationSetting>> FindAsync(string teminalCd, string notificationType, string shippingCd, string sendingAddress)
        {
            return await _context.MsmNotificationSettings
                    .AsNoTracking()
                    .Where(msmNotificationSetting => msmNotificationSetting.DeleteFlg == 0
                    && msmNotificationSetting.TerminalCd == teminalCd
                    && msmNotificationSetting.NotificationType == notificationType
                    && msmNotificationSetting.ShippingCd == shippingCd
                    && msmNotificationSetting.SendingAddress == sendingAddress
                    )
                    .ToListAsync();
        }

        public async ValueTask<bool> HasSameNotificationAsync(string teminalCd, string notificationType, string shippingCd, string sendingAddress)
        {
            return await _context.MsmNotificationSettings
                .AsNoTracking()
                .AnyAsync(msmNotificationSetting => msmNotificationSetting.DeleteFlg == 0
                    && msmNotificationSetting.TerminalCd == teminalCd
                    && msmNotificationSetting.NotificationType == notificationType
                    && msmNotificationSetting.ShippingCd == shippingCd
                    && msmNotificationSetting.SendingAddress == sendingAddress
                    );
        }
    }
}