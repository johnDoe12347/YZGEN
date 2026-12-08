using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_SYSTEM_MENUS")]
    public partial class MsmSystemMenu
    {
        [Key]
        [Column("SYSTEM_CD")]
        [StringLength(5)]
        public string SystemCd { get; set; } = null!;
        [Column("SYSTEM_NM")]
        [StringLength(30)]
        public string? SystemNm { get; set; }
        [Column("ADMIN_CD")]
        [StringLength(16)]
        public string? AdminCd { get; set; }
        [Column("PASSWORD")]
        [StringLength(16)]
        public string? Password { get; set; }
        [Column("ADMIN_NM")]
        [StringLength(15)]
        public string? AdminNm { get; set; }
        [Column("VALUE1")]
        [StringLength(20)]
        public string? Value1 { get; set; }
        [Column("VALUE2")]
        [StringLength(20)]
        public string? Value2 { get; set; }
        [Column("VALUE3")]
        [StringLength(20)]
        public string? Value3 { get; set; }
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
