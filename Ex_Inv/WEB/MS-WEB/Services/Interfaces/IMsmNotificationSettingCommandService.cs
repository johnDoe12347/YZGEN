using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmNotificationSettingCommandService
    {
        public ValueTask SaveAsync(MsmNotificationSetting msmNotificationSetting, string userName);
        public ValueTask DeleteAsync(List<MsmNotificationSetting> notificationList, string userName);
        public ValueTask DeleteAsync(MsmNotificationSetting msmNotificationSetting, string userName);
    }
}