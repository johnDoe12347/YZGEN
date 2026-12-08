using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_IMDG_UN")]
    public partial class MsmImdgUn
    {
        [Key]
        [Column("IMDG_UN_DIV")]
        public int ImdgUnDiv { get; set; }
        [Key]
        [Column("IMDG_UN_CD")]
        [StringLength(4)]
        public string ImdgUnCd { get; set; } = null!;
        [Column("IMDG_UN_NM")]
        [StringLength(100)]
        public string? ImdgUnNm { get; set; }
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
