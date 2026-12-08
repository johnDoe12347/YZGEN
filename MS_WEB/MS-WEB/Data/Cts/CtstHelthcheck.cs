using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// DB ヘルス チェック
    /// </summary>
    public partial class CtstHelthcheck
    {
        /// <summary>
        /// CHECK_DATA
        /// </summary>
        public string? CheckData { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
