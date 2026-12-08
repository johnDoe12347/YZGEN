using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// DCの経路探索で使用するノードの移動先
    /// </summary>
    public partial class CtstNodeDirection
    {
        /// <summary>
        /// ノードを一意に識別するためのIndex
        /// </summary>
        public decimal NodeIndex { get; set; }
        /// <summary>
        /// 移動先のノードIndex
        /// </summary>
        public decimal Destination { get; set; }
        /// <summary>
        /// 移動先までのレーン移動数
        /// </summary>
        public decimal LaneCount { get; set; }
        /// <summary>
        /// 移動先までのベイ移動数
        /// </summary>
        public decimal BayCount { get; set; }
        /// <summary>
        /// レーン調整回数
        /// </summary>
        public decimal LaneAdjustCount { get; set; }
        /// <summary>
        /// ベイ調整回数
        /// </summary>
        public decimal BayAdjustCount { get; set; }
        /// <summary>
        /// 移動に係るコスト
        /// </summary>
        public decimal Cost { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
