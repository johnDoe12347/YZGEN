using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CstostPortscheduleHist
    {
        public long Seq { get; set; }
        public string BerthId { get; set; } = null!;
        public string VesselId { get; set; } = null!;
        public string? DsVoyageNo { get; set; }
        public string? LdVoyageNo { get; set; }
        public string OrgnlContractorCd { get; set; } = null!;
        public string VesselownerId { get; set; } = null!;
        public string? Line { get; set; }
        public string? PortOfBefore { get; set; }
        public string? PortOfNextDestination { get; set; }
        public string? PortOfFinalDestination { get; set; }
        public int CoastLineFlg { get; set; }
        public int FixedFlg { get; set; }
        public DateTime EtaDt { get; set; }
        public DateTime EtdDt { get; set; }
        public DateTime CargohandlingStartDt { get; set; }
        public DateTime? CargohandlingEndDt { get; set; }
        public DateTime CycutDt { get; set; }
        public DateTime CyopenDt { get; set; }
        public DateTime? CfscutDt { get; set; }
        public DateTime? LoadedDateDt { get; set; }
        public string? LoadingListCnt { get; set; }
        public string HouseBitPosition { get; set; } = null!;
        public string HouseBitBerth { get; set; } = null!;
        public string AlongSideId { get; set; } = null!;
        public int? NumberOfGangCnt { get; set; }
        public string? GantryCraneId1 { get; set; }
        public string? GantryCraneId2 { get; set; }
        public string? GantryCraneId3 { get; set; }
        public string? GantryCraneId4 { get; set; }
        public string? GantryCraneId5 { get; set; }
        public string? RemarkDischarge { get; set; }
        public string? RemarkLoading { get; set; }
        public string? RemarkVessel { get; set; }
        public string OndockFlg { get; set; } = null!;
        public string? UpdateBerthId { get; set; }
        public string? UpdateVesselId { get; set; }
        public string? UpdateDsVoyageNo { get; set; }
        public string? UpdateLdVoyageNo { get; set; }
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
