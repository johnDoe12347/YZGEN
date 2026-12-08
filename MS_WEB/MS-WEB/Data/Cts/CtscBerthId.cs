using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// バースマスタ
    /// </summary>
    public partial class CtscBerthId
    {
        /// <summary>
        /// 識別コード
        /// </summary>
        public string Code { get; set; } = null!;
        /// <summary>
        /// バースID
        /// </summary>
        public string? Name { get; set; }
        /// <summary>
        /// 背景色
        /// </summary>
        public decimal BackColor { get; set; }
        /// <summary>
        /// 文字色
        /// </summary>
        public decimal ForeColor { get; set; }
        /// <summary>
        /// バース幅
        /// </summary>
        public decimal BerthWidth { get; set; }
        /// <summary>
        /// バース奥行き
        /// </summary>
        public decimal BerthDepth { get; set; }
        /// <summary>
        /// ビット採番向き
        /// </summary>
        public string DirectionOfBit { get; set; } = null!;
        /// <summary>
        /// 開始ビット位置
        /// </summary>
        public decimal StartBitPosition { get; set; }
        /// <summary>
        /// ビット間隔
        /// </summary>
        public decimal BitInterval { get; set; }
        /// <summary>
        /// ビット数
        /// </summary>
        public decimal NumberOfBit { get; set; }
        /// <summary>
        /// ビット番号 FROM
        /// </summary>
        public string BitNoFrom { get; set; } = null!;
        /// <summary>
        /// ビット番号 TO
        /// </summary>
        public string BitNoTo { get; set; } = null!;
        /// <summary>
        /// ターミナルオペレータ数
        /// </summary>
        public decimal NumberOfTerminalOperator { get; set; }
        /// <summary>
        /// ターミナルオペレータID
        /// </summary>
        public string TerminaloperatorId { get; set; } = null!;
        /// <summary>
        /// 表示順
        /// </summary>
        public decimal? DispIndex { get; set; }
        /// <summary>
        /// 備考
        /// </summary>
        public string? Remarks { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
