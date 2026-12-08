using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// ヤードロケーション情報
    /// </summary>
    public partial class CtstYardLocation
    {
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// ターミナル オペレータID
        /// </summary>
        public string TerminalOperatorId { get; set; } = null!;
        /// <summary>
        /// LANE
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// BAY
        /// </summary>
        public decimal Bay { get; set; }
        /// <summary>
        /// ROW_NO
        /// </summary>
        public decimal RowNo { get; set; }
        /// <summary>
        /// TIRE
        /// </summary>
        public decimal Tire { get; set; }
        /// <summary>
        /// BLOCK
        /// </summary>
        public decimal? Block { get; set; }
        /// <summary>
        /// 蔵置属性コード
        /// </summary>
        public decimal? StorageAttribute { get; set; }
        /// <summary>
        /// 蔵置操作予約フラグ
        /// </summary>
        public decimal? StorageControl { get; set; }
        /// <summary>
        /// 混在レーン表示種別
        /// </summary>
        public string? DisplayType { get; set; }
        /// <summary>
        /// 蔵置区分
        /// </summary>
        public string? AreaUseKbn { get; set; }
        /// <summary>
        /// 共用ＢＡＹ
        /// </summary>
        public string? SwitchLane { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// ロケーション
        /// </summary>
        public string? Location { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
