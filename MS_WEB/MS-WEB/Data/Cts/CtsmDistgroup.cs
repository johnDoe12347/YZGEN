using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// DISTグループ
    /// </summary>
    public partial class CtsmDistgroup
    {
        /// <summary>
        /// DISTグループ
        /// </summary>
        public string Distgroup { get; set; } = null!;
        /// <summary>
        /// グループ名
        /// </summary>
        public string? DistgroupNm { get; set; }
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
