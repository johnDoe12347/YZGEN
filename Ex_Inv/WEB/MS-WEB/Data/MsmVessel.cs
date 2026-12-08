using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_VESSELS")]
    public partial class MsmVessel
    {
        [Key]
        [Column("VESSEL_CD")]
        [StringLength(5)]
        public string VesselCd { get; set; } = null!;
        [Column("VESSEL_NM_ENG")]
        [StringLength(50)]
        public string? VesselNmEng { get; set; }
        [Column("VESSEL_NM_JPN")]
        [StringLength(50)]
        public string? VesselNmJpn { get; set; }
        [Column("VESSEL_RN_ENG")]
        [StringLength(20)]
        public string? VesselRnEng { get; set; }
        [Column("CALL_SIGN")]
        [StringLength(9)]
        public string? CallSign { get; set; }
        [Column("IMO_NO")]
        [StringLength(11)]
        public string? ImoNo { get; set; }
        [Column("NATIONALITY")]
        [StringLength(20)]
        public string? Nationality { get; set; }
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string? ShippingCd { get; set; }
        [Column("BACK_COLOR")]
        [StringLength(7)]
        public string? BackColor { get; set; }
        [Column("TEXT_COLOR")]
        [StringLength(7)]
        public string? TextColor { get; set; }
        [Column("LENGTH")]
        public int? Length { get; set; }
        [Column("BOW_TO_BRIDGE")]
        public int? BowToBridge { get; set; }
        [Column("GROSS_TONNAGE")]
        public int? GrossTonnage { get; set; }
        [Column("PURE_TONNAGE")]
        public int? PureTonnage { get; set; }
        [Column("INNER_FLG")]
        public int? InnerFlg { get; set; }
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
