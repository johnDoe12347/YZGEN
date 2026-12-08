using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// ゲート作業状況
    /// </summary>
    public partial class CtstGateWorkStatus
    {
        /// <summary>
        /// 要求ゲート レーン番号
        /// </summary>
        public string? GateLaneNo { get; set; }
        /// <summary>
        /// IN/OUT 種別 1:IN ゲート,2:OUT ゲート
        /// </summary>
        public string InoutType { get; set; } = null!;
        /// <summary>
        /// 空/実種別 0:空,1:実
        /// </summary>
        public string FullEmptyType { get; set; } = null!;
        /// <summary>
        /// 開始/終了状態 0:終了,1:開始
        /// </summary>
        public string Status { get; set; } = null!;
        /// <summary>
        /// 通知済みフラグ 0:通知済み,1:未通知
        /// </summary>
        public decimal IndicateFlg { get; set; }
        /// <summary>
        /// DB更新日付
        /// </summary>
        public DateTime? UpdateDt { get; set; }
    }
}
