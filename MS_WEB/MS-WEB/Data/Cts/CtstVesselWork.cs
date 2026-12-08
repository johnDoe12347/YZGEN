using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 本船状態テーブル
    /// </summary>
    public partial class CtstVesselWork
    {
        /// <summary>
        /// ステータス
        /// </summary>
        public string SeSts { get; set; } = null!;
        /// <summary>
        /// 本船特定コード
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// DISCHARGING VOYAGE NO
        /// </summary>
        public string DsVoyageNo { get; set; } = null!;
        /// <summary>
        /// LOADING VOYAGE NO
        /// </summary>
        public string LdVoyageNo { get; set; } = null!;
        /// <summary>
        /// GCコード
        /// </summary>
        public string AlterGantryCraneId { get; set; } = null!;
        /// <summary>
        /// 荷役残件数
        /// </summary>
        public decimal? CargoWorkCnt { get; set; }
        /// <summary>
        /// ハッチ作業までの残件数
        /// </summary>
        public decimal? ToHoCnt { get; set; }
        /// <summary>
        /// ハウス越え作業までの残件数
        /// </summary>
        public decimal? ToHtCnt { get; set; }
        /// <summary>
        /// 休憩までの残件数
        /// </summary>
        public decimal? ToBreakCnt { get; set; }
        /// <summary>
        /// レーンチェンジまでの残件数
        /// </summary>
        public decimal? ToChgLaneCnt { get; set; }
        /// <summary>
        /// レーンチェンジ後のベイ番号
        /// </summary>
        public string? BayAftrLaneChg { get; set; }
        /// <summary>
        /// TC残件数
        /// </summary>
        public decimal? TcWorkCnt { get; set; }
        /// <summary>
        /// TL残件数
        /// </summary>
        public decimal? TlWorkCnt { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime? UpdateDt { get; set; }
        public decimal? WorkChassisCnt { get; set; }
        public decimal? IsAutoIssueLd { get; set; }
    }
}
