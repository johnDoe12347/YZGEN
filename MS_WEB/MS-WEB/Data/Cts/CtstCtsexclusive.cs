using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// V.P － CTS 排他
    /// </summary>
    public partial class CtstCtsexclusive
    {
        /// <summary>
        /// 排他状態
        /// </summary>
        public decimal ExclusiveSts { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
