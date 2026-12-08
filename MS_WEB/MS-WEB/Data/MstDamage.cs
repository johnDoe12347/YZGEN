using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstDamage
    {
        public int DamageId { get; set; }
        public int? ContainerInfoId { get; set; }
        public int? DamageCleanDiv { get; set; }
        public int? DamageCleanCostDiv { get; set; }
        public string? DamagePointDtlCd { get; set; }
        public string? DamageSplitCd { get; set; }
        public string? DamagePartsCd { get; set; }
        public string? DamageContentsCd { get; set; }
        public string? DamageRemark { get; set; }
        public int? DamageRepairDiv { get; set; }
        public int? DamageRepairCostDiv { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string DamageCleanDivName
        {
            get
            {
                if (!DamageCleanDiv.HasValue) return "";

                if (DamageCleanDiv == 0) return "なし";
                if (DamageCleanDiv == 1) return "水洗い";
                if (DamageCleanDiv == 2) return "科学洗浄";
                if (DamageCleanDiv == 3) return "温水洗浄";
                if (DamageCleanDiv == 4) return "清掃";
                if (DamageCleanDiv == 5) return "洗浄不要";

                return "";
            }
        }
    }
}
