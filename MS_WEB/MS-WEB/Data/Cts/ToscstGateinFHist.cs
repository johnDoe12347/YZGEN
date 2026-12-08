using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class ToscstGateinFHist
    {
        public decimal Seq { get; set; }
        public string StatusCd { get; set; } = null!;
        public string ContainerNo { get; set; } = null!;
        public string AllocationFlag { get; set; } = null!;
        public string Location { get; set; } = null!;
        public decimal RecordStatus { get; set; }
        public decimal ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
