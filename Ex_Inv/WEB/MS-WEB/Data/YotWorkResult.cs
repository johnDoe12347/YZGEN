using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("YOT_WORK_RESULT")]
    public partial class YotWorkResult
    {
        [Key]
        [Column("ORDER_ID")]
        public int OrderId { get; set; }
        [Column("WORK_SCHEDULE_ID")]
        public int? WorkScheduleId { get; set; }
        [Column("CONTAINER_NO")]
        [StringLength(14)]
        public string? ContainerNo { get; set; }
        [Column("CONTAINER_INFO_ID")]
        public int? ContainerInfoId { get; set; }
        [Column("CONTAINER_SIZE")]
        [StringLength(2)]
        public string? ContainerSize { get; set; }
        [Column("CONTAINER_TYPE")]
        [StringLength(4)]
        public string? ContainerType { get; set; }
        [Column("CONTAINER_HEIGHT")]
        [StringLength(2)]
        public string? ContainerHeight { get; set; }
        [Column("GROSS_WEIGHT")]
        [Precision(9, 3)]
        public decimal? GrossWeight { get; set; }
        [Column("FREIGHTFORM_CD")]
        [StringLength(3)]
        public string? FreightformCd { get; set; }
        [Column("WORK_START_DT", TypeName = "timestamp without time zone")]
        public DateTime? WorkStartDt { get; set; }
        [Column("WORK_END_DT", TypeName = "timestamp without time zone")]
        public DateTime? WorkEndDt { get; set; }
        [Column("REQUESTING_AGENCY_CD")]
        [StringLength(2)]
        public string? RequestingAgencyCd { get; set; }
        [Column("OPERATION_CD")]
        [StringLength(2)]
        public string? OperationCd { get; set; }
        [Column("WORK_PRIORITY")]
        [StringLength(1)]
        public string? WorkPriority { get; set; }
        [Column("LOCATION_FROM")]
        [StringLength(12)]
        public string? LocationFrom { get; set; }
        [Column("LOCATION_TO")]
        [StringLength(12)]
        public string? LocationTo { get; set; }
        [Column("CHASSIS_ALLOCATE_CD")]
        [StringLength(1)]
        public string? ChassisAllocateCd { get; set; }
        [Column("BERTH_CD")]
        [StringLength(5)]
        public string? BerthCd { get; set; }
        [Column("OPERATOR_CD")]
        [StringLength(5)]
        public string? OperatorCd { get; set; }
        [Column("SPECIAL_REMARKS_CD")]
        [StringLength(5)]
        public string? SpecialRemarksCd { get; set; }
        [Column("PLACARD_NO")]
        public int? PlacardNo { get; set; }
        [Column("VESSEL_CD")]
        [StringLength(5)]
        public string? VesselCd { get; set; }
        [Column("BOOKING_NO")]
        [StringLength(35)]
        public string? BookingNo { get; set; }
        [Column("BL_NO")]
        [StringLength(35)]
        public string? BlNo { get; set; }
        [Column("POD")]
        [StringLength(5)]
        public string? Pod { get; set; }
        [Column("DS_VOYAGE_NO")]
        [StringLength(11)]
        public string? DsVoyageNo { get; set; }
        [Column("LD_VOYAGE_NO")]
        [StringLength(11)]
        public string? LdVoyageNo { get; set; }
        [Column("VEHICLE_ID_FROM")]
        [StringLength(1)]
        public string? VehicleIdFrom { get; set; }
        [Column("VEHICLE_ID_TO")]
        [StringLength(1)]
        public string? VehicleIdTo { get; set; }
        [Column("SET_REEFER_TEMP")]
        [StringLength(8)]
        public string? SetReeferTemp { get; set; }
        [Column("POWERSUPPLY_FROM_SW")]
        public int? PowersupplyFromSw { get; set; }
        [Column("POWERSUPPLY_TO_SW")]
        public int? PowersupplyToSw { get; set; }
        [Column("OVERTIME_SW")]
        public int? OvertimeSw { get; set; }
        [Column("WASH_IN_FLG")]
        public int? WashInFlg { get; set; }
        [Column("INSPECTION_ID")]
        public int? InspectionId { get; set; }
        [Column("FF_CONTAINRE_NO")]
        [StringLength(13)]
        public string? FfContainreNo { get; set; }
        [Column("REPAIR_FLG")]
        public int? RepairFlg { get; set; }
        [Column("WORK_STATE_CD")]
        [StringLength(1)]
        public string? WorkStateCd { get; set; }
        [Column("CARGOHANDRING_ISSUE_CLASS")]
        [StringLength(3)]
        public string? CargohandringIssueClass { get; set; }
        [Column("WORK_ISSUED_DT", TypeName = "timestamp without time zone")]
        public DateTime? WorkIssuedDt { get; set; }
        [Column("EIR_NO")]
        [StringLength(15)]
        public string? EirNo { get; set; }
        [Column("REMARKS")]
        [StringLength(100)]
        public string? Remarks { get; set; }
        [Column("FORWARDING_NO")]
        [StringLength(35)]
        public string? ForwardingNo { get; set; }
        [Column("IS_REQUESTING_SENDING_EDIFACT")]
        public bool? IsRequestingSendingEdifact { get; set; }
        [Column("SENT_EDIFACT_AT", TypeName = "timestamp without time zone")]
        public DateTime? SentEdifactAt { get; set; }
        [Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        [Column("LAST_UPDATED_BY_CD")]
        [StringLength(256)]
        public string? LastUpdatedByCd { get; set; }
        [Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        [Column("UPDATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? UpdateDt { get; set; }
        [Column("TERMINAL_CD")]
        [StringLength(5)]
        public string? TerminalCd { get; set; }
        [Column("INVENTORY_STATUS_FROM")]
        [StringLength(4)]
        public string? InventoryStatusFrom { get; set; }
        [Column("INVENTORY_STATUS_TO")]
        [StringLength(4)]
        public string? InventoryStatusTo { get; set; }
        [Column("DAMAGE_SOUND_DIV")]
        [StringLength(1)]
        public string? DamageSoundDiv { get; set; }
        [Column("PREVIOUS_TERMINAL_CD")]
        [StringLength(5)]
        public string? PreviousTerminalCd { get; set; }
        [Column("NEXT_TERMINAL_CD")]
        [StringLength(5)]
        public string? NextTerminalCd { get; set; }
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string? ShippingCd { get; set; }
    }
}
