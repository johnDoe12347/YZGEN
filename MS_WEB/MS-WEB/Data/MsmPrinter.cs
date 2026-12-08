using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmPrinter
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string IpAddress { get; set; } = null!;
        public bool IsDeleted { get; set; }
        public string CreatedUser { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string? UpdatedUser { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string PrinterNo { get; set; } = null!;
        public string PlacementLocation { get; set; } = null!;
    }
}
