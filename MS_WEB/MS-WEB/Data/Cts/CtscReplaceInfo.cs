using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 積替えエリア設定情報
    /// </summary>
    public partial class CtscReplaceInfo
    {
        /// <summary>
        /// 積替えエリア色情報コード
        /// </summary>
        public string Code { get; set; } = null!;
        /// <summary>
        /// 積替えエリア色情報グループ
        /// </summary>
        public string GroupId { get; set; } = null!;
        /// <summary>
        /// 積替えエリア色情報名称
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
        /// 上限値
        /// </summary>
        public decimal UpperLimit { get; set; }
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
