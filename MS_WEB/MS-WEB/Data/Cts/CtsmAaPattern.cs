using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 蔵置パターン設定
    /// </summary>
    public partial class CtsmAaPattern
    {
        /// <summary>
        /// 営業所/本船ID
        /// </summary>
        public string OperatorVesselId { get; set; } = null!;
        /// <summary>
        /// エリア確保順番
        /// </summary>
        public decimal AreaSeqNo { get; set; }
        /// <summary>
        /// ROW_NO
        /// </summary>
        public decimal RowNo { get; set; }
        /// <summary>
        /// TIRE
        /// </summary>
        public decimal Tire { get; set; }
        /// <summary>
        /// 蔵置コンテナのコンテナサイズコード
        /// </summary>
        public string StackContainerSize { get; set; } = null!;
        /// <summary>
        /// 蔵置コンテナのタイプコード
        /// </summary>
        public string? StackContainerType { get; set; }
        /// <summary>
        /// 蔵置コンテナの高さ
        /// </summary>
        public string? StackContainerHeight { get; set; }
        /// <summary>
        /// 実入／空種別コード
        /// </summary>
        public string? FreightStatusId { get; set; }
        /// <summary>
        /// 混在貨物種類
        /// </summary>
        public string? CargoTypeId { get; set; }
        /// <summary>
        /// UD/OD
        /// </summary>
        public string? UdOdId { get; set; }
        /// <summary>
        /// 重量ランク
        /// </summary>
        public decimal WeightRank { get; set; }
        /// <summary>
        /// 重量クラス
        /// </summary>
        public string WeightClass { get; set; } = null!;
        /// <summary>
        /// 重量ランクごとの蔵置順番
        /// </summary>
        public decimal PatternSeqNo { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
