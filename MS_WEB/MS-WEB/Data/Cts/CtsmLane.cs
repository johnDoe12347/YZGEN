using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// レーン管理
    /// </summary>
    public partial class CtsmLane
    {
        /// <summary>
        /// BERTH_ID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// TERMINAL_OPERATOR_ID
        /// </summary>
        public string TerminalOperatorId { get; set; } = null!;
        /// <summary>
        /// LANE
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// BLOCK
        /// </summary>
        public string Block { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? LaneNm { get; set; }
        /// <summary>
        /// BLOCK区分
        /// </summary>
        public string BlockKind { get; set; } = null!;
        /// <summary>
        /// BLOCK上端距離
        /// </summary>
        public decimal BlockUpperendDistance { get; set; }
        /// <summary>
        /// BLOCK幅
        /// </summary>
        public decimal BlockWidth { get; set; }
        /// <summary>
        /// BLOCK左端距離
        /// </summary>
        public decimal BlockLeftedgeDistance { get; set; }
        /// <summary>
        /// BLOCK長さ
        /// </summary>
        public decimal BlockLength { get; set; }
        /// <summary>
        /// BAY FROM
        /// </summary>
        public string BayFrom { get; set; } = null!;
        /// <summary>
        /// BAY TO
        /// </summary>
        public string BayTo { get; set; } = null!;
        /// <summary>
        /// FIRST BERTH ID
        /// </summary>
        public string FirstBerthId { get; set; } = null!;
        /// <summary>
        /// SECOND BERTH ID
        /// </summary>
        public string SecondBerthId { get; set; } = null!;
        /// <summary>
        /// 本船配車許可数
        /// </summary>
        public decimal? VessslDispatchCarsPerm { get; set; }
        /// <summary>
        /// 配車許可数
        /// </summary>
        public decimal? DispatchCarsPerm { get; set; }
        /// <summary>
        /// DC位置判断用ブロック情報
        /// </summary>
        public decimal? DcBlock { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// レーンブロックの表示順序
        /// </summary>
        public decimal DispIndex { get; set; }
        /// <summary>
        /// 後背地フラグ
        /// </summary>
        public decimal KouhaiFlg { get; set; }
        /// <summary>
        /// 実際のBERTH_ID
        /// </summary>
        public string RealBerthId { get; set; } = null!;
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
