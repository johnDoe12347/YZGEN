using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmDemurragePrice
    {
        public int Id { get; set; }
        public string? RoutesCd { get; set; }
        public string ContainerSize { get; set; } = null!;
        public string ContainerType { get; set; } = null!;
        public int ApplicableLimitDays { get; set; }
        public int UnitPrice { get; set; }
        public int DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string? PresetName { get; set; }
        public string? ShippingCd { get; set; }
    }
}
