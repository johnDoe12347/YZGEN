using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmCustomsOffice
    {
        public int CustomCd { get; set; }
        public string? CustomSnJpn { get; set; }
        public string? CustomNmJpn { get; set; }
        public string? CustomRn { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
