using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 共通コード情報
    /// </summary>
    public partial class CtscUnioncode
    {
        /// <summary>
        /// 使用区分
        /// </summary>
        public string UniClass { get; set; } = null!;
        /// <summary>
        /// コード
        /// </summary>
        public string UniCd { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? UniNm { get; set; }
        /// <summary>
        /// 要素１
        /// </summary>
        public string? Element1 { get; set; }
        /// <summary>
        /// 要素２
        /// </summary>
        public string? Element2 { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
