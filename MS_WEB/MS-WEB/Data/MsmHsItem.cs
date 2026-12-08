using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmHsItem
    {
        public string HsCd { get; set; } = null!;
        public string? CommodityNmEng { get; set; }
        public string? CommodityNmJpn { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
