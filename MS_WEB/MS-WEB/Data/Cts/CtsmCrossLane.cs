using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// クロスレーン情報
    /// </summary>
    public partial class CtsmCrossLane
    {
        /// <summary>
        /// バースＩＤ
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// クロスレーンＧＰＳ出力値
        /// </summary>
        public string CrossGpsBay { get; set; } = null!;
        /// <summary>
        /// クロスレーン換算位置
        /// </summary>
        public decimal? CrossPosition { get; set; }
        /// <summary>
        /// クロスレーン換算距離補正
        /// </summary>
        public decimal? ConvDistance { get; set; }
        /// <summary>
        /// 昇順位置レーン
        /// </summary>
        public string? AscLocationLane { get; set; }
        /// <summary>
        /// 昇順位置ベイ番号
        /// </summary>
        public decimal? AscLocationBayNo { get; set; }
        /// <summary>
        /// 降順位置レーン
        /// </summary>
        public string? DesLocationLane { get; set; }
        /// <summary>
        /// 降順位置ベイ番号
        /// </summary>
        public decimal? DesLocationNo { get; set; }
        /// <summary>
        /// 通行区分
        /// </summary>
        public decimal? WallCd { get; set; }
        /// <summary>
        /// T/Cクロスレーン横移動補正
        /// </summary>
        public decimal? TcHorPassTime { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
