using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 確保方向情報
    /// </summary>
    public partial class CtscDiflg
    {
        /// <summary>
        /// 確保方向フラグ
        /// </summary>
        public decimal Diflg { get; set; }
        /// <summary>
        /// 確保方向名称
        /// </summary>
        public string? DiflgNm { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// DB更新日付
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
