using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// マーシャリングプラン情報
    /// </summary>
    public partial class CtswPlanSequence
    {
        /// <summary>
        /// シーケンスNo
        /// </summary>
        public decimal SequenceNo { get; set; }
        /// <summary>
        /// PlanninngNo
        /// </summary>
        public decimal PlanningGroupNo { get; set; }
        /// <summary>
        /// プラン識別
        /// </summary>
        public string PlanType { get; set; } = null!;
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string ContainerNo { get; set; } = null!;
        /// <summary>
        /// タイプ
        /// </summary>
        public string? ContainerType { get; set; }
        /// <summary>
        /// サイズ
        /// </summary>
        public string? ContainerSize { get; set; }
        /// <summary>
        /// 発行元種別
        /// </summary>
        public string? RequestingAgencyCd { get; set; }
        /// <summary>
        /// 作業種別
        /// </summary>
        public string? OperationkindCd { get; set; }
        /// <summary>
        /// FROM LOCATION
        /// </summary>
        public string LocationFrom { get; set; } = null!;
        /// <summary>
        /// TO LOCATION
        /// </summary>
        public string LocationTo { get; set; } = null!;
        /// <summary>
        /// シャーシ使用指定
        /// </summary>
        public decimal? ChassisAllocateCd { get; set; }
        /// <summary>
        /// 補正フラグ
        /// </summary>
        public decimal? WorkReviseLevelCd { get; set; }
        /// <summary>
        /// FROM車輌
        /// </summary>
        public string? VehicleIdFrom { get; set; }
        /// <summary>
        /// TO車輌
        /// </summary>
        public string? VehicleIdTo { get; set; }
        /// <summary>
        /// 登録指定フラグ
        /// </summary>
        public decimal? RegistCd { get; set; }
        /// <summary>
        /// 評価結果フラグ
        /// </summary>
        public decimal? EstimationCd { get; set; }
        /// <summary>
        /// バースID
        /// </summary>
        public string? BerthId { get; set; }
        /// <summary>
        /// 営業所コード
        /// </summary>
        public string? TerminalOperatorId { get; set; }
        /// <summary>
        /// ORDID
        /// </summary>
        public string? OdrId { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime? UpdateDt { get; set; }
    }
}
