using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_ROUTES")]
    public partial class MsmRoute
    {
        [Key]
        [Column("ROUTES_CD")]
        [StringLength(10)]
        public string RoutesCd { get; set; } = null!;
        [Column("ROUTES_NM")]
        [StringLength(20)]
        public string? RoutesNm { get; set; }
        [Column("BACK_COLOR")]
        [StringLength(7)]
        public string? BackColor { get; set; }
        [Column("TEXT_COLOR")]
        [StringLength(7)]
        public string? TextColor { get; set; }
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string? ShippingCd { get; set; }
        [Column("OPERATOR_CD")]
        [StringLength(5)]
        public string? OperatorCd { get; set; }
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
