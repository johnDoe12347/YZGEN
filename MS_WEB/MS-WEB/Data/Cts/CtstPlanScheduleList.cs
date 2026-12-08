using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// プランスケジュール情報
    /// </summary>
    public partial class CtstPlanScheduleList
    {
        /// <summary>
        /// データベースシーケンス
        /// </summary>
        public decimal DbSeq { get; set; }
        /// <summary>
        /// PlanninngNo
        /// </summary>
        public decimal PlanningGroupNo { get; set; }
        /// <summary>
        /// プラン識別
        /// </summary>
        public string PlanType { get; set; } = null!;
        /// <summary>
        /// プラン名称
        /// </summary>
        public string? PlanningGroupNm { get; set; }
        /// <summary>
        /// 登録ユーザ
        /// </summary>
        public string RequestingUserNm { get; set; } = null!;
        /// <summary>
        /// 登録日時
        /// </summary>
        public DateTime RegistDt { get; set; }
        /// <summary>
        /// 発行予定時間
        /// </summary>
        public DateTime? IssueExpectedDt { get; set; }
        /// <summary>
        /// 実行フラグ
        /// </summary>
        public decimal? ExecuteCd { get; set; }
        /// <summary>
        /// 編集フラグ
        /// </summary>
        public decimal? EditingCd { get; set; }
        /// <summary>
        /// 本船ID
        /// </summary>
        public string? VesselId { get; set; }
        /// <summary>
        /// DS_VOY
        /// </summary>
        public string? DsVoyageNo { get; set; }
        /// <summary>
        /// LD_VOY
        /// </summary>
        public string? LdVoyageNo { get; set; }
        /// <summary>
        /// ETA_DT
        /// </summary>
        public DateTime? EtaDt { get; set; }
        /// <summary>
        /// 発行制御本数
        /// </summary>
        public decimal? IssueNumber { get; set; }
        /// <summary>
        /// MS開始時刻
        /// </summary>
        public DateTime? MsStartDt { get; set; }
        /// <summary>
        /// MS終了時刻
        /// </summary>
        public DateTime? MsEndDt { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
