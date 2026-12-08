using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// オートアロケーション情報
    /// </summary>
    public partial class CtstAutoAllocation
    {
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// LANE
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// BAY
        /// </summary>
        public decimal Bay { get; set; }
        /// <summary>
        /// ROW
        /// </summary>
        public decimal RowNumber { get; set; }
        /// <summary>
        /// TIRE
        /// </summary>
        public decimal Tire { get; set; }
        /// <summary>
        /// エリア確保日時
        /// </summary>
        public DateTime? AllocationReservationDt { get; set; }
        /// <summary>
        /// エリア解放予定日時
        /// </summary>
        public DateTime? AllocationReleaseDt { get; set; }
        /// <summary>
        /// エリア設定区分
        /// </summary>
        public decimal? AllocationSettingKind { get; set; }
        /// <summary>
        /// エリア使用区分
        /// </summary>
        public decimal? AllocationUsingKind { get; set; }
        /// <summary>
        /// 本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// LOADING VOYAGE NO
        /// </summary>
        public string LdVoyageNo { get; set; } = null!;
        /// <summary>
        /// DISCHARGING VOYAGE NO
        /// </summary>
        public string DsVoyageNo { get; set; } = null!;
        /// <summary>
        /// 代表POD設定数
        /// </summary>
        public decimal? PodgroupCnt { get; set; }
        /// <summary>
        /// 代表POD情報
        /// </summary>
        public string? PodgroupInf { get; set; }
        /// <summary>
        /// 蔵置コンテナのコンテナサイズコード
        /// </summary>
        public string? StackContainerSize { get; set; }
        /// <summary>
        /// 蔵置コンテナのタイプ
        /// </summary>
        public string StackContainerType { get; set; } = null!;
        /// <summary>
        /// 蔵置コンテナの高さ
        /// </summary>
        public string StackContainerHeight { get; set; } = null!;
        /// <summary>
        /// 代表DIST
        /// </summary>
        public string? Distgroup { get; set; }
        /// <summary>
        /// DIST設定数
        /// </summary>
        public decimal? DistgroupCnt { get; set; }
        /// <summary>
        /// DIST情報
        /// </summary>
        public string DistgroupInf { get; set; } = null!;
        /// <summary>
        /// オペレータ区分
        /// </summary>
        public decimal? OperatorKind { get; set; }
        /// <summary>
        /// VAN搬出入切り替え
        /// </summary>
        public decimal VanInoutSwitch { get; set; }
        /// <summary>
        /// L/F区分
        /// </summary>
        public string? TranshipClassId { get; set; }
        /// <summary>
        /// 貨物種類
        /// </summary>
        public string? CargoTypeId { get; set; }
        /// <summary>
        /// 植物検査区分
        /// </summary>
        public decimal? VegetableInspectionKbn { get; set; }
        /// <summary>
        /// トランシップDSVOYAGE
        /// </summary>
        public string? TranshipDsVoyageNo { get; set; }
        /// <summary>
        /// トランシップLDVOYAGE
        /// </summary>
        public string? TranshipLdVoyageNo { get; set; }
        /// <summary>
        /// トランシップ本船ID
        /// </summary>
        public string? TranshipVesselId { get; set; }
        /// <summary>
        /// 船社ID
        /// </summary>
        public string VesselownerId { get; set; } = null!;
        /// <summary>
        /// UD/OD
        /// </summary>
        public string? UdOdId { get; set; }
        /// <summary>
        /// 実入／空種別コード
        /// </summary>
        public string? FreightStatusId { get; set; }
        /// <summary>
        /// スロット利用可能フラグ
        /// </summary>
        public string? LockUnlock { get; set; }
        /// <summary>
        /// 重量ランク
        /// </summary>
        public decimal? WeightRank { get; set; }
        /// <summary>
        /// 重量クラス
        /// </summary>
        public string WeightCls { get; set; } = null!;
        /// <summary>
        /// ガントリークレーンID１
        /// </summary>
        public string? GantryCraneId1 { get; set; }
        /// <summary>
        /// ガントリークレーンID２
        /// </summary>
        public string? GantryCraneId2 { get; set; }
        /// <summary>
        /// ガントリークレーンID３
        /// </summary>
        public string? GantryCraneId3 { get; set; }
        /// <summary>
        /// DISTエリア作成順番
        /// </summary>
        public decimal? DistCreatedNo { get; set; }
        /// <summary>
        /// システム作成フラグ
        /// </summary>
        public string? CreatedFlg { get; set; }
        /// <summary>
        /// ベイ／スロット指定フラグ
        /// </summary>
        public string? BayslotFlg { get; set; }
        /// <summary>
        /// スロット指定時の割当順位
        /// </summary>
        public decimal? SequenceNo { get; set; }
        /// <summary>
        /// 重量CLS条件変更 0:なし 1:あり
        /// </summary>
        public decimal? WeightCondition { get; set; }
        /// <summary>
        /// 蔵置方法（0：フォーク置き 1：テナー置き）
        /// </summary>
        public decimal? StackMode { get; set; }
        /// <summary>
        /// 優先順位
        /// </summary>
        public decimal StackAreaPriority { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
