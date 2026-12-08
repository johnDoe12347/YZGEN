using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 蔵置パターン設定
    /// </summary>
    public partial class CtsmAaControl
    {
        /// <summary>
        /// 営業所/本船ID
        /// </summary>
        public string OperatorVesselId { get; set; } = null!;
        /// <summary>
        /// ROWシフト発行条件
        /// </summary>
        public string RowShift { get; set; } = null!;
        /// <summary>
        /// エリア確保条件
        /// </summary>
        public string AutomaticArea { get; set; } = null!;
        /// <summary>
        /// 貨物種類
        /// </summary>
        public string CargoCondition { get; set; } = null!;
        /// <summary>
        /// 蔵置コンテナのコンテナサイズコード
        /// </summary>
        public string TypeCondition { get; set; } = null!;
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
