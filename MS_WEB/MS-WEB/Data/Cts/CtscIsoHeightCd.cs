using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtscIsoHeightCd
    {
        /// <summary>
        /// ISOコード文字
        /// </summary>
        public string IsoHeightCd { get; set; } = null!;
        /// <summary>
        /// TOSコード文字列
        /// </summary>
        public string TosHeightCd { get; set; } = null!;
        /// <summary>
        /// コンテナの高さ
        /// </summary>
        public decimal ContainerHeight { get; set; }
        /// <summary>
        /// コンテナの幅(0 = 8.0ft, 1 = 8.0～8.2ft, 2 = 8.2ft～)
        /// </summary>
        public decimal ContainerWidth { get; set; }
        /// <summary>
        /// 優先使用フラグ
        /// </summary>
        public decimal PriorityUsedFlag { get; set; }
        /// <summary>
        /// 備考
        /// </summary>
        public string? Remark { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
