using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmDamageCombination
    {
        public string DamagePointCd { get; set; } = null!;
        public string DamagePartsCd { get; set; } = null!;
        public string DamageContentsCd { get; set; } = null!;
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
