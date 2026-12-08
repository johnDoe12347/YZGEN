using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 揚げスタッキングレーン表示順管理
    /// </summary>
    public partial class CtsmDsStackingLaneorder
    {
        /// <summary>
        /// 表示バースID
        /// </summary>
        public string DispBerthId { get; set; } = null!;
        /// <summary>
        /// リアルバースID（指定なしの場合、他で指定しているもの以外をリアルバースを示す
        /// </summary>
        public string? RealBerthId { get; set; }
        /// <summary>
        /// レーン
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// 表示バースIDの表示順序
        /// </summary>
        public decimal? BerthOrderNo { get; set; }
        /// <summary>
        /// LANEの表示順序
        /// </summary>
        public decimal? LaneOrderNo { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
