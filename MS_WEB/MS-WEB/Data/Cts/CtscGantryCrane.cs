using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// ガントリークレーンコード
    /// </summary>
    public partial class CtscGantryCrane
    {
        /// <summary>
        /// ガントリークレーンコード
        /// </summary>
        public decimal Code { get; set; }
        /// <summary>
        /// ガントリークレーン名称
        /// </summary>
        public string Name { get; set; } = null!;
        /// <summary>
        /// 背景色
        /// </summary>
        public decimal BackColor { get; set; }
        /// <summary>
        /// 前景色
        /// </summary>
        public decimal ForeColor { get; set; }
        /// <summary>
        /// 表示順
        /// </summary>
        public decimal? DispIndex { get; set; }
        /// <summary>
        /// 備考
        /// </summary>
        public string? Remarks { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
