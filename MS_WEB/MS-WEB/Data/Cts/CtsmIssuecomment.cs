using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 作業命令コメント
    /// </summary>
    public partial class CtsmIssuecomment
    {
        /// <summary>
        /// 画面並び順
        /// </summary>
        public decimal CommentId { get; set; }
        /// <summary>
        /// 登録ユーザID
        /// </summary>
        public string? UserId { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string Comments { get; set; } = null!;
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
