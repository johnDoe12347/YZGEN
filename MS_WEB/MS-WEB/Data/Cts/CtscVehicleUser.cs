using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 端末利用者コード
    /// </summary>
    public partial class CtscVehicleUser
    {
        /// <summary>
        /// 端末利用者コード
        /// </summary>
        public decimal UserFlg { get; set; }
        /// <summary>
        /// 端末利用者名（2014年02月時点では、RCのみ適用）
        /// </summary>
        public string? UserNm { get; set; }
    }
}
