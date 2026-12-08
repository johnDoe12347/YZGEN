using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 本船エリア管理情報
    /// </summary>
    public partial class CtstAreaManagement
    {
        /// <summary>
        /// ヤードレーン
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// 本船確保方向フラグ
        /// </summary>
        public decimal VesselDiflg { get; set; }
        /// <summary>
        /// 本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// DISCHARGING VOYAGE NO
        /// </summary>
        public string? DsVoyageNo { get; set; }
        /// <summary>
        /// LOADING VOYAGE NO
        /// </summary>
        public string LdVoyageNo { get; set; } = null!;
        /// <summary>
        /// 航路
        /// </summary>
        public string? Line { get; set; }
        /// <summary>
        /// 作成元種別
        /// </summary>
        public string? RequestingAgencyCd { get; set; }
        public decimal Block { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
