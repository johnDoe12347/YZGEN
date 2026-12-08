using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstEirDamage
    {
        public int Id { get; set; }
        public int EirId { get; set; }
        public string DamageTypeCode { get; set; } = null!;
        public string DamageLabel { get; set; } = null!;
        public string DamageSurfaceCode { get; set; } = null!;
        public decimal XCoordinate { get; set; }
        public decimal YCoordinate { get; set; }
        public string? Remarks { get; set; }
        public bool IsDeleted { get; set; }
        public string CreatedUser { get; set; } = null!;
        public DateTime CreatedDt { get; set; }
    }
}
