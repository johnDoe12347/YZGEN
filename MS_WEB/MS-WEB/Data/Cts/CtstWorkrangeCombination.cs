using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 車輌作業範囲
    /// </summary>
    public partial class CtstWorkrangeCombination
    {
        /// <summary>
        /// 車輌ID
        /// </summary>
        public string VehicleId { get; set; } = null!;
        /// <summary>
        /// 車輌種別コード
        /// </summary>
        public string VehicleKindCd { get; set; } = null!;
        /// <summary>
        /// LANE
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// BAY
        /// </summary>
        public string Bay { get; set; } = null!;
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// 作業割当グループID
        /// </summary>
        public string WorkAssignmentGrpId { get; set; } = null!;
        /// <summary>
        /// 有効／無効
        /// </summary>
        public decimal QuotaExist { get; set; }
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
