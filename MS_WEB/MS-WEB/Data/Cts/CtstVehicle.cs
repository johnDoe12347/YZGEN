using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 車輌管理情報
    /// </summary>
    public partial class CtstVehicle
    {
        /// <summary>
        /// 端末ＩＤ
        /// </summary>
        public string TerminalId { get; set; } = null!;
        /// <summary>
        /// ターミナルオペレーターＩＤ
        /// </summary>
        public string? TerminalOperatorId { get; set; }
        /// <summary>
        /// アプリケーションID
        /// </summary>
        public string? AplId { get; set; }
        /// <summary>
        /// 車輌ＩＤ
        /// </summary>
        public string? VehicleId { get; set; }
        /// <summary>
        /// 車輌種別
        /// </summary>
        public string? VehicleKindCd { get; set; }
        /// <summary>
        /// 作業割当グループID
        /// </summary>
        public string? WorkAssignmentGroupId { get; set; }
        /// <summary>
        /// 車輌チームID
        /// </summary>
        public string? VehicleTeamId { get; set; }
        /// <summary>
        /// ユーザー名
        /// </summary>
        public string? UserNm { get; set; }
        /// <summary>
        /// 車輌状態
        /// </summary>
        public decimal? VehicleStatusCd { get; set; }
        /// <summary>
        /// 車輌位置
        /// </summary>
        public string? PositionInfo { get; set; }
        public string? BerthId { get; set; }
        /// <summary>
        /// GPS状態
        /// </summary>
        public decimal? GpsStatusCd { get; set; }
        /// <summary>
        /// プランニンググループ
        /// </summary>
        public decimal? PlanningGroupNo { get; set; }
        /// <summary>
        /// 選択本船ＩＤ
        /// </summary>
        public string? SelectVesselId { get; set; }
        /// <summary>
        /// DISCHARGING VOYAGE NO
        /// </summary>
        public string? DsVoyageNo { get; set; }
        /// <summary>
        /// LOADING VOYAGE NO
        /// </summary>
        public string? LdVoyageNo { get; set; }
        /// <summary>
        /// 選択Ｇ／Ｃ-ＩＤ
        /// </summary>
        public string? SelectGantrycraneId { get; set; }
        /// <summary>
        /// ログインモード
        /// </summary>
        public string? LoginMode { get; set; }
        /// <summary>
        /// 車輌の行う作業種別 本船・ゲート・シフト
        /// </summary>
        public decimal? WorkType { get; set; }
        /// <summary>
        /// 保持作業優先配車
        /// </summary>
        public decimal? HasWorkPriority { get; set; }
        /// <summary>
        /// 車輌作業範囲
        /// </summary>
        public string? WorkArea { get; set; }
        /// <summary>
        /// IP アドレス
        /// </summary>
        public string? IpAddress { get; set; }
        /// <summary>
        /// 車輌種別No（CPC用）
        /// </summary>
        public decimal? VehicleKindNo { get; set; }
        /// <summary>
        /// シーケンスID振り直し識別子 0:振り直さない、1:振り直す（CPC用）
        /// </summary>
        public decimal? SequenceNumbering { get; set; }
        /// <summary>
        /// 最終作業完了日時
        /// </summary>
        public DateTime LastWorkEndTime { get; set; }
        /// <summary>
        /// RC利用者判別用フラグ 0：通常(辰巳商会様扱い) 1：商船様扱い 2～9：予備
        /// </summary>
        public decimal UserFlg { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
