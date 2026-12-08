using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// エラーメッセージ管理
    /// </summary>
    public partial class CtscErrcd
    {
        /// <summary>
        /// エラーコード
        /// </summary>
        public string ErrCd { get; set; } = null!;
        /// <summary>
        /// エラーメッセージ
        /// </summary>
        public string? ErrMsg { get; set; }
        /// <summary>
        /// エラー原因
        /// </summary>
        public string? Cause { get; set; }
        /// <summary>
        /// 対処方法
        /// </summary>
        public string? Solition { get; set; }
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
