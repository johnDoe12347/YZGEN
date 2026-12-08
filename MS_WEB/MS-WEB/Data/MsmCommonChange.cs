using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmCommonChange
    {
        public string CommonDiv { get; set; } = null!;
        public string CommonCd { get; set; } = null!;
        public string? Value1 { get; set; }
        public string? Value2 { get; set; }
        public string? Value3 { get; set; }
        public string? Value4 { get; set; }
        public string? Value5 { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
