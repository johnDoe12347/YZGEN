using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmRoute
    {
        public string RoutesCd { get; set; } = null!;
        public string? RoutesNm { get; set; }
        public string? BackColor { get; set; }
        public string? TextColor { get; set; }
        public string ShippingCd { get; set; } = null!;
        public string? OperatorCd { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
