using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmGantryCrane
    {
        public MsmGantryCrane()
        {
            MstPortScheduleGantoryCranes = new HashSet<MstPortScheduleGantoryCrane>();
        }

        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string? Name { get; set; }
        public int DisplayOrder { get; set; }
        public int MinDistance { get; set; }
        public int MaxDistance { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string DistanceUnit { get; set; } = null!;

        public virtual ICollection<MstPortScheduleGantoryCrane> MstPortScheduleGantoryCranes { get; set; }
    }
}
