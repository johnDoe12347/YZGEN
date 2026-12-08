using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// エラーログテーブル
    /// </summary>
    public partial class CtstErrLog
    {
        /// <summary>
        /// シーケンス
        /// </summary>
        public decimal ErrSeq { get; set; }
        /// <summary>
        /// 業務名
        /// </summary>
        public string? OpNm { get; set; }
        /// <summary>
        /// エラーデータ
        /// </summary>
        public string? StdNm { get; set; }
        public string? ErrData { get; set; }
        /// <summary>
        /// エラーメッセージ
        /// </summary>
        public string? ErrMsg { get; set; }
        /// <summary>
        /// 処理発生日時
        /// </summary>
        public string? CreYmd { get; set; }
    }
}
