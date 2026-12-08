using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// アロケーションエリア確保制限内容情報
    /// </summary>
    public partial class CtscRestrainBayClass
    {
        /// <summary>
        /// 確保禁止内容
        /// </summary>
        public decimal RestrainBayClass { get; set; }
        /// <summary>
        /// 確保禁止内容名
        /// </summary>
        public string? RestrainBayClassNm { get; set; }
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
