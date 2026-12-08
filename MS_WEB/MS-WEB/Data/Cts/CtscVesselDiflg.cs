using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 本船確保方向情報
    /// </summary>
    public partial class CtscVesselDiflg
    {
        /// <summary>
        /// 本船確保方向フラグ
        /// </summary>
        public decimal VesselDiflg { get; set; }
        /// <summary>
        /// 本船確保方向フラグ名
        /// </summary>
        public string? VesselDiflgNm { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
