using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// トランシップ区分コード
    /// </summary>
    public partial class CtscTransship
    {
        /// <summary>
        /// トランシップ区分コード
        /// </summary>
        public string TranshipClassId { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? TranshipClassNm { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
