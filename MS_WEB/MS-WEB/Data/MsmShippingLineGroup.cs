using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmShippingLineGroup
    {
        public int Id { get; set; }
        public string MainShippingLineCode { get; set; } = null!;
        public string SubShippingLineCode { get; set; } = null!;
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
