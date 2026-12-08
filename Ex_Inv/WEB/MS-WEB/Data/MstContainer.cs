using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MST_CONTAINER")]
    public partial class MstContainer
    {
        [Key]
        [Column("CONTAINER_INFO_ID")]
        public int ContainerInfoId { get; set; }
        [Column("CONTAINER_NO")]
        [StringLength(14)]
        public string? ContainerNo { get; set; }
        [Column("CONTAINER_SIZE")]
        [StringLength(2)]
        public string? ContainerSize { get; set; }
        [Column("CONTAINER_TYPE")]
        [StringLength(4)]
        public string? ContainerType { get; set; }
        [Column("CONTAINER_HEIGHT")]
        [StringLength(2)]
        public string? ContainerHeight { get; set; }
        [Column("PORT_SCHEDULE_ID")]
        public int? PortScheduleId { get; set; }
        [Column("BL_ID")]
        public int? BlId { get; set; }
        [Column("BOOKING_ID")]
        public int? BookingId { get; set; }
        [Column("FORWARDING_ID")]
        public int? ForwardingId { get; set; }
        [Column("INSPECTION_ID")]
        public int? InspectionId { get; set; }
        [Column("CLEARANCE_ID")]
        public int? ClearanceId { get; set; }
        [Column("FREIGHTFORM_CD")]
        [StringLength(3)]
        public string? FreightformCd { get; set; }
        [Column("GROSS_WEIGHT")]
        [Precision(9, 3)]
        public decimal? GrossWeight { get; set; }
        [Column("CARGO_WEIGHT")]
        [Precision(9, 3)]
        public decimal? CargoWeight { get; set; }
        [Column("CLASS")]
        [StringLength(5)]
        public string? Class { get; set; }
        [Column("IMP_OR_EXP")]
        public int? ImpOrExp { get; set; }
        [Column("VOYAGE_NO")]
        [StringLength(11)]
        public string? VoyageNo { get; set; }
        [Column("ROUTES_CD")]
        [StringLength(10)]
        public string? RoutesCd { get; set; }
        [Column("DEPARTURE")]
        [StringLength(30)]
        public string? Departure { get; set; }
        [Column("POT")]
        [StringLength(5)]
        public string? Pot { get; set; }
        [Column("POL")]
        [StringLength(5)]
        public string? Pol { get; set; }
        [Column("POD")]
        [StringLength(5)]
        public string? Pod { get; set; }
        [Column("PLACARD_NO")]
        public int? PlacardNo { get; set; }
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
        [Column("CARRIER_JP")]
        [StringLength(50)]
        public string? CarrierJp { get; set; }
        [Column("MOVEMENT")]
        [StringLength(30)]
        public string? Movement { get; set; }
        [Column("TRANSPORTATION_DESTINATION")]
        [StringLength(50)]
        public string? TransportationDestination { get; set; }
        [Column("YARD_LOCATION")]
        [StringLength(12)]
        public string? YardLocation { get; set; }
        [Column("RETURN_PLACE_CD")]
        [StringLength(5)]
        public string? ReturnPlaceCd { get; set; }
        [Column("RETURN_PREPLACE")]
        [StringLength(50)]
        public string? ReturnPreplace { get; set; }
        [Column("FINAL_DESTINATION_CD")]
        [StringLength(5)]
        public string? FinalDestinationCd { get; set; }
        [Column("DEST_NM")]
        [StringLength(6)]
        public string? DestNm { get; set; }
        [Column("MOVEMENT_PLACE_CD")]
        [StringLength(5)]
        public string? MovementPlaceCd { get; set; }
        [Column("LD_CY")]
        [StringLength(30)]
        public string? LdCy { get; set; }
        [Column("BERTH_CD")]
        [StringLength(5)]
        public string? BerthCd { get; set; }
        [Column("MANAGEMENT_FLG")]
        public int? ManagementFlg { get; set; }
        [Column("PACKAGE_CD")]
        [StringLength(2)]
        public string? PackageCd { get; set; }
        [Column("PACKAGE_NM")]
        [StringLength(20)]
        public string? PackageNm { get; set; }
        [Column("OVER_WIDE_LEFT")]
        public int? OverWideLeft { get; set; }
        [Column("OVER_WIDE_RIGHT")]
        public int? OverWideRight { get; set; }
        [Column("OVER_LENGTH_FRONT")]
        public int? OverLengthFront { get; set; }
        [Column("OVER_LENGTH_AFTER")]
        public int? OverLengthAfter { get; set; }
        [Column("OVER_TOP")]
        public int? OverTop { get; set; }
        [Column("OVER_SIZE_FLG")]
        public int? OverSizeFlg { get; set; }
        [Column("REF_FLG")]
        public int? RefFlg { get; set; }
        [Column("SET_REEFER_TEMP")]
        [StringLength(8)]
        public string? SetReeferTemp { get; set; }
        [Column("SET_REEFER_UNIT")]
        public int? SetReeferUnit { get; set; }
        [Column("CURRENT_REEFER_TEMP")]
        [StringLength(8)]
        public string? CurrentReeferTemp { get; set; }
        [Column("CURRENT_REEFER_UNIT")]
        public int? CurrentReeferUnit { get; set; }
        [Column("POWER_PLUG")]
        public int? PowerPlug { get; set; }
        [Column("PACKUNIT_ID")]
        public int? PackunitId { get; set; }
        [Column("SP_VAN_FLG")]
        public int? SpVanFlg { get; set; }
        [Column("AS_DRY_FLG")]
        public int? AsDryFlg { get; set; }
        [Column("IS_SOC")]
        public bool? IsSoc { get; set; }
        [Column("IDNOTIFY_NO")]
        [StringLength(2)]
        public string? IdnotifyNo { get; set; }
        [Column("FTD_FLG")]
        public int? FtdFlg { get; set; }
        [Column("FTD_SEAL")]
        [StringLength(15)]
        public string? FtdSeal { get; set; }
        [Column("PTI_DATE", TypeName = "timestamp without time zone")]
        public DateTime? PtiDate { get; set; }
        [Column("PLUG_RMK")]
        [StringLength(8)]
        public string? PlugRmk { get; set; }
        [Column("PLUG_TIME", TypeName = "timestamp without time zone")]
        public DateTime? PlugTime { get; set; }
        [Column("LCL_FCL")]
        [StringLength(3)]
        public string? LclFcl { get; set; }
        [Column("REMARKS")]
        [StringLength(100)]
        public string? Remarks { get; set; }
        [Column("PTI")]
        [StringLength(5)]
        public string? Pti { get; set; }
        [Column("GATE_REMARK")]
        [StringLength(80)]
        public string? GateRemark { get; set; }
        [Column("CONTAINER_REMARK")]
        [StringLength(13)]
        public string? ContainerRemark { get; set; }
        [Column("CHART_FLG")]
        public int? ChartFlg { get; set; }
        [Column("CHART_TAKEOFF")]
        public int? ChartTakeoff { get; set; }
        [Column("VENTILATOR_OPENING_DIV")]
        [StringLength(1)]
        public string? VentilatorOpeningDiv { get; set; }
        [Column("VENT_OPEN_RATE")]
        public int? VentOpenRate { get; set; }
        [Column("AMOUNT_OF_VENTILATION")]
        [StringLength(10)]
        public string? AmountOfVentilation { get; set; }
        [Column("RANK_CD")]
        [StringLength(2)]
        public string? RankCd { get; set; }
        [Column("SPECIAL_REMARKS_CD")]
        [StringLength(5)]
        public string? SpecialRemarksCd { get; set; }
        [Column("PRECOOL")]
        public int? Precool { get; set; }
        [Column("VAN_FLG")]
        public int? VanFlg { get; set; }
        [Column("HS_CD")]
        [StringLength(10)]
        public string? HsCd { get; set; }
        [Column("BL_DIVISION")]
        public int? BlDivision { get; set; }
        [Column("DANGER_FLG")]
        public int? DangerFlg { get; set; }
        [Column("DANGER_IMDG1")]
        [StringLength(3)]
        public string? DangerImdg1 { get; set; }
        [Column("DANGER_IMDG2")]
        [StringLength(3)]
        public string? DangerImdg2 { get; set; }
        [Column("DANGER_IMDG3")]
        [StringLength(3)]
        public string? DangerImdg3 { get; set; }
        [Column("DANGER_IMDG4")]
        [StringLength(3)]
        public string? DangerImdg4 { get; set; }
        [Column("DANGER_IMDG5")]
        [StringLength(3)]
        public string? DangerImdg5 { get; set; }
        [Column("DANGER_UN1")]
        [StringLength(4)]
        public string? DangerUn1 { get; set; }
        [Column("DANGER_UN2")]
        [StringLength(4)]
        public string? DangerUn2 { get; set; }
        [Column("DANGER_UN3")]
        [StringLength(4)]
        public string? DangerUn3 { get; set; }
        [Column("DANGER_UN4")]
        [StringLength(4)]
        public string? DangerUn4 { get; set; }
        [Column("DANGER_UN5")]
        [StringLength(4)]
        public string? DangerUn5 { get; set; }
        [Column("SEAL_MODIFY_FLG")]
        public int? SealModifyFlg { get; set; }
        [Column("SEAL1")]
        [StringLength(15)]
        public string? Seal1 { get; set; }
        [Column("SEAL2")]
        [StringLength(15)]
        public string? Seal2 { get; set; }
        [Column("SEAL3")]
        [StringLength(15)]
        public string? Seal3 { get; set; }
        [Column("SEAL4")]
        [StringLength(15)]
        public string? Seal4 { get; set; }
        [Column("SEAL5")]
        [StringLength(15)]
        public string? Seal5 { get; set; }
        [Column("SEAL6")]
        [StringLength(15)]
        public string? Seal6 { get; set; }
        [Column("RESEAL1")]
        [StringLength(15)]
        public string? Reseal1 { get; set; }
        [Column("RESEAL2")]
        [StringLength(15)]
        public string? Reseal2 { get; set; }
        [Column("RESEAL3")]
        [StringLength(15)]
        public string? Reseal3 { get; set; }
        [Column("RESEAL4")]
        [StringLength(15)]
        public string? Reseal4 { get; set; }
        [Column("RESEAL5")]
        [StringLength(15)]
        public string? Reseal5 { get; set; }
        [Column("RESEAL6")]
        [StringLength(15)]
        public string? Reseal6 { get; set; }
        [Column("RESEAL_REASON1")]
        [StringLength(15)]
        public string? ResealReason1 { get; set; }
        [Column("RESEAL_REASON2")]
        [StringLength(15)]
        public string? ResealReason2 { get; set; }
        [Column("RESEAL_REASON3")]
        [StringLength(15)]
        public string? ResealReason3 { get; set; }
        [Column("RESEAL_REASON4")]
        [StringLength(15)]
        public string? ResealReason4 { get; set; }
        [Column("RESEAL_REASON5")]
        [StringLength(15)]
        public string? ResealReason5 { get; set; }
        [Column("RESEAL_REASON6")]
        [StringLength(15)]
        public string? ResealReason6 { get; set; }
        [Column("HAND_OVER_SEAL_NO1")]
        [StringLength(15)]
        public string? HandOverSealNo1 { get; set; }
        [Column("HAND_OVER_SEAL_NO2")]
        [StringLength(15)]
        public string? HandOverSealNo2 { get; set; }
        [Column("HAND_OVER_SEAL_NO3")]
        [StringLength(15)]
        public string? HandOverSealNo3 { get; set; }
        [Column("ADMINISTRATOR_CHANGE")]
        public int? AdministratorChange { get; set; }
        [Column("REEXPORT_PERMISSION_DATE", TypeName = "timestamp without time zone")]
        public DateTime? ReexportPermissionDate { get; set; }
        [Column("REEXPORT_PERMISSION_NO")]
        [StringLength(20)]
        public string? ReexportPermissionNo { get; set; }
        [Column("REEXPORT_PERMISSION_OPERATOR_CD")]
        [StringLength(5)]
        public string? ReexportPermissionOperatorCd { get; set; }
        [Column("FACTS_OF_DOMESTIC_TRANSPORT_EXISTS")]
        public bool? FactsOfDomesticTransportExists { get; set; }
        [Column("INVENTORY_STATUS")]
        [StringLength(4)]
        public string? InventoryStatus { get; set; }
        [Column("PICKUP_PLACE_CD")]
        [StringLength(5)]
        public string? PickupPlaceCd { get; set; }
        [Column("PRE_EMPLACEMENT_DATE", TypeName = "timestamp without time zone")]
        public DateTime? PreEmplacementDate { get; set; }
        [Column("LIST_NO")]
        [StringLength(20)]
        public string? ListNo { get; set; }
        [Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        [Column("LAST_UPDATED_BY_CD")]
        [StringLength(256)]
        public string? LastUpdatedByCd { get; set; }
        [Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        [Column("UPDATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? UpdateDt { get; set; }
        [Column("DELIVERY")]
        [StringLength(5)]
        public string? Delivery { get; set; }
        [Column("ADMINCHANGE_NOTIFICATION_NO")]
        [StringLength(11)]
        public string? AdminchangeNotificationNo { get; set; }
        [Column("ADMINCHANGE_OUTPUT_DATE", TypeName = "timestamp without time zone")]
        public DateTime? AdminchangeOutputDate { get; set; }

        public List<MstBl> Bls { get; set; } = new List<MstBl>();

        public MstContainer Clone()
        {
            return MemberwiseClone() as MstContainer;
        }

        public bool Equals(MstContainer other)
        {
            if (other is null)
                return false;

            return this.ContainerInfoId == other.ContainerInfoId;
        }

        public override bool Equals(object obj)
        {
            if (obj is null) return false;
            return Equals(obj as MstContainer);
        }

        public override int GetHashCode()
        {
            return (ContainerInfoId).GetHashCode();
        }
    }
}
