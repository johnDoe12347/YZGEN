using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_DAMAGE_COMBINATION")]
    public partial class MsmDamageCombination
    {
        [Key]
        [Column("DAMAGE_POINT_CD")]
        [StringLength(1)]
        public string DamagePointCd { get; set; } = null!;
        [Key]
        [Column("DAMAGE_PARTS_CD")]
        [StringLength(2)]
        public string DamagePartsCd { get; set; } = null!;
        [Key]
        [Column("DAMAGE_CONTENTS_CD")]
        [StringLength(2)]
        public string DamageContentsCd { get; set; } = null!;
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
