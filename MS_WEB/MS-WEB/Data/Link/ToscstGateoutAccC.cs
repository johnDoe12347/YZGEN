using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Link
{
    public partial class ToscstGateoutAccC
    {
        public long Seq { get; set; }
        public string StatusCd { get; set; } = null!;
        public string ContainerNo { get; set; } = null!;
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
