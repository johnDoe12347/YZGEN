using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_CUSTOMS_OFFICES")]
    public partial class MsmCustomsOffice
    {
        [Key]
        [Column("CUSTOM_CD")]
        public int CustomCd { get; set; }
        [Column("CUSTOM_SN_JPN")]
        [StringLength(5)]
        public string? CustomSnJpn { get; set; }
        [Column("CUSTOM_NM_JPN")]
        [StringLength(10)]
        public string? CustomNmJpn { get; set; }
        [Column("CUSTOM_RN")]
        [StringLength(10)]
        public string? CustomRn { get; set; }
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
