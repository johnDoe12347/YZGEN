using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtssCode
    {
        /// <summary>
        /// データ種別
        /// </summary>
        public string DataKind { get; set; } = null!;
        /// <summary>
        /// コード
        /// </summary>
        public string Code { get; set; } = null!;
        /// <summary>
        /// コード名称
        /// </summary>
        public string? CodeName { get; set; }
        /// <summary>
        /// バックカラー
        /// </summary>
        public decimal? BackgroundRgb { get; set; }
        /// <summary>
        /// フォントカラー
        /// </summary>
        public decimal? FontRgb { get; set; }
        public string? Comments { get; set; }
        public string? Element1 { get; set; }
        public string? Element2 { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
