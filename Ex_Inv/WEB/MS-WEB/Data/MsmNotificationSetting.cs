using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_NOTIFICATION_SETTINGS")]
    public partial class MsmNotificationSetting
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }
        [Column("TERMINAL_CD")]
        [StringLength(5)]
        public string TerminalCd { get; set; } = null!;
        [Column("NOTIFICATION_TYPE")]
        [StringLength(10)]
        public string NotificationType { get; set; } = null!;
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string ShippingCd { get; set; } = null!;
        [Column("SENDING_ADDRESS")]
        public string SendingAddress { get; set; } = null!;
        [Column("SENDING_MESSAGE")]
        public string SendingMessage { get; set; } = null!;
        [Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        [Column("LAST_UPDATED_BY_CD")]
        [StringLength(256)]
        public string? LastUpdatedByCd { get; set; }
        [Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        [Column("UPDATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? UpdateDt { get; set; }
    }
}
