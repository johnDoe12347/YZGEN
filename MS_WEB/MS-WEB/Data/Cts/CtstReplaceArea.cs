using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// オーバーハイ積替えエリア情報
    /// </summary>
    public partial class CtstReplaceArea
    {
        /// <summary>
        /// DB_SEQ
        /// </summary>
        public decimal DbSeq { get; set; }
        /// <summary>
        /// ターミナルオペレータID
        /// </summary>
        public string TerminalOperatorId { get; set; } = null!;
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// エリア種別
        /// </summary>
        public decimal AreaKind { get; set; }
        /// <summary>
        /// ロケーション
        /// </summary>
        public string Location { get; set; } = null!;
        /// <summary>
        /// コンテナサイズ
        /// </summary>
        public string ContainerSize { get; set; } = null!;
        /// <summary>
        /// サーチNo
        /// </summary>
        public decimal SearchNo { get; set; }
        /// <summary>
        /// LANE
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// BLOCK
        /// </summary>
        public string Block { get; set; } = null!;
        /// <summary>
        /// BAY
        /// </summary>
        public decimal Bay { get; set; }
        /// <summary>
        /// ROW
        /// </summary>
        public decimal RowNo { get; set; }
        /// <summary>
        /// TIRE
        /// </summary>
        public decimal Tire { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
