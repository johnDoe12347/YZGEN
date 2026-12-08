using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class ToscstGateoutAccFHist
    {
        public long Seq { get; set; }
        public string StatusCd { get; set; } = null!;
        public string ContainerNo { get; set; } = null!;
        public string? ContainerSize { get; set; }
        public string Location { get; set; } = null!;
        public int? ShiftingCount { get; set; }
        public string? TorailerLane { get; set; }
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
