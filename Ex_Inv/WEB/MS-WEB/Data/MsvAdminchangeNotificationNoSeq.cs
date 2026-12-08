using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Keyless]
    public partial class MsvAdminchangeNotificationNoSeq
    {
        [Column("ADMINCHANGE_NOTIFICATION_NO_seq")]
        public long? AdminchangeNotificationNoSeq { get; set; }
    }
}
