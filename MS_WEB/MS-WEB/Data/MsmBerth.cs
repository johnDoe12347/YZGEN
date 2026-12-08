using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmBerth
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Length { get; set; }
        public string LengthUnit { get; set; } = null!;
        public int? WaterDepth { get; set; }
        public string? WaterDepthUnit { get; set; }
        public string? NaccsName { get; set; }
    }
}
