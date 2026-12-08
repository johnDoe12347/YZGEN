using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmNotificationSetting
    {
        public int Id { get; set; }
        public string TerminalCd { get; set; } = null!;
        public string NotificationType { get; set; } = null!;
        public string ShippingCd { get; set; } = null!;
        public string SendingAddress { get; set; } = null!;
        public string SendingMessage { get; set; } = null!;
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
