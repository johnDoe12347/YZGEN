using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 端末種別コード
    /// </summary>
    public partial class CtscTerminalkind
    {
        /// <summary>
        /// 端末種別コード
        /// </summary>
        public string TerminalkindCd { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? TerminalkindNm { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
