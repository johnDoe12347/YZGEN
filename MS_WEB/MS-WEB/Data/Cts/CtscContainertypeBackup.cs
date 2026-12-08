using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtscContainertypeBackup
    {
        public string ContainertypeCd { get; set; } = null!;
        public string? ContainertypeNm { get; set; }
        public string Height { get; set; } = null!;
        public string Wide { get; set; } = null!;
        public decimal VpBackgroundRgb { get; set; }
        public decimal VpFontRgb { get; set; }
        public decimal VpRegistry { get; set; }
        public decimal YpBackgroundRgb { get; set; }
        public decimal YpFontRgb { get; set; }
        public decimal YpRegistry { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
