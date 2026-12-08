using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// ロケーション管理
    /// </summary>
    public partial class CtsmLocation
    {
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// ターミナルオペレーターＩＤ
        /// </summary>
        public string TerminalOperatorId { get; set; } = null!;
        /// <summary>
        /// LANE
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// BLOCK
        /// </summary>
        public decimal YardBlock { get; set; }
        /// <summary>
        /// BAY
        /// </summary>
        public decimal Bay { get; set; }
        /// <summary>
        /// MAX_ROW
        /// </summary>
        public decimal MaxRow { get; set; }
        /// <summary>
        /// MAX_TIRE
        /// </summary>
        public decimal MaxTire { get; set; }
        /// <summary>
        /// 換算距離補正
        /// </summary>
        public decimal ConvDistance { get; set; }
        /// <summary>
        /// 車輌進入路
        /// </summary>
        public decimal? ApproachRampCd { get; set; }
        /// <summary>
        /// 車両進入ROW№
        /// </summary>
        public decimal? ApproachRampRowNo { get; set; }
        /// <summary>
        /// エリア使用区分
        /// </summary>
        public decimal? UseClass { get; set; }
        /// <summary>
        /// 蔵置種別
        /// </summary>
        public decimal? StackDistCd { get; set; }
        /// <summary>
        /// 作業該当車輌
        /// </summary>
        public decimal? WorkVehicleCd { get; set; }
        /// <summary>
        /// 横方向仮想ＢＡＹ変換有無フラグ
        /// </summary>
        public decimal? HorBayConvFlg { get; set; }
        /// <summary>
        /// 横方向仮想ＢＡＹ
        /// </summary>
        public decimal? HorBayNo { get; set; }
        /// <summary>
        /// 縦方向仮想ＢＡＹ変換有無フラグ
        /// </summary>
        public decimal? VerBayConvFlg { get; set; }
        /// <summary>
        /// 縦方向仮想ＢＡＹ
        /// </summary>
        public decimal? VerBayNo { get; set; }
        /// <summary>
        /// DC位置判断用ブロック情報
        /// </summary>
        public decimal? DcBlock { get; set; }
        /// <summary>
        /// 作業範囲設定情報
        /// </summary>
        public decimal? DeliveryArea { get; set; }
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
