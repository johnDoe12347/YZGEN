using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CstostGateoutAccPHist
    {
        public long Seq { get; set; }
        public string PickupType { get; set; } = null!;
        public string PositioningNo { get; set; } = null!;
        public string OrgnlContractorCd { get; set; } = null!;
        public string VesselownerId { get; set; } = null!;
        public string RankCd { get; set; } = null!;
        public string ContainerSize { get; set; } = null!;
        public string ContainerType { get; set; } = null!;
        public string ContainerHeight { get; set; } = null!;
        public string ContainerNo { get; set; } = null!;
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
