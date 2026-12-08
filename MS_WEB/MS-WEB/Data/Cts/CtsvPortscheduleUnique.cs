using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtsvPortscheduleUnique
    {
        public string BerthId { get; set; } = null!;
        public string VesselId { get; set; } = null!;
        public string DsVoyageNo { get; set; } = null!;
        public string LdVoyageNo { get; set; } = null!;
        public string? OrgnlContractorCd { get; set; }
        public string? VesselownerId { get; set; }
        public int? OndockFlg { get; set; }
        public int? OffdockFlg { get; set; }
        public int? TotalOndockFlg { get; set; }
        public int? TotalOffdockFlg { get; set; }
        public decimal? FixedFlg { get; set; }
        public DateTime? EtaDt { get; set; }
        public DateTime? EtdDt { get; set; }
        public DateTime? AtaDt { get; set; }
        public DateTime? AtdDt { get; set; }
        public DateTime? CyopenDt { get; set; }
        public DateTime? CycutDt { get; set; }
        public DateTime? CfscutDt { get; set; }
        public DateTime? LoadedDateDt { get; set; }
        public string? GateInCyNm { get; set; }
        public string? VesselSiyakuNm { get; set; }
        public string? FulsuNm { get; set; }
        public string? SpecialfreightNm { get; set; }
        public string? LoadingListCnt { get; set; }
        public string? HouseBitBerth { get; set; }
        public string? HouseBitPosition { get; set; }
        public string? AlongSideId { get; set; }
        public decimal? VesselWorkSts { get; set; }
        public decimal? VesselWorkEnd { get; set; }
        public decimal? VesselPlanSts { get; set; }
        public decimal? DischargingContainer20ftCnt { get; set; }
        public decimal? DischargingContainer40ftCnt { get; set; }
        public decimal? LoadingContainer20ftCnt { get; set; }
        public decimal? LoadingContainer40ftCnt { get; set; }
        public decimal? ShiftCel2cel20ftCnt { get; set; }
        public decimal? ShiftCel2cel40ftCnt { get; set; }
        public decimal? ShiftOnceland20ftCnt { get; set; }
        public decimal? ShiftOnceland40ftCnt { get; set; }
        public decimal? HandlingTotalsCnt { get; set; }
        public decimal? NumberOfGangCnt { get; set; }
        public string? GantryCraneId1 { get; set; }
        public string? GantryCraneId2 { get; set; }
        public string? GantryCraneId3 { get; set; }
        public string? GantryCraneId4 { get; set; }
        public string? GantryCraneId5 { get; set; }
        public DateTime? Gc1StartDt { get; set; }
        public DateTime? Gc1EndDt { get; set; }
        public DateTime? Gc2StartDt { get; set; }
        public DateTime? Gc2EndDt { get; set; }
        public DateTime? Gc3StartDt { get; set; }
        public DateTime? Gc3EndDt { get; set; }
        public DateTime? Gc4StartDt { get; set; }
        public DateTime? Gc4EndDt { get; set; }
        public string? Line { get; set; }
        public string? PortOfBefore { get; set; }
        public string? PortOfNextDestination { get; set; }
        public string? PortOfFinalDestination { get; set; }
        public decimal? CoastLineFlg { get; set; }
        public DateTime? CargohandlingStartDt { get; set; }
        public DateTime? CargohandlingEndDt { get; set; }
        public string? RemarkDischarge { get; set; }
        public string? RemarkLoading { get; set; }
        public string? RemarkVessel { get; set; }
        public string? Comments { get; set; }
        public decimal? DeleteFlg { get; set; }
        public string? BdlGrp { get; set; }
        public decimal? VesselStartSts { get; set; }
        public decimal? VesselDischargingSts { get; set; }
        public decimal? VesselLoadingSts { get; set; }
        public DateTime? DsEndDt { get; set; }
        public string? DisAreaBackcolor { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
