using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// オペレータ区分情報
    /// </summary>
    public partial class CtscOperatorKind
    {
        /// <summary>
        /// オペレータ区分
        /// </summary>
        public decimal OperatorKind { get; set; }
        /// <summary>
        /// OPERATOR
        /// </summary>
        public string OperatorKindNm { get; set; } = null!;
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
