using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmSystemMenu
    {
        public string SystemCd { get; set; } = null!;
        public string? SystemNm { get; set; }
        public string? AdminCd { get; set; }
        public string? Password { get; set; }
        public string? AdminNm { get; set; }
        public string? Value1 { get; set; }
        public string? Value2 { get; set; }
        public string? Value3 { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
