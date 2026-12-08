using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// アロケーション制御情報
    /// </summary>
    public partial class CtswAllocateControl
    {
        /// <summary>
        /// 最終確保順番
        /// </summary>
        public decimal? LastSecuredTurn { get; set; }
        /// <summary>
        /// 最終確保方向フラグ
        /// </summary>
        public decimal? LastDiflg { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
