using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("YOT_EIR")]
    public partial class YotEir
    {
        [Key]
        [Column("EIR_NO")]
        [StringLength(15)]
        public string EirNo { get; set; } = null!;
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string? ShippingCd { get; set; }
        [Column("SHIPPING_NM_JPN")]
        [StringLength(50)]
        public string? ShippingNmJpn { get; set; }
        [Column("IN_OR_OUT")]
        [StringLength(3)]
        public string? InOrOut { get; set; }
        [Column("CONTAINER_STATE")]
        [StringLength(20)]
        public string? ContainerState { get; set; }
        [Column("CARRIER_JP")]
        [StringLength(50)]
        public string? CarrierJp { get; set; }
        [Column("MOVEMENT_PLACE_NM")]
        [StringLength(50)]
        public string? MovementPlaceNm { get; set; }
        [Column("GATE_IN_OUT_DT", TypeName = "timestamp without time zone")]
        public DateTime? GateInOutDt { get; set; }
        [Column("CONTAINER_NO")]
        [StringLength(14)]
        public string? ContainerNo { get; set; }
        [Column("CONTAINER_TYPE")]
        [StringLength(4)]
        public string? ContainerType { get; set; }
        [Column("CONTAINER_SIZE")]
        [StringLength(2)]
        public string? ContainerSize { get; set; }
        [Column("CONTAINER_HEIGHT")]
        [StringLength(2)]
        public string? ContainerHeight { get; set; }
        [Column("CONTAINER_MATERIAL_CD")]
        [StringLength(5)]
        public string? ContainerMaterialCd { get; set; }
        [Column("GROSS_WEIGHT")]
        [Precision(9, 3)]
        public decimal? GrossWeight { get; set; }
        [Column("SEAL1")]
        [StringLength(15)]
        public string? Seal1 { get; set; }
        [Column("SEAL2")]
        [StringLength(15)]
        public string? Seal2 { get; set; }
        [Column("SEAL3")]
        [StringLength(15)]
        public string? Seal3 { get; set; }
        [Column("RESEAL1")]
        [StringLength(15)]
        public string? Reseal1 { get; set; }
        [Column("RESEAL2")]
        [StringLength(15)]
        public string? Reseal2 { get; set; }
        [Column("RESEAL3")]
        [StringLength(15)]
        public string? Reseal3 { get; set; }
        [Column("IMO_NO")]
        [StringLength(11)]
        public string? ImoNo { get; set; }
        [Column("SET_REEFER_TEMP")]
        [StringLength(8)]
        public string? SetReeferTemp { get; set; }
        [Column("VESSEL_CD")]
        [StringLength(5)]
        public string? VesselCd { get; set; }
        [Column("VESSEL_NM_JPN")]
        [StringLength(50)]
        public string? VesselNmJpn { get; set; }
        [Column("VOYAGE_NO")]
        [StringLength(11)]
        public string? VoyageNo { get; set; }
        [Column("BOOKING_NO")]
        [StringLength(35)]
        public string? BookingNo { get; set; }
        [Column("BL_NO")]
        [StringLength(35)]
        public string? BlNo { get; set; }
        [Column("CONSIGNEE_NM")]
        [StringLength(50)]
        public string? ConsigneeNm { get; set; }
        [Column("POR")]
        [StringLength(5)]
        public string? Por { get; set; }
        [Column("POL")]
        [StringLength(5)]
        public string? Pol { get; set; }
        [Column("POD")]
        [StringLength(5)]
        public string? Pod { get; set; }
        [Column("FINAL_DESTINATION_CD")]
        [StringLength(5)]
        public string? FinalDestinationCd { get; set; }
        [Column("TRANSPORTATION_DESTINATION")]
        [StringLength(50)]
        public string? TransportationDestination { get; set; }
        [Column("RETURN_PREPLACE")]
        [StringLength(50)]
        public string? ReturnPreplace { get; set; }
        [Column("REMARKS_GATE")]
        [StringLength(100)]
        public string? RemarksGate { get; set; }
        [Column("REMARKS_DAMAGE_01")]
        [StringLength(250)]
        public string? RemarksDamage01 { get; set; }
        [Column("REMARKS_DAMAGE_02")]
        [StringLength(250)]
        public string? RemarksDamage02 { get; set; }
        [Column("REMARKS_DAMAGE_03")]
        [StringLength(250)]
        public string? RemarksDamage03 { get; set; }
        [Column("REMARKS_DAMAGE_04")]
        [StringLength(250)]
        public string? RemarksDamage04 { get; set; }
        [Column("REMARKS_DAMAGE_05")]
        [StringLength(250)]
        public string? RemarksDamage05 { get; set; }
        [Column("REMARKS_DAMAGE_06")]
        [StringLength(250)]
        public string? RemarksDamage06 { get; set; }
        [Column("REMARKS_DAMAGE_07")]
        [StringLength(250)]
        public string? RemarksDamage07 { get; set; }
        [Column("REMARKS_DAMAGE_08")]
        [StringLength(250)]
        public string? RemarksDamage08 { get; set; }
        [Column("REMARKS_DAMAGE_09")]
        [StringLength(250)]
        public string? RemarksDamage09 { get; set; }
        [Column("REMARKS_DAMAGE_10")]
        [StringLength(250)]
        public string? RemarksDamage10 { get; set; }
        [Column("BERTH_CD")]
        [StringLength(5)]
        public string? BerthCd { get; set; }
        [Column("YARD_LOCATION")]
        [StringLength(12)]
        public string? YardLocation { get; set; }
        [Column("USER_NM")]
        [StringLength(30)]
        public string? UserNm { get; set; }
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
