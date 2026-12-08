using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmMenuAuth
    {
        public int SpecifyKind { get; set; }
        public string UseCd { get; set; } = null!;
        public string MenuCd { get; set; } = null!;
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
