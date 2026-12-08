using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 色パターン
    /// </summary>
    public partial class CtscColorPattern
    {
        /// <summary>
        /// 使用区分
        /// </summary>
        public string ColorClass { get; set; } = null!;
        /// <summary>
        /// 色情報のインデックス
        /// </summary>
        public decimal ColorIndex { get; set; }
        /// <summary>
        /// 色情報
        /// </summary>
        public decimal? ColorRgb { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
