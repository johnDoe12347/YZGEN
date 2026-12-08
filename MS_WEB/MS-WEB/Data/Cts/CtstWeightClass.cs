using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 重量クラス情報情報
    /// </summary>
    public partial class CtstWeightClass
    {
        /// <summary>
        /// 船社ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// 重量クラス
        /// </summary>
        public string WeightClass { get; set; } = null!;
        /// <summary>
        /// コンテナサイズ
        /// </summary>
        public string StackContainerSize { get; set; } = null!;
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
