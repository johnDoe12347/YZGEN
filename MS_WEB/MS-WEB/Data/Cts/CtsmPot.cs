using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtsmPot
    {
        /// <summary>
        /// POT名称
        /// </summary>
        public string Pot { get; set; } = null!;
        public string PortCd5digit { get; set; } = null!;
        public string? BackgroundRgb1 { get; set; }
        public string UpdateDt { get; set; } = null!;
    }
}
