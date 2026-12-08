using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 配車履歴管理テーブル
    /// </summary>
    public partial class CtstDispatchHist
    {
        /// <summary>
        /// 操作履歴管理用Index
        /// </summary>
        public decimal OperationIndex { get; set; }
        /// <summary>
        /// 同一作業履歴内のIndex
        /// </summary>
        public decimal HistoryIndex { get; set; }
        /// <summary>
        /// From/To種別(F:From,T:To)
        /// </summary>
        public string FromTo { get; set; } = null!;
        /// <summary>
        /// 備考
        /// </summary>
        public string? Note { get; set; }
        /// <summary>
        /// DBの更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
