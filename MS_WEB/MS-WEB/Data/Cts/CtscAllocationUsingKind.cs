using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// エリア使用区分情報
    /// </summary>
    public partial class CtscAllocationUsingKind
    {
        /// <summary>
        /// エリア使用区分
        /// </summary>
        public decimal AllocationUsingKind { get; set; }
        /// <summary>
        /// エリア使用区分名称
        /// </summary>
        public string? AllocationUsingKindNm { get; set; }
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
