using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 揚げ予定エリア情報
    /// </summary>
    public partial class CtstDsStackarea
    {
        /// <summary>
        /// BERTH ID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// LANE
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// BLOCK
        /// </summary>
        public decimal Block { get; set; }
        /// <summary>
        /// BAY
        /// </summary>
        public decimal Bay { get; set; }
        /// <summary>
        /// ROW
        /// </summary>
        public decimal RowNo { get; set; }
        /// <summary>
        /// TIRE
        /// </summary>
        public decimal Tire { get; set; }
        /// <summary>
        /// エリアを使用する本船の本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// エリアを使用する本船の揚Voyage
        /// </summary>
        public string DsVoyageNo { get; set; } = null!;
        /// <summary>
        /// エリアを使用する揚げコンテナのサイズ
        /// </summary>
        public string? StackContainerSize { get; set; }
        /// <summary>
        /// 揚げエリアを設定した日時
        /// </summary>
        public DateTime RegistDt { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
