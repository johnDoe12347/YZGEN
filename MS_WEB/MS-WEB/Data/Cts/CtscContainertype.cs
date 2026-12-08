using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// コンテナタイプコード
    /// </summary>
    public partial class CtscContainertype
    {
        /// <summary>
        /// コンテナタイプコード
        /// </summary>
        public string ContainertypeCd { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? ContainertypeNm { get; set; }
        /// <summary>
        /// HEIGHT
        /// </summary>
        public string Height { get; set; } = null!;
        /// <summary>
        /// WIDE
        /// </summary>
        public string Wide { get; set; } = null!;
        /// <summary>
        /// 種別(CTSC_VAN_TYPE.CODEと一致)
        /// </summary>
        public decimal KindCd { get; set; }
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
