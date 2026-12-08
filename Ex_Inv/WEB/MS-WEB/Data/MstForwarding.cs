using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MST_FORWARDING")]
    public partial class MstForwarding
    {
        [Key]
        [Column("FORWARDING_ID")]
        public int ForwardingId { get; set; }
        [Column("FORWARDING_NO")]
        [StringLength(35)]
        public string? ForwardingNo { get; set; }
        [Column("OPERATOR_CD")]
        [StringLength(5)]
        public string? OperatorCd { get; set; }
        [Column("OPERATOR_NM_JPN")]
        [StringLength(50)]
        public string? OperatorNmJpn { get; set; }
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string? ShippingCd { get; set; }
        [Column("SHIPPING_NM_JPN")]
        [StringLength(50)]
        public string? ShippingNmJpn { get; set; }
        [Column("VESSEL_CD")]
        [StringLength(5)]
        public string? VesselCd { get; set; }
        [Column("VESSEL_NM_JPN")]
        [StringLength(50)]
        public string? VesselNmJpn { get; set; }
        [Column("VOYAGE_NO")]
        [StringLength(11)]
        public string? VoyageNo { get; set; }
        [Column("FORWARDING_DIV")]
        public int? ForwardingDiv { get; set; }
        [Column("FORWARDING_FROM")]
        [StringLength(30)]
        public string? ForwardingFrom { get; set; }
        [Column("FORWARDING_TO")]
        [StringLength(30)]
        public string? ForwardingTo { get; set; }
        [Column("FORWARDING_DATE", TypeName = "timestamp without time zone")]
        public DateTime? ForwardingDate { get; set; }
        [Column("DS_SERVICE_CD")]
        [StringLength(10)]
        public string? DsServiceCd { get; set; }
        [Column("LD_SERVICE_CD")]
        [StringLength(10)]
        public string? LdServiceCd { get; set; }
        [Column("REMARKS")]
        [StringLength(100)]
        public string? Remarks { get; set; }
        [Column("REMARKS_ADD")]
        [StringLength(100)]
        public string? RemarksAdd { get; set; }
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