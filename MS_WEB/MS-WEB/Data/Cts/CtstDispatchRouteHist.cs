using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 作業別配車履歴管理テーブル
    /// </summary>
    public partial class CtstDispatchRouteHist
    {
        /// <summary>
        /// 操作履歴管理用Index
        /// </summary>
        public decimal OperationIndex { get; set; }
        /// <summary>
        /// 車両ID
        /// </summary>
        public string VehicleId { get; set; } = null!;
        /// <summary>
        /// 経路情報登録順Index
        /// </summary>
        public decimal RouteIndex { get; set; }
        /// <summary>
        /// 移動先作業予定のDB_SEQ
        /// </summary>
        public decimal DbSeq { get; set; }
        /// <summary>
        /// 移動先作業予定のODR_ID(From作業の場合ODR_ID_FROM,To作業の場合ODR_ID_TO)
        /// </summary>
        public string OdrId { get; set; } = null!;
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string ContainerNo { get; set; } = null!;
        /// <summary>
        /// スタート位置
        /// </summary>
        public string StartLocation { get; set; } = null!;
        /// <summary>
        /// ゴール位置
        /// </summary>
        public string GoalLocation { get; set; } = null!;
        /// <summary>
        /// コスト
        /// </summary>
        public decimal TotalCost { get; set; }
        /// <summary>
        /// 経路情報
        /// </summary>
        public string? Route { get; set; }
        /// <summary>
        /// DBの更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
