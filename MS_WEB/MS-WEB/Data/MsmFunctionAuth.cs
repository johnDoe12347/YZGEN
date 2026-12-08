using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmFunctionAuth
    {
        public string UserCd { get; set; } = null!;
        public int FunctionCd { get; set; }
        public int AuthCd { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public MsmFunctionAuth Clone => (MsmFunctionAuth)MemberwiseClone();
    }
}
