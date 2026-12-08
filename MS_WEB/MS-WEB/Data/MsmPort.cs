using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmPort
    {
        public string PortCd { get; set; } = null!;
        public string? PortNm { get; set; }
        public string? UnLocode { get; set; }
        public string? BackColor { get; set; }
        public string? TextColor { get; set; }
        public int? PortOfCallFlg { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
