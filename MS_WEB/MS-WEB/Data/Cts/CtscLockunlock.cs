using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// LOCK/UNLOCKコード
    /// </summary>
    public partial class CtscLockunlock
    {
        /// <summary>
        /// LOCK/UNLOCKコード
        /// </summary>
        public string Code { get; set; } = null!;
        /// <summary>
        /// LOCK/UNLOCK略称
        /// </summary>
        public string Name { get; set; } = null!;
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
