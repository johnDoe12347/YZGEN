using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CstostGateoutHist
    {
        public long Seq { get; set; }
        public string RegistrationId { get; set; } = null!;
        public string BerthId { get; set; } = null!;
        public string ContainerNo { get; set; } = null!;
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
