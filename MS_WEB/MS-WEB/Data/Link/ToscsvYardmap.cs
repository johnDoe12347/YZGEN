using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Link
{
    public partial class ToscsvYardmap
    {
        public string BerthId { get; set; } = null!;
        public string? Location { get; set; }
        public string Lane { get; set; } = null!;
        public decimal Bay { get; set; }
        public decimal RowNo { get; set; }
        public decimal Tier { get; set; }
        public decimal? StorageAttribute { get; set; }
        public decimal StoragestatusCd { get; set; }
        public string ContainerNo { get; set; } = null!;
        public DateTime UpdateDt { get; set; }
    }
}
