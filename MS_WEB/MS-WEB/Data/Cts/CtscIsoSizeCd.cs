using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtscIsoSizeCd
    {
        /// <summary>
        /// ISOコード文字
        /// </summary>
        public string IsoSizeCd { get; set; } = null!;
        /// <summary>
        /// TOSコード文字列
        /// </summary>
        public string TosSizeCd { get; set; } = null!;
        /// <summary>
        /// コンテナサイズ
        /// </summary>
        public decimal ContainerLength { get; set; }
        /// <summary>
        /// 占有スロット
        /// </summary>
        public decimal SlotOverflow { get; set; }
        /// <summary>
        /// 優先使用フラグ
        /// </summary>
        public decimal PriorityUsedFlag { get; set; }
        /// <summary>
        /// 備考
        /// </summary>
        public string? Remark { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
