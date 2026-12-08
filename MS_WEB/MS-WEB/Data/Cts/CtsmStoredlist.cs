using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// STORED情報
    /// </summary>
    public partial class CtsmStoredlist
    {
        /// <summary>
        /// STORED名
        /// </summary>
        public string StoredName { get; set; } = null!;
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
