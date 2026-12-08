using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 車輌進入経路情報
    /// </summary>
    public partial class CtscApproachRamp
    {
        /// <summary>
        /// 車輌進入路
        /// </summary>
        public decimal ApproachRampCd { get; set; }
        /// <summary>
        /// 車輌進入路名称
        /// </summary>
        public string? ApproachRampNm { get; set; }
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
