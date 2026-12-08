using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmDray
    {
        public string DrayCd { get; set; } = null!;
        public string? DrayNmJpn { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string? DrayNmEng { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
