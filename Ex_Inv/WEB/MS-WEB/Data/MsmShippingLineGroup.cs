using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_SHIPPING_LINE_GROUPS")]
    public partial class MsmShippingLineGroup
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }
        [Column("MAIN_SHIPPING_LINE_CODE")]
        [StringLength(5)]
        public string MainShippingLineCode { get; set; } = null!;
        [Column("SUB_SHIPPING_LINE_CODE")]
        [StringLength(5)]
        public string SubShippingLineCode { get; set; } = null!;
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
