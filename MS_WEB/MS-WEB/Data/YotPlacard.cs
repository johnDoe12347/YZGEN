using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class YotPlacard
    {
        public string GateDt { get; set; } = null!;
        public string? PlacardNo { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
