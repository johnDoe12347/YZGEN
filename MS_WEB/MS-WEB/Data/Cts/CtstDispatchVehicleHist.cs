using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 車両別配車履歴管理テーブル
    /// </summary>
    public partial class CtstDispatchVehicleHist
    {
        /// <summary>
        /// 操作履歴管理用Index
        /// </summary>
        public decimal OperationIndex { get; set; }
        /// <summary>
        /// From/To種別(F:From,T:To)
        /// </summary>
        public string FromTo { get; set; } = null!;
        /// <summary>
        /// 車両ID
        /// </summary>
        public string VehicleId { get; set; } = null!;
        /// <summary>
        /// 作業発生時の車両状態コード
        /// </summary>
        public decimal VehicleStatusCd { get; set; }
        /// <summary>
        /// 作業発生時のバースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// 作業発生時の車両位置
        /// </summary>
        public string PositionInfo { get; set; } = null!;
        /// <summary>
        /// 経路情報
        /// </summary>
        public string? Route { get; set; }
        /// <summary>
        /// 備考
        /// </summary>
        public string? Note { get; set; }
        /// <summary>
        /// DBの更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
