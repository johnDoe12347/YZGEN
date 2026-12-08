using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmUser
    {
        public string UserCd { get; set; } = null!;
        public string? Password { get; set; }
        public string? UserNm { get; set; }
        public string? GroupCd { get; set; }
        public string? OperatorCd { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
