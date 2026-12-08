using MS_WEB.Data;

namespace MS_WEB.Pages.MS188
{
    public class NotificationDataForGridView
    {
        public NotificationDataForGridView() { }

        public NotificationDataForGridView(MsmNotificationSetting msmNotificationSetting)
        {
            Id = msmNotificationSetting.Id;
            TerminalCd = msmNotificationSetting.TerminalCd;
            NotificationType = msmNotificationSetting.NotificationType;
            ShippingCd = msmNotificationSetting.ShippingCd;
            SendingAddress = msmNotificationSetting.SendingAddress;
            SendingMessage = msmNotificationSetting.SendingMessage;
        }

        public int Id { get; set; }
        public string? TerminalCd { get; set; } = null!;
        public string NotificationType { get; set; } = null!;
        public string ShippingCd { get; set; } = null!;
        public string? SendingAddress { get; set; }
        public string? SendingMessage { get; set; }

        public NotificationDataForGridView Clone()
        {
            return new NotificationDataForGridView
            {
                Id = this.Id,
                TerminalCd = this.TerminalCd,
                NotificationType = this.NotificationType,
                ShippingCd = this.ShippingCd,
                SendingAddress = this.SendingAddress,
                SendingMessage = this.SendingMessage
            };
        }

        public MsmNotificationSetting ConvertToMsmNotificationSetting()
        {
            return new MsmNotificationSetting
            {
                Id = this.Id,
                TerminalCd = this.TerminalCd,
                NotificationType = this.NotificationType,
                ShippingCd = this.ShippingCd,
                SendingAddress = this.SendingAddress,
                SendingMessage = this.SendingMessage
            };
        }
    }
}