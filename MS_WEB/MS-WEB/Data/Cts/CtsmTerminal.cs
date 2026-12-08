using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 端末管理
    /// </summary>
    public partial class CtsmTerminal
    {
        /// <summary>
        /// 端末 ID
        /// </summary>
        public string TerminalId { get; set; } = null!;
        /// <summary>
        /// IP アドレス
        /// </summary>
        public string IpAddress { get; set; } = null!;
        /// <summary>
        /// ポート番号
        /// </summary>
        public string PortNo { get; set; } = null!;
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
