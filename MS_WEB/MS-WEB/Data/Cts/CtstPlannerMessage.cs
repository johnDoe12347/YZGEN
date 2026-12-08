using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// プランナー メッセージ
    /// </summary>
    public partial class CtstPlannerMessage
    {
        /// <summary>
        /// 発生日時
        /// </summary>
        public DateTime PlcreateDt { get; set; }
        /// <summary>
        /// フォーマット タイプ
        /// </summary>
        public decimal PlFormatClass { get; set; }
        /// <summary>
        /// メッセージ種別
        /// </summary>
        public decimal PlMessageClass { get; set; }
        /// <summary>
        /// メッセージ
        /// </summary>
        public string? PlMessage { get; set; }
    }
}
