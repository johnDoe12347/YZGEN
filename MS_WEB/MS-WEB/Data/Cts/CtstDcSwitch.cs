using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// DC動作モード管理テーブル
    /// </summary>
    public partial class CtstDcSwitch
    {
        /// <summary>
        /// 現在の配車モード
        /// </summary>
        public decimal ModeCode { get; set; }
        /// <summary>
        /// DBの更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
