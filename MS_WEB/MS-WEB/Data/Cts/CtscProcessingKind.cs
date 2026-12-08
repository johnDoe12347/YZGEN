using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 処理種別情報
    /// </summary>
    public partial class CtscProcessingKind
    {
        /// <summary>
        /// 処理種別コード
        /// </summary>
        public decimal ProcessingKindCd { get; set; }
        /// <summary>
        /// 処理種別コード名
        /// </summary>
        public string? ProcessingKindNm { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// DB更新日付
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
