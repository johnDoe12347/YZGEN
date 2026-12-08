using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmBit
    {
        public int BitNo { get; set; }
        public int DistanceFromPreviousBit { get; set; }
        public int DistanceFromZero { get; set; }
        public string DistanceUnit { get; set; } = null!;
    }
}
