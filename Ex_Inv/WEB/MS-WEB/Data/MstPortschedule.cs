using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace MS_WEB.Data
{
    [Table("MST_PORTSCHEDULE")]
    public partial class MstPortschedule
    {
        [Key]
        [Column("PORT_SCHEDULE_ID")]
        public int PortScheduleId { get; set; }
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string? ShippingCd { get; set; }
        [Column("VESSEL_CD")]
        [StringLength(5)]
        public string? VesselCd { get; set; }
        [Column("CALL_SIGN")]
        [StringLength(9)]
        public string? CallSign { get; set; }
        [Column("IMP_VOYAGE_NO")]
        [StringLength(11)]
        public string? ImpVoyageNo { get; set; }
        [Column("OPERATOR_IMP_VOYAGE_NO")]
        [StringLength(11)]
        public string? OperatorImpVoyageNo { get; set; }
        [Column("LOCAL_IMP_VOYAGE_NO")]
        [StringLength(15)]
        public string? LocalImpVoyageNo { get; set; }
        [Column("BACK_COLOR_IMP")]
        [StringLength(7)]
        public string? BackColorImp { get; set; }
        [Column("TEXT_COLOR_IMP")]
        [StringLength(7)]
        public string? TextColorImp { get; set; }
        [Column("EXP_VOYAGE_NO")]
        [StringLength(11)]
        public string? ExpVoyageNo { get; set; }
        [Column("OPERATOR_EXP_VOYAGE_NO")]
        [StringLength(11)]
        public string? OperatorExpVoyageNo { get; set; }
        [Column("LOCAL_EXP_VOYAGE_NO")]
        [StringLength(15)]
        public string? LocalExpVoyageNo { get; set; }
        [Column("BACK_COLOR_EXP")]
        [StringLength(7)]
        public string? BackColorExp { get; set; }
        [Column("TEXT_COLOR_EXP")]
        [StringLength(7)]
        public string? TextColorExp { get; set; }
        [Column("OPERATOR_CD")]
        [StringLength(5)]
        public string? OperatorCd { get; set; }
        [Column("PORT_OF_CALL_CD")]
        [StringLength(5)]
        public string? PortOfCallCd { get; set; }
        [Column("ROUTES_CD")]
        [StringLength(10)]
        public string? RoutesCd { get; set; }
        [Column("PRIOR_PORT_CD")]
        [StringLength(5)]
        public string? PriorPortCd { get; set; }
        [Column("NEXT_PORT_CD")]
        [StringLength(5)]
        public string? NextPortCd { get; set; }
        [Column("INNER_FLG")]
        public int? InnerFlg { get; set; }
        [Column("IS_OFF_DOCK")]
        public bool? IsOffDock { get; set; }
        [Column("MASTER_COOPERATION_PORT_SCHEDULE_ID")]
        public int? MasterCooperationPortScheduleId { get; set; }
        [Column("YARD_BLOCK_ID")]
        [StringLength(5)]
        public string? YardBlockId { get; set; }
        [Column("BERTH_CD")]
        [StringLength(5)]
        public string? BerthCd { get; set; }
        [Column("BIT_NO")]
        public int? BitNo { get; set; }
        [Column("ETA", TypeName = "timestamp without time zone")]
        public DateTime? Eta { get; set; }
        [Column("ETB", TypeName = "timestamp without time zone")]
        public DateTime? Etb { get; set; }
        [Column("WORK_START_DT", TypeName = "timestamp without time zone")]
        public DateTime? WorkStartDt { get; set; }
        [Column("WORK_END_DT", TypeName = "timestamp without time zone")]
        public DateTime? WorkEndDt { get; set; }
        [Column("ETD", TypeName = "timestamp without time zone")]
        public DateTime? Etd { get; set; }
        [Column("BERTHING_DIRECTION")]
        public int? BerthingDirection { get; set; }
        [Column("START_BIT")]
        public int? StartBit { get; set; }
        [Column("END_BIT")]
        public int? EndBit { get; set; }
        [Column("GC1")]
        [StringLength(3)]
        public string? Gc1 { get; set; }
        [Column("GC2")]
        [StringLength(3)]
        public string? Gc2 { get; set; }
        [Column("GC3")]
        [StringLength(3)]
        public string? Gc3 { get; set; }
        [Column("CY_CUT_DATE", TypeName = "timestamp without time zone")]
        public DateTime? CyCutDate { get; set; }
        [Column("CY_OPEN_DATE", TypeName = "timestamp without time zone")]
        public DateTime? CyOpenDate { get; set; }
        [Column("WORK_FINISH_DATE", TypeName = "timestamp without time zone")]
        public DateTime? WorkFinishDate { get; set; }
        [Column("POD_BRANCH_NO")]
        [StringLength(5)]
        public string? PodBranchNo { get; set; }
        [Column("POD_BRANCH_NM")]
        [StringLength(30)]
        public string? PodBranchNm { get; set; }
        [Column("REMARKS")]
        [StringLength(100)]
        public string? Remarks { get; set; }
        [Column("NACCS_PROCESS_FLG")]
        public int? NaccsProcessFlg { get; set; }
        [Column("FINISHED_FLG")]
        public int? FinishedFlg { get; set; }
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
