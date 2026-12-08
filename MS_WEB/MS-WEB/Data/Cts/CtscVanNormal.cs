using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// VAN通常コード
    /// </summary>
    public partial class CtscVanNormal
    {
        /// <summary>
        /// VAN通常コード
        /// </summary>
        public decimal Code { get; set; }
        /// <summary>
        /// VAN通常名称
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
        /// 表示区分（1：VANPOOLMAPの入山/出山/共通山の凡例に表示する）
        /// </summary>
        public decimal? ShowFlag { get; set; }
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
