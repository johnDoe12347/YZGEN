using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_DAMAGE")]
    public partial class MsmDamage
    {
        [Key]
        [Column("DAMAGE_PARTS_CONTENTS_DIV")]
        public int DamagePartsContentsDiv { get; set; }
        [Key]
        [Column("DAMAGE_PARTS_CONTENTS_CD")]
        [StringLength(2)]
        public string DamagePartsContentsCd { get; set; } = null!;
        [Column("DAMAGE_PARTS_CONTENTS_NM_ENG")]
        [StringLength(30)]
        public string? DamagePartsContentsNmEng { get; set; }
        [Column("DAMAGE_PARTS_CONTENTS_NM_JPN")]
        [StringLength(30)]
        public string? DamagePartsContentsNmJpn { get; set; }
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
