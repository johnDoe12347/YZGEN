using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtsvYardNewest
    {
        public string BerthId { get; set; } = null!;
        public string TerminalOperatorId { get; set; } = null!;
        public string Lane { get; set; } = null!;
        public decimal Bay { get; set; }
        public decimal RowNo { get; set; }
        public decimal Tire { get; set; }
        public decimal? Block { get; set; }
        public decimal? StorageAttribute { get; set; }
        public decimal? StorageControl { get; set; }
        public string? Location { get; set; }
        public decimal? StoragestatusCd { get; set; }
        public string? ContainerNo { get; set; }
        public string? OdrId { get; set; }
        public DateTime? SetDt { get; set; }
    }
}
