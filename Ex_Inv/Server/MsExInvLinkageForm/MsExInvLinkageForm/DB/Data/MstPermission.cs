using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class MstPermission : DbTableBase
    {
        //[Key]
        //[Column("PERMIT_ID")]
        public int PermitId { get; set; }
        //[Column("PORT_SCHEDULE_ID")]
        public int? PortScheduleId { get; set; }
        //[Column("CONTAINER_INFO_ID")]
        public int? ContainerInfoId { get; set; }
        //[Column("CONTAINER_NO")]
        //[StringLength(14)]
        public string ContainerNo { get; set; }
        //[Column("BL_ID")]
        public int? BlId { get; set; }
        //[Column("BL_NO")]
        //[StringLength(35)]
        public string BlNo { get; set; }
        //[Column("BOOKING_ID")]
        public int? BookingId { get; set; }
        //[Column("BOOKING_NO")]
        //[StringLength(35)]
        public string BookingNo { get; set; }
        //[Column("IMP_OR_EXP")]
        public int? ImpOrExp { get; set; }
        //[Column("EP_PERMIT_FLG")]
        public int? EpPermitFlg { get; set; }
        //[Column("PERMIT_TARIFF_NM")]
        //[StringLength(30)]
        public string PermitTariffNm { get; set; }
        //[Column("PERMIT_DATE", TypeName = "timestamp without time zone")]
        public DateTime? PermitDate { get; set; }
        //[Column("PERMIT_NO")]
        //[StringLength(11)]
        public string PermitNo { get; set; }
        //[Column("EXPORT_DECLARATION_NUMBER")]
        //[StringLength(8)]
        public string ExportDeclarationNumber { get; set; }
        //[Column("RE_EXPORT_PERIOD_FROM", TypeName = "timestamp without time zone")]
        public DateTime? ReExportPeriodFrom { get; set; }
        //[Column("RE_EXPORT_PERIOD_TO", TypeName = "timestamp without time zone")]
        public DateTime? ReExportPeriodTo { get; set; }
        //[Column("DELIVERY_DATE", TypeName = "timestamp without time zone")]
        public DateTime? DeliveryDate { get; set; }
        //[Column("APPLICATION_DATE", TypeName = "timestamp without time zone")]
        public DateTime? ApplicationDate { get; set; }
        //[Column("VAN_COUNT")]
        public int? VanCount { get; set; }
        //[Column("VAN_WEIGHT")]
        //[Precision(9, 3)]
        public decimal? VanWeight { get; set; }
        //[Column("VAN_CAPACITY")]
        //[Precision(9, 3)]
        public decimal? VanCapacity { get; set; }
        //[Column("ACL_COUNT")]
        public int? AclCount { get; set; }
        //[Column("ACL_WEIGHT")]
        //[Precision(9, 3)]
        public decimal? AclWeight { get; set; }
        //[Column("ACL_CAPACITY")]
        //[Precision(9, 3)]
        public decimal? AclCapacity { get; set; }
        //[Column("GATE_OUT_WHETHER_FLG")]
        public int? GateOutWhetherFlg { get; set; }
        //[Column("DO_PERMIT_FLG")]
        public int? DoPermitFlg { get; set; }
        //[Column("DO_STATE_FLG")]
        public int? DoStateFlg { get; set; }
        //[Column("DO_ID")]
        //[StringLength(10)]
        public string DoId { get; set; }
        //[Column("DO_DATE", TypeName = "timestamp without time zone")]
        public DateTime? DoDate { get; set; }
        //[Column("ICOLT_DIV")]
        public int? IcoltDiv { get; set; }
        //[Column("ICOLT_PERMIT_FLG")]
        public int? IcoltPermitFlg { get; set; }
        //[Column("ICOLT_STATE_FLG")]
        public int? IcoltStateFlg { get; set; }
        //[Column("ICOLT_PERMISSION_NO")]
        //[StringLength(8)]
        public string IcoltPermissionNo { get; set; }
        //[Column("ICOLT_PERMISSION_DATE", TypeName = "timestamp without time zone")]
        public DateTime? IcoltPermissionDate { get; set; }
        //[Column("ICOLT_PERIOD_FROM", TypeName = "timestamp without time zone")]
        public DateTime? IcoltPeriodFrom { get; set; }
        //[Column("ICOLT_PERIOD_TO", TypeName = "timestamp without time zone")]
        public DateTime? IcoltPeriodTo { get; set; }
        //[Column("OLT_COMBINED_STATE_FLG")]
        public int? OltCombinedStateFlg { get; set; }
        //[Column("OLT_COMBINED_PERMISSION_NO")]
        //[StringLength(8)]
        public string OltCombinedPermissionNo { get; set; }
        //[Column("OLT_COMBINED_PERMISSION_DATE", TypeName = "timestamp without time zone")]
        public DateTime? OltCombinedPermissionDate { get; set; }
        //[Column("INSPECTION_RETURN_STATE_FLG")]
        public int? InspectionReturnStateFlg { get; set; }
        //[Column("FREETIME_STATE_FLG")]
        public int? FreetimeStateFlg { get; set; }
        //[Column("FREETIME_FROM", TypeName = "timestamp without time zone")]
        public DateTime? FreetimeFrom { get; set; }
        //[Column("FREETIME_TO", TypeName = "timestamp without time zone")]
        public DateTime? FreetimeTo { get; set; }
        //[Column("FREETIME_PERIOD")]
        //[StringLength(8)]
        public string FreetimePeriod { get; set; }
        //[Column("INSPECTION_FEE_STATE_FLG")]
        public int? InspectionFeeStateFlg { get; set; }
        //[Column("GATE_OUT_FORBID_FLG")]
        public int? GateOutForbidFlg { get; set; }
        //[Column("GATE_OUT_FEE_STATE_FLG")]
        public int? GateOutFeeStateFlg { get; set; }
        //[Column("FORCED_OUT_STATE_FLG")]
        public int? ForcedOutStateFlg { get; set; }
        //[Column("DOC_VERIFICATION_FLG")]
        public int? DocVerificationFlg { get; set; }
        //[Column("MANAGEMENT_FLG")]
        public int? ManagementFlg { get; set; }
        //[Column("DS_LIST_DATE", TypeName = "timestamp without time zone")]
        public DateTime? DsListDate { get; set; }
        //[Column("DS_LIST_NO")]
        //[StringLength(11)]
        public string DsListNo { get; set; }
        //[Column("LD_LIST_DATE", TypeName = "timestamp without time zone")]
        public DateTime? LdListDate { get; set; }
        //[Column("LD_LIST_NO")]
        //[StringLength(11)]
        public string LdListNo { get; set; }
        //[Column("PICK_DT", TypeName = "timestamp without time zone")]
        public DateTime? PickDt { get; set; }
        //[Column("RECEPTION_DT", TypeName = "timestamp without time zone")]
        public DateTime? ReceptionDt { get; set; }
        //[Column("WORK_DATE", TypeName = "timestamp without time zone")]
        public DateTime? WorkDate { get; set; }
        //[Column("WORK_FINISH_DATE", TypeName = "timestamp without time zone")]
        public DateTime? WorkFinishDate { get; set; }
        //[Column("GATE_OUT_PLAN_DATE", TypeName = "timestamp without time zone")]
        public DateTime? GateOutPlanDate { get; set; }
        //[Column("GATE_OUT_DATE", TypeName = "timestamp without time zone")]
        public DateTime? GateOutDate { get; set; }
        //[Column("EMPLACEMENT_ENTRY_DATE", TypeName = "timestamp without time zone")]
        public DateTime? EmplacementEntryDate { get; set; }
        //[Column("GATE_IN_PLAN_DATE", TypeName = "timestamp without time zone")]
        public DateTime? GateInPlanDate { get; set; }
        //[Column("GATE_IN_DATE", TypeName = "timestamp without time zone")]
        public DateTime? GateInDate { get; set; }
        //[Column("EMPTY_GATE_IN_FLG")]
        public int? EmptyGateInFlg { get; set; }
        //[Column("DEMURRAGE_FROM", TypeName = "timestamp without time zone")]
        public DateTime? DemurrageFrom { get; set; }
        //[Column("DEMURRAGE_TO", TypeName = "timestamp without time zone")]
        public DateTime? DemurrageTo { get; set; }
        //[Column("DEMURRAGE_RECYCLE_FLG")]
        public int? DemurrageRecycleFlg { get; set; }
        //[Column("DEMURRAGE_DT", TypeName = "timestamp without time zone")]
        public DateTime? DemurrageDt { get; set; }
        //[Column("PICKUP_PLACE_CD")]
        //[StringLength(5)]
        public string PickupPlaceCd { get; set; }
        //[Column("TAKEOFFACCEPTANCE_NO")]
        //[StringLength(8)]
        public string TakeoffacceptanceNo { get; set; }
        //[Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        //[Column("FORWARDING_ID")]
        public int? ForwardingId { get; set; }
        //[Column("FORWARDING_NO")]
        //[StringLength(35)]
        public string ForwardingNo { get; set; }
        //[Column("LAST_UPDATED_BY_CD")]
        //[StringLength(256)]
        public string LastUpdatedByCd { get; set; }
        //[Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        //[Column("UPDATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? UpdateDt { get; set; }
    }
}
