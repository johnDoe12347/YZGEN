using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 作業別配車履歴管理テーブル
    /// </summary>
    public partial class CtstDispatchWorkHist
    {
        /// <summary>
        /// 操作履歴管理用Index
        /// </summary>
        public decimal OperationIndex { get; set; }
        /// <summary>
        /// 作業保持している車両ID
        /// </summary>
        public string VehicleId { get; set; } = null!;
        /// <summary>
        /// DB_SEQ
        /// </summary>
        public decimal DbSeq { get; set; }
        /// <summary>
        /// 作業予定のODR_ID(From作業の場合ODR_ID_FROM,To作業の場合ODR_ID_TO)
        /// </summary>
        public string OdrId { get; set; } = null!;
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string? ContainerNo { get; set; }
        /// <summary>
        /// 作業種別
        /// </summary>
        public string? OperationkindCd { get; set; }
        /// <summary>
        /// プライベート作業種別(From)
        /// </summary>
        public string? PrivateOperationkindFrom { get; set; }
        /// <summary>
        /// プライベート作業種別(To)
        /// </summary>
        public string? PrivateOperationkindTo { get; set; }
        /// <summary>
        /// Fromロケーション
        /// </summary>
        public string? LocationFrom { get; set; }
        /// <summary>
        /// Toロケーション
        /// </summary>
        public string? LocationTo { get; set; }
        /// <summary>
        /// バースID
        /// </summary>
        public string? BerthId { get; set; }
        /// <summary>
        /// 本船ID
        /// </summary>
        public string? VesselId { get; set; }
        /// <summary>
        /// 揚げVoyage
        /// </summary>
        public string? DsVoyageNo { get; set; }
        /// <summary>
        /// 積みVoyage
        /// </summary>
        public string? LdVoyageNo { get; set; }
        /// <summary>
        /// ガントリークレーンID
        /// </summary>
        public string? AlterGantryCraneId { get; set; }
        /// <summary>
        /// From車両作業状態
        /// </summary>
        public decimal? FromVehicleStatusCd { get; set; }
        /// <summary>
        /// To車両作業状態
        /// </summary>
        public decimal? ToVehicleStatusCd { get; set; }
        /// <summary>
        /// 作業ステータス
        /// </summary>
        public decimal? WorkStatusCd { get; set; }
        /// <summary>
        /// 発行ステータス
        /// </summary>
        public decimal? CargohandringIssueClass { get; set; }
        /// <summary>
        /// 荷繰り本数
        /// </summary>
        public decimal? RehandlingCount { get; set; }
        /// <summary>
        /// From/To種別(F:From,T:To)
        /// </summary>
        public string FromTo { get; set; } = null!;
        /// <summary>
        /// DBの更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
