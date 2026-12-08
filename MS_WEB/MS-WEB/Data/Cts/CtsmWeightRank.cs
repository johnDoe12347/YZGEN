using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 重量ランク情報
    /// </summary>
    public partial class CtsmWeightRank
    {
        /// <summary>
        /// 重量クラス
        /// </summary>
        public string OperatorVesselId { get; set; } = null!;
        /// <summary>
        /// 重量ランク1～5
        /// </summary>
        public decimal WeightRank { get; set; }
        /// <summary>
        /// 重量クラス
        /// </summary>
        public string WeightClass { get; set; } = null!;
        /// <summary>
        /// コンテナサイズ
        /// </summary>
        public string StackContainerSize { get; set; } = null!;
        /// <summary>
        /// 重量クラスのINDEXで数値が大きいほうが重いクラス
        /// </summary>
        public decimal? WeightClassIndex { get; set; }
        /// <summary>
        /// START WEIGHT
        /// </summary>
        public decimal? StWeight { get; set; }
        /// <summary>
        /// END WEIGHT
        /// </summary>
        public decimal? EndWeight { get; set; }
        /// <summary>
        /// 更新日付
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
