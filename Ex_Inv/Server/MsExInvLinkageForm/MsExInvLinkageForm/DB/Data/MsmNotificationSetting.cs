using System;
using System.Collections.Generic;
using System.Text;

namespace MsExInvLinkage
{
    internal class MsmNotificationSetting : DbTableBase
    {
        public int Id { get; set; }
        public string TerminalCd { get; set; } 
        public string NotificationType { get; set; } 
        public string ShippingCd { get; set; } 
        public string SendingAddress { get; set; }
        public string SendingMessage { get; set; } 
        public int DeleteFlg { get; set; }
        public string LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }

    }
}
