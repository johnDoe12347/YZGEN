using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// コンテナサイズコード
    /// </summary>
    public partial class CtscContainersize
    {
        /// <summary>
        /// コンテナサイズコード
        /// </summary>
        public string ContainersizeCd { get; set; } = null!;
        /// <summary>
        /// LENGTH
        /// </summary>
        public string Length { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? ContainersizeNm { get; set; }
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
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
