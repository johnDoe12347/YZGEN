using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_COMMON_CHANGES")]
    public partial class MsmCommonChange
    {
        [Key]
        [Column("COMMON_DIV")]
        [StringLength(8)]
        public string CommonDiv { get; set; } = null!;
        [Key]
        [Column("COMMON_CD")]
        [StringLength(8)]
        public string CommonCd { get; set; } = null!;
        [Column("VALUE1")]
        [StringLength(50)]
        public string? Value1 { get; set; }
        [Column("VALUE2")]
        [StringLength(50)]
        public string? Value2 { get; set; }
        [Column("VALUE3")]
        [StringLength(50)]
        public string? Value3 { get; set; }
        [Column("VALUE4")]
        [StringLength(50)]
        public string? Value4 { get; set; }
        [Column("VALUE5")]
        [StringLength(50)]
        public string? Value5 { get; set; }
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
