using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// ターミナルOPマスタ
    /// </summary>
    public partial class CtsmTerminaloperator
    {
        /// <summary>
        /// ターミナルオペレータID
        /// </summary>
        public string TerminaloperatorId { get; set; } = null!;
        /// <summary>
        /// 会社名
        /// </summary>
        public string? Company { get; set; }
        /// <summary>
        /// ZIP
        /// </summary>
        public string? Zip { get; set; }
        /// <summary>
        /// 住所
        /// </summary>
        public string? Address { get; set; }
        /// <summary>
        /// 電話
        /// </summary>
        public string? Telephone { get; set; }
        /// <summary>
        /// FAX
        /// </summary>
        public string? Fax { get; set; }
        /// <summary>
        /// 国コード
        /// </summary>
        public string CountryCd { get; set; } = null!;
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
