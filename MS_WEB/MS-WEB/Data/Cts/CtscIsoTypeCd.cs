using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// ISOコンテナタイプコード
    /// </summary>
    public partial class CtscIsoTypeCd
    {
        /// <summary>
        /// ISOコード文字列
        /// </summary>
        public string IsoTypeCd { get; set; } = null!;
        /// <summary>
        /// TOSコード文字列
        /// </summary>
        public string TosTypeCd { get; set; } = null!;
        /// <summary>
        /// 特徴
        /// </summary>
        public string? Characteristics { get; set; }
        /// <summary>
        /// 優先使用フラグ
        /// </summary>
        public decimal PriorityUsedFlag { get; set; }
        /// <summary>
        /// 備考
        /// </summary>
        public string? Remark { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
