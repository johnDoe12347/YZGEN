using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 搬出入切り替え情報
    /// </summary>
    public partial class CtscInOutSwitch
    {
        /// <summary>
        /// 搬出入切り替え
        /// </summary>
        public decimal VanInoutSwitch { get; set; }
        /// <summary>
        /// 搬出入切り替え名称
        /// </summary>
        public string VanInoutSwitchNm { get; set; } = null!;
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// DB更新日付
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
