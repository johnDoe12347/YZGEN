using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 搬入目的コード
    /// </summary>
    public partial class CtscInoutpurpose
    {
        /// <summary>
        /// 搬入目的コード
        /// </summary>
        public string InoutpurposeCd { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? InoutpurposeNm { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
