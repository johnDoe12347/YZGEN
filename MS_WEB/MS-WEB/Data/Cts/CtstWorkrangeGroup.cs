using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 車輌作業範囲組み合わせ
    /// </summary>
    public partial class CtstWorkrangeGroup
    {
        /// <summary>
        /// 作業割当グループID
        /// </summary>
        public string WorkAssignmentGrpId { get; set; } = null!;
        /// <summary>
        /// 設定日時
        /// </summary>
        public DateTime SettingDt { get; set; }
        /// <summary>
        /// 解放予定日時
        /// </summary>
        public DateTime? ReleaseDt { get; set; }
        /// <summary>
        /// 割当状態
        /// </summary>
        public decimal QuotaState { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string? WorkrangeGroupNm { get; set; }
        /// <summary>
        /// VP背景RGB
        /// </summary>
        public decimal VpBackgroundRgb { get; set; }
        /// <summary>
        /// VPフォントRGB
        /// </summary>
        public decimal VpFontRgb { get; set; }
        /// <summary>
        /// VP登録状況
        /// </summary>
        public decimal VpRegistry { get; set; }
        /// <summary>
        /// YP背景RGB
        /// </summary>
        public decimal YpBackgroundRgb { get; set; }
        /// <summary>
        /// YPフォントRGB
        /// </summary>
        public decimal YpFontRgb { get; set; }
        /// <summary>
        /// YP登録状況
        /// </summary>
        public decimal YpRegistry { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
