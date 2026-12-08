using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 統計情報取得した日
    /// </summary>
    public partial class CtstAnalyzeTbl
    {
        public string SuccessFlg { get; set; } = null!;
        /// <summary>
        /// 統計情報取得日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
