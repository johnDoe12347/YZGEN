using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MST_DAMAGE")]
    public partial class MstDamage
    {
        [Key]
        [Column("DAMAGE_ID")]
        public int DamageId { get; set; }
        [Column("CONTAINER_INFO_ID")]
        public int? ContainerInfoId { get; set; }
        [Column("DAMAGE_CLEAN_DIV")]
        public int? DamageCleanDiv { get; set; }
        [Column("DAMAGE_CLEAN_COST_DIV")]
        public int? DamageCleanCostDiv { get; set; }
        [Column("DAMAGE_POINT_DTL_CD")]
        [StringLength(2)]
        public string? DamagePointDtlCd { get; set; }
        [Column("DAMAGE_SPLIT_CD")]
        [StringLength(2)]
        public string? DamageSplitCd { get; set; }
        [Column("DAMAGE_PARTS_CD")]
        [StringLength(2)]
        public string? DamagePartsCd { get; set; }
        [Column("DAMAGE_CONTENTS_CD")]
        [StringLength(2)]
        public string? DamageContentsCd { get; set; }
        [Column("DAMAGE_REMARK")]
        [StringLength(50)]
        public string? DamageRemark { get; set; }
        [Column("DAMAGE_REPAIR_DIV")]
        public int? DamageRepairDiv { get; set; }
        [Column("DAMAGE_REPAIR_COST_DIV")]
        public int? DamageRepairCostDiv { get; set; }
        [Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        [Column("LAST_UPDATED_BY_CD")]
        [StringLength(256)]
        public string? LastUpdatedByCd { get; set; }
        [Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        [Column("UPDATE_DT", TypeName = "timestamp without time zone")]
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
