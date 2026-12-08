using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstPortScheduleGantoryCrane
    {
        public int MstPortscheduleId { get; set; }
        public int MsmGantryCraneId { get; set; }
        public int? DepartureCraneBit { get; set; }
        public DateTime? WorkEndDateTime { get; set; }
        public DateTime? WorkStartDateTime { get; set; }

        public virtual MsmGantryCrane MsmGantryCrane { get; set; } = null!;
        public virtual MstPortschedule MstPortschedule { get; set; } = null!;
    }
}
