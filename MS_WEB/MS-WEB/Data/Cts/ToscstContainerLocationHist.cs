using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class ToscstContainerLocationHist
    {
        public long Seq { get; set; }
        public string ContainerNo { get; set; } = null!;
        public string BerthId { get; set; } = null!;
        public string Location { get; set; } = null!;
        public int StoragestatusCd { get; set; }
        public string Lane { get; set; } = null!;
        public int Bay { get; set; }
        public int RowNo { get; set; }
        public int Tier { get; set; }
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
