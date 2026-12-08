using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CstostContainerHist
    {
        public long Seq { get; set; }
        public string ContainerNo { get; set; } = null!;
        public string ContainerSize { get; set; } = null!;
        public string? ContainerOriginalSize { get; set; }
        public string ContainerType { get; set; } = null!;
        public string ContainerHeight { get; set; } = null!;
        public string? ContainerMaterial { get; set; }
        public string? UpdateContainerNo { get; set; }
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
