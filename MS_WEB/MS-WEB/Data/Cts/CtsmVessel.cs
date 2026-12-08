using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 本船マスタ
    /// </summary>
    public partial class CtsmVessel
    {
        /// <summary>
        /// 本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// 船社ID
        /// </summary>
        public string? VesselownerId { get; set; }
        /// <summary>
        /// 本船名
        /// </summary>
        public string? ShipNm { get; set; }
        /// <summary>
        /// 船種コード
        /// </summary>
        public string VesseltypeCd { get; set; } = null!;
        /// <summary>
        /// 船籍港コード
        /// </summary>
        public string PortOfRegistry { get; set; } = null!;
        /// <summary>
        /// 全長
        /// </summary>
        public decimal LengthOverAll { get; set; }
        /// <summary>
        /// 最大幅
        /// </summary>
        public decimal Beam { get; set; }
        /// <summary>
        /// 喫水
        /// </summary>
        public decimal Draft { get; set; }
        /// <summary>
        /// 総トン数
        /// </summary>
        public decimal GrossTonnage { get; set; }
        /// <summary>
        /// 重量トン数
        /// </summary>
        public decimal NetTonnage { get; set; }
        /// <summary>
        /// BTB
        /// </summary>
        public decimal Btb { get; set; }
        /// <summary>
        /// 船高
        /// </summary>
        public decimal AmtOfVessel { get; set; }
        /// <summary>
        /// 航行速力
        /// </summary>
        public decimal SpSeaTrial { get; set; }
        /// <summary>
        /// 載貨個数 TEU
        /// </summary>
        public decimal MaximumLoadingTeu { get; set; }
        /// <summary>
        /// 本船タイプ
        /// </summary>
        public string? ModelNo { get; set; }
        /// <summary>
        /// ベイ番号使用区分
        /// </summary>
        public string UsingBayNo { get; set; } = null!;
        /// <summary>
        /// ベイ数 FORWARD
        /// </summary>
        public decimal NumberOfBayForward { get; set; }
        /// <summary>
        /// ベイ数 AFTER
        /// </summary>
        public decimal NumberOfBayAfter { get; set; }
        /// <summary>
        /// DECK ROW CENTER
        /// </summary>
        public decimal DeckRowCenter { get; set; }
        /// <summary>
        /// ROW DECK FROM
        /// </summary>
        public decimal RowDeckFrom { get; set; }
        /// <summary>
        /// ROW DECK TO
        /// </summary>
        public decimal RowDeckTo { get; set; }
        /// <summary>
        /// TIRE NO DECK FROM
        /// </summary>
        public decimal TireNoDeckFrom { get; set; }
        /// <summary>
        /// TIRE NO DECK TO
        /// </summary>
        public decimal TireNoDeckTo { get; set; }
        /// <summary>
        /// 最大積載重量 DECK
        /// </summary>
        public decimal MaximumLoadingWeightDeck { get; set; }
        /// <summary>
        /// HOLD ROW CENTER
        /// </summary>
        public decimal HoldRowCenter { get; set; }
        /// <summary>
        /// ROW HOLD FROM
        /// </summary>
        public decimal RowHoldFrom { get; set; }
        /// <summary>
        /// ROW HOLD TO
        /// </summary>
        public decimal RowHoldTo { get; set; }
        /// <summary>
        /// TIRE NO HOLD FROM
        /// </summary>
        public decimal TireNoHoldFrom { get; set; }
        /// <summary>
        /// TIRE NO HOLD TO
        /// </summary>
        public decimal TireNoHoldTo { get; set; }
        /// <summary>
        /// 最大積載重量 HOLD
        /// </summary>
        public decimal MaximumLoadingWeightHold { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// 削除フラグ
        /// </summary>
        public string DeleteFlg { get; set; } = null!;
        /// <summary>
        /// 背景色
        /// </summary>
        public decimal BackColor { get; set; }
        /// <summary>
        /// 文字色
        /// </summary>
        public decimal ForeColor { get; set; }
        public string? CallSign { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
