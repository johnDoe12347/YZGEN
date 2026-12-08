using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// DISTコード
    /// </summary>
    public partial class CtscDist
    {
        /// <summary>
        /// DISTコード
        /// </summary>
        public string DistCd { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? DistNm { get; set; }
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
