using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class ToscstGateinHist
    {
        public long Seq { get; set; }
        public string StatusCd { get; set; } = null!;
        public string RegistrationId { get; set; } = null!;
        public string BerthId { get; set; } = null!;
        public string? GateLaneNo { get; set; }
        public string ContainerNo { get; set; } = null!;
        public string? PlacardNo { get; set; }
        public string? TrailerkindCd { get; set; }
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
