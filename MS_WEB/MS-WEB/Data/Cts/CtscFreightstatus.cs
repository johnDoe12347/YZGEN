using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 実入／空種別コード
    /// </summary>
    public partial class CtscFreightstatus
    {
        /// <summary>
        /// 実入／空種別コード
        /// </summary>
        public string FreightstatusCd { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? FreightstatusNm { get; set; }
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
