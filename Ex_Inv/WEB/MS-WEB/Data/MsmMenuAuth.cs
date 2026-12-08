using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_MENU_AUTH")]
    public partial class MsmMenuAuth
    {
        [Key]
        [Column("SPECIFY_KIND")]
        public int SpecifyKind { get; set; }
        [Key]
        [Column("USE_CD")]
        [StringLength(256)]
        public string UseCd { get; set; } = null!;
        [Key]
        [Column("MENU_CD")]
        [StringLength(5)]
        public string MenuCd { get; set; } = null!;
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
