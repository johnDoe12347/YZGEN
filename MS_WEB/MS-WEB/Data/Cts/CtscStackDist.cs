using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 蔵置識別情報
    /// </summary>
    public partial class CtscStackDist
    {
        /// <summary>
        /// 蔵置種別
        /// </summary>
        public decimal StackDistCd { get; set; }
        /// <summary>
        /// 蔵置種別名称
        /// </summary>
        public string StackDistNm { get; set; } = null!;
        /// <summary>
        /// 背景色
        /// </summary>
        public decimal BackColor { get; set; }
        /// <summary>
        /// 前景色
        /// </summary>
        public decimal ForeColor { get; set; }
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
