using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// プランナー メッセージ雛形
    /// </summary>
    public partial class CtsmPlannerMessage
    {
        /// <summary>
        /// フォーマット タイプ
        /// </summary>
        public decimal PlFormatClass { get; set; }
        /// <summary>
        /// メッセージ種別
        /// </summary>
        public decimal? PlMessageClass { get; set; }
        /// <summary>
        /// メッセージ フォーマット
        /// </summary>
        public string? PlMessageFormat { get; set; }
    }
}
