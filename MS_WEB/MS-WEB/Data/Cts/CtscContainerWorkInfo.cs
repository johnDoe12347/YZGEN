using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// コンテナ作業情報コード
    /// </summary>
    public partial class CtscContainerWorkInfo
    {
        /// <summary>
        /// コンテナ作業情報コード
        /// </summary>
        public decimal Code { get; set; }
        /// <summary>
        /// コンテナ作業情報名称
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
        /// 備考
        /// </summary>
        public string? Remarks { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
