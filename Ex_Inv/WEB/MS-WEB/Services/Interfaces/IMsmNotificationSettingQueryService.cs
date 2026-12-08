using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmNotificationSettingQueryService
    {
        public ValueTask<List<MsmNotificationSetting>> FetchAllAsync();
        public ValueTask<List<MsmNotificationSetting>> FindAsync(string teminalCd, string notificationType, string shippingCd, string sendingAddress);
        public ValueTask<bool> HasSameNotificationAsync(string terminalCd, string notificationType, string shippingCd, string sendingAddress);
    }
}