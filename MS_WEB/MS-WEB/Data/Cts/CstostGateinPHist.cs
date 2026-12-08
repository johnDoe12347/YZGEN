using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CstostGateinPHist
    {
        public long Seq { get; set; }
        public string? BerthId { get; set; }
        public string? GateLaneNo { get; set; }
        public string ContainerNo { get; set; } = null!;
        public string OrgnlContractorCd { get; set; } = null!;
        public string VesselownerId { get; set; } = null!;
        public string? VesselId { get; set; }
        public string? VoyNo { get; set; }
        public string ContainerSize { get; set; } = null!;
        public string ContainerType { get; set; } = null!;
        public string ContainerHeight { get; set; } = null!;
        public string? RankCd { get; set; }
        public string PositioningNo { get; set; } = null!;
        public string OperationkindCd { get; set; } = null!;
        public string AllocationFlag { get; set; } = null!;
        public string Location { get; set; } = null!;
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
