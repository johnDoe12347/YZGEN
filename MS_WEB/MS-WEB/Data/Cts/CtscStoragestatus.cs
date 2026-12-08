using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 蔵置ステータスコード
    /// </summary>
    public partial class CtscStoragestatus
    {
        /// <summary>
        /// 蔵置ステータスコード
        /// </summary>
        public string StoragestatusCd { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? StoragestatusNm { get; set; }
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
