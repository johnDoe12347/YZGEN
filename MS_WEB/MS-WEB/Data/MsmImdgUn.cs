using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmImdgUn
    {
        public int ImdgUnDiv { get; set; }
        public string ImdgUnCd { get; set; } = null!;
        public string? ImdgUnNm { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
