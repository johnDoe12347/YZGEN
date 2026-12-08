using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// マーシャリングプランスケジュール
    /// </summary>
    public partial class CtstPlanSchedule
    {
        /// <summary>
        /// プランニンググループ
        /// </summary>
        public decimal PlanningGroupNo { get; set; }
        /// <summary>
        /// プランニンググループ名称
        /// </summary>
        public string? PlanningGroupNm { get; set; }
        /// <summary>
        /// 作業開始時間
        /// </summary>
        public DateTime? StartDt { get; set; }
        /// <summary>
        /// 発行元種別
        /// </summary>
        public string? RequestingAgencyCd { get; set; }
        /// <summary>
        /// 発行ユーザ
        /// </summary>
        public string? RequestingUserNm { get; set; }
        /// <summary>
        /// 作成目的種別
        /// </summary>
        public decimal? MakePurpose { get; set; }
        /// <summary>
        /// プランステータス
        /// </summary>
        public decimal? PlanSts { get; set; }
        /// <summary>
        /// DB更新日付
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
