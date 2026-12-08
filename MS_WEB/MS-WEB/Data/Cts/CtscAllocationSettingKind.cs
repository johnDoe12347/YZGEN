using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// エリア設定区分情報
    /// </summary>
    public partial class CtscAllocationSettingKind
    {
        /// <summary>
        /// エリア設定区分
        /// </summary>
        public decimal AllocationSettingKind { get; set; }
        /// <summary>
        /// エリア設定名称
        /// </summary>
        public string AllocationSettingKindNm { get; set; } = null!;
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
