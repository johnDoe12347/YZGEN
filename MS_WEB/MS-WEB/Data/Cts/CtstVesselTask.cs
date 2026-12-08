using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 本船他作業
    /// </summary>
    public partial class CtstVesselTask
    {
        /// <summary>
        /// 本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// DISCHARGING_VOYAGE_NO
        /// </summary>
        public string DsVoyageNo { get; set; } = null!;
        /// <summary>
        /// LOADING_VOYAGE_NO
        /// </summary>
        public string LdVoyageNo { get; set; } = null!;
        /// <summary>
        /// G/C
        /// </summary>
        public string GantryCraneId { get; set; } = null!;
        /// <summary>
        /// 作業種別（1:休憩）
        /// </summary>
        public decimal TaskKind { get; set; }
        /// <summary>
        /// 同一作業種別内で一意の番号
        /// </summary>
        public decimal TaskIndex { get; set; }
        /// <summary>
        /// 作業開始日時
        /// </summary>
        public DateTime? TaskStartDt { get; set; }
        /// <summary>
        /// 作業終了日時
        /// </summary>
        public DateTime? TaskEndDt { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
