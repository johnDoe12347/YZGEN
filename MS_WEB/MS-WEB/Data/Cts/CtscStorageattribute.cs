using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 蔵置属性コード
    /// </summary>
    public partial class CtscStorageattribute
    {
        /// <summary>
        /// 蔵置属性コード
        /// </summary>
        public string StorageattributeCd { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? StorageattributeNm { get; set; }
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
