using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 作業予定操作タイプマスタ
    /// </summary>
    public partial class CtscOperationType
    {
        /// <summary>
        /// 操作タイプ
        /// </summary>
        public decimal OperationType { get; set; }
        /// <summary>
        /// 操作タイプ名称
        /// </summary>
        public string? OperationTypeName { get; set; }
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
