using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmDemurrageFreeTime
    {
        public int Id { get; set; }
        public string? RoutesCd { get; set; }
        public string ContainerType { get; set; } = null!;
        public int ApplicableLimitCount { get; set; }
        public int CalculationPointType { get; set; }
        public int Days { get; set; }
        public int DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public bool? CountsHolidays { get; set; }
        public bool? CountsSaturdays { get; set; }
        public bool? CountsSundays { get; set; }
        public string? PresetName { get; set; }
        public string? ShippingCd { get; set; }
    }
}
