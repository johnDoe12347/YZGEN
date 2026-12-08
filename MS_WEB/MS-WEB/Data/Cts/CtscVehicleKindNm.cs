using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 端末種別名称
    /// </summary>
    public partial class CtscVehicleKindNm
    {
        /// <summary>
        /// 端末種別名
        /// </summary>
        public string VehicleKindNm { get; set; } = null!;
        /// <summary>
        /// 端末種別コード
        /// </summary>
        public string VehicleKindCd { get; set; } = null!;
        /// <summary>
        /// YPにて、0:表示しない/1:表示する
        /// </summary>
        public decimal YpDispFlg { get; set; }
    }
}
