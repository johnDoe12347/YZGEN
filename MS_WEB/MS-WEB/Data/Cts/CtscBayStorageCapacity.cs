using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// ベイ蔵置可能数コード
    /// </summary>
    public partial class CtscBayStorageCapacity
    {
        /// <summary>
        /// ベイ蔵置可能数コード
        /// </summary>
        public decimal Code { get; set; }
        /// <summary>
        /// ベイ蔵置可能数名称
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
