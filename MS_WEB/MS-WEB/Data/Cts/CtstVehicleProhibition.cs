using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 車両走行禁止情報
    /// </summary>
    public partial class CtstVehicleProhibition
    {
        /// <summary>
        /// 車輌規制POSITION（LANE/BAY）
        /// </summary>
        public string ProhibitBayPosition { get; set; } = null!;
        /// <summary>
        /// ターミナルオペレーターＩＤ
        /// </summary>
        public string TerminalOperatorId { get; set; } = null!;
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
