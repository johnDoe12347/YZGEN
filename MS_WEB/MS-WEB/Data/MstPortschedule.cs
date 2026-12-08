using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstPortschedule
    {
        public MstPortschedule()
        {
            MstPortScheduleGantoryCranes = new HashSet<MstPortScheduleGantoryCrane>();
        }

        public int PortScheduleId { get; set; }
        public string? ShippingCd { get; set; }
        public string? VesselCd { get; set; }
        public string? CallSign { get; set; }
        public string? ImpVoyageNo { get; set; }
        public string? OperatorImpVoyageNo { get; set; }
        public string? LocalImpVoyageNo { get; set; }
        public string? BackColorImp { get; set; }
        public string? TextColorImp { get; set; }
        public string? ExpVoyageNo { get; set; }
        public string? OperatorExpVoyageNo { get; set; }
        public string? LocalExpVoyageNo { get; set; }
        public string? BackColorExp { get; set; }
        public string? TextColorExp { get; set; }
        public string? OperatorCd { get; set; }
        public string? PortOfCallCd { get; set; }
        public string? RoutesCd { get; set; }
        public string? PriorPortCd { get; set; }
        public string? NextPortCd { get; set; }
        public int? InnerFlg { get; set; }
        public bool? IsOffDock { get; set; }
        public int? MasterCooperationPortScheduleId { get; set; }
        public string? YardBlockId { get; set; }
        public string? BerthCd { get; set; }
        public int? BitNo { get; set; }
        public DateTime? Eta { get; set; }
        public DateTime? Etb { get; set; }
        public DateTime? WorkStartDt { get; set; }
        public DateTime? WorkEndDt { get; set; }
        public DateTime? Etd { get; set; }
        public int? BerthingDirection { get; set; }
        public int? StartBit { get; set; }
        public int? EndBit { get; set; }
        public string? Gc1 { get; set; }
        public string? Gc2 { get; set; }
        public string? Gc3 { get; set; }
        public DateTime? CyCutDate { get; set; }
        public DateTime? CyOpenDate { get; set; }
        public DateTime? WorkFinishDate { get; set; }
        public string? PodBranchNo { get; set; }
        public string? PodBranchNm { get; set; }
        public string? Remarks { get; set; }
        public int? NaccsProcessFlg { get; set; }
        public int? FinishedFlg { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public DateTime? EdiSendDt { get; set; }
        public int? BridgeBitMovingDirectionBit { get; set; }
        public int? BridgeBitMovingDistance { get; set; }
        public string? BridgeBitMovingDistanceUnit { get; set; }
        public DateTime? ActualTimeOfClearance { get; set; }
        public DateTime? ActualTimeOfUnberthing { get; set; }
        public DateTime? Atb { get; set; }
        public DateTime? EstimatedTimeOfClearance { get; set; }
        public DateTime? EstimatedTimeOfUnberthing { get; set; }
        public DateTime? HazardCyOpenDate { get; set; }
        public string? OriginalVoyNo { get; set; }
        public DateTime? ReeferCyOpenDate { get; set; }
        public DateTime? SignalDateTime { get; set; }
        public bool? GateIsFixed { get; set; }
        public bool? IsCanceled { get; set; }
        public bool? IsFixed { get; set; }
        public string? NaccsCd { get; set; }
        public DateTime? FixedGateTime { get; set; }
        public int? NormalGateId { get; set; }
        public int? ReeferGateId { get; set; }
        public DateTime? NaccsSendDt { get; set; }
        public int? ReqId { get; set; }

        public virtual ICollection<MstPortScheduleGantoryCrane> MstPortScheduleGantoryCranes { get; set; }
    }
}
