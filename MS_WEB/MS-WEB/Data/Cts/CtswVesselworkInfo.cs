using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 本船作業管理
    /// </summary>
    public partial class CtswVesselworkInfo
    {
        /// <summary>
        /// DISCHARGING VOYAGE NO
        /// </summary>
        public string DsVoyageNo { get; set; } = null!;
        /// <summary>
        /// LOADING VOYAGE NO
        /// </summary>
        public string LdVoyageNo { get; set; } = null!;
        /// <summary>
        /// 本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// ターミナルオペレータID
        /// </summary>
        public string TerminalOperatorId { get; set; } = null!;
        /// <summary>
        /// G/C_ID
        /// </summary>
        public string GantryCraneId { get; set; } = null!;
        /// <summary>
        /// ETA
        /// </summary>
        public DateTime? EtaDt { get; set; }
        /// <summary>
        /// ETD
        /// </summary>
        public DateTime? EtdDt { get; set; }
        /// <summary>
        /// ATA
        /// </summary>
        public DateTime? AtaDt { get; set; }
        /// <summary>
        /// ATD
        /// </summary>
        public DateTime? AtdDt { get; set; }
        /// <summary>
        /// 荷役開始日時
        /// </summary>
        public DateTime? CargohandlingStartDt { get; set; }
        /// <summary>
        /// 荷役終了日時
        /// </summary>
        public DateTime? CargohandlingEndDt { get; set; }
        /// <summary>
        /// 接舷向きコード
        /// </summary>
        public string? AlongSideId { get; set; }
        /// <summary>
        /// サイドチェッカID
        /// </summary>
        public string? SideChekerId { get; set; }
        /// <summary>
        /// トップチェッカID
        /// </summary>
        public string? TopChekerId { get; set; }
        /// <summary>
        /// フォアマンID
        /// </summary>
        public string? FoTerminalId { get; set; }
        /// <summary>
        /// 本船プラン編集カウント(0～19、19を超えたら0に戻る)
        /// </summary>
        public decimal? PlanChangeCount { get; set; }
        /// <summary>
        /// プラン編集状態 0：編集なし 2：編集中
        /// </summary>
        public decimal? ExclusivePlanSts { get; set; }
        /// <summary>
        /// サイドチェッカオペレータID履歴
        /// </summary>
        public string? SideOpIdHistory { get; set; }
        /// <summary>
        /// トップチェッカオペレータID履歴
        /// </summary>
        public string? TopOpIdHistory { get; set; }
        /// <summary>
        /// 本船作業開始状態(GC別)
        /// </summary>
        public string? VesselStartSts { get; set; }
        /// <summary>
        /// DS作業完了状態
        /// </summary>
        public string? DsWorkEndSts { get; set; }
        /// <summary>
        /// LD作業完了状態
        /// </summary>
        public string? LdWorkEndSts { get; set; }
        /// <summary>
        /// プラン排他フラグ
        /// </summary>
        public DateTime UpdateDt { get; set; }
        public decimal? WorkChassisCnt { get; set; }
        public decimal? IsAutoIssueLd { get; set; }
    }
}
