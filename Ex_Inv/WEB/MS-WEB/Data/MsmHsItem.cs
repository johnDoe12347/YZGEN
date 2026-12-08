using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_HS_ITEMS")]
    public partial class MsmHsItem
    {
        [Key]
        [Column("HS_CD")]
        [StringLength(10)]
        public string HsCd { get; set; } = null!;
        [Column("COMMODITY_NM_ENG")]
        [StringLength(100)]
        public string? CommodityNmEng { get; set; }
        [Column("COMMODITY_NM_JPN")]
        [StringLength(100)]
        public string? CommodityNmJpn { get; set; }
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
