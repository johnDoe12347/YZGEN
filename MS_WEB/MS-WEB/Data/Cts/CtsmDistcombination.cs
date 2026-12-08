using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtsmDistcombination
    {
        public string Distgroup { get; set; } = null!;
        public string Dist { get; set; } = null!;
        public string? Comments { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
