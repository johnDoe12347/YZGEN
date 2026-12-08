using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 作業種別コード
    /// </summary>
    public partial class CtscOperationkind
    {
        /// <summary>
        /// 作業種別コード
        /// </summary>
        public string OperationkindCd { get; set; } = null!;
        /// <summary>
        /// プライベート作業種別
        /// </summary>
        public string? PrivateCd { get; set; }
        /// <summary>
        /// リーファ作業種別
        /// </summary>
        public string? RchkPrivateCd { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string? OperationkindNm { get; set; }
        /// <summary>
        /// 本船揚積識別コード
        /// </summary>
        public string DischargeCd { get; set; } = null!;
        /// <summary>
        /// 略称
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
