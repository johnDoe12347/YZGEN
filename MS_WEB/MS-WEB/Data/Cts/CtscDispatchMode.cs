using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 配車モード コードマスタ
    /// </summary>
    public partial class CtscDispatchMode
    {
        /// <summary>
        /// 配車モードコード
        /// </summary>
        public decimal ModeCode { get; set; }
        /// <summary>
        /// 配車モード名称
        /// </summary>
        public string? ModeName { get; set; }
        /// <summary>
        /// 背景色
        /// </summary>
        public decimal BackColor { get; set; }
        /// <summary>
        /// 前景色
        /// </summary>
        public decimal ForeColor { get; set; }
        /// <summary>
        /// DBの更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
