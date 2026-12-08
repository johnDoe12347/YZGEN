using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// アロケーションエリア確保制限情報
    /// </summary>
    public partial class CtsmAllocateRestricted
    {
        /// <summary>
        /// 確保制限バースＩＤ
        /// </summary>
        public string RestrainBerthId { get; set; } = null!;
        /// <summary>
        /// 確保制限ヤードレーン
        /// </summary>
        public string RestrainLane { get; set; } = null!;
        /// <summary>
        /// 確保禁止ベイ
        /// </summary>
        public decimal RestrainBay { get; set; }
        /// <summary>
        /// 確保禁止内容
        /// </summary>
        public decimal? RestrainBayClass { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
