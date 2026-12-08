using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 配車、アラーム発報用可変基準時間管理
    /// </summary>
    public partial class CtstWorkBaseTime
    {
        /// <summary>
        /// 可変基準時間(秒)
        /// </summary>
        public decimal BaseTime { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime? UpdateDt { get; set; }
    }
}
