using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// コンテナ電源プラグON/OFF切替履歴
    /// </summary>
    public partial class CtstContainerPlugHist
    {
        /// <summary>
        /// 履歴のユニークキー
        /// </summary>
        public decimal DbSeq { get; set; }
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string ContainerNo { get; set; } = null!;
        /// <summary>
        /// 電源プラグ状態(0:OFF,1:ON)
        /// </summary>
        public decimal PlugOnOffFlg { get; set; }
        /// <summary>
        /// 操作端末
        /// </summary>
        public string? TerminalId { get; set; }
        /// <summary>
        /// DBの更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
