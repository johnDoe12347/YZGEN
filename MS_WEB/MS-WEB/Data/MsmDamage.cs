using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmDamage
    {
        public int DamagePartsContentsDiv { get; set; }
        public string DamagePartsContentsCd { get; set; } = null!;
        public string? DamagePartsContentsNmEng { get; set; }
        public string? DamagePartsContentsNmJpn { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
