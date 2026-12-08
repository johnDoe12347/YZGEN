using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 本船グループＶＩＥＷ情報
    /// </summary>
    public partial class CtstVesselGroup
    {
        /// <summary>
        /// バースＩＤ
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// 船社ＩＤ
        /// </summary>
        public string VesselownerId { get; set; } = null!;
        /// <summary>
        /// ヤードレーン
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// 確保順番
        /// </summary>
        public decimal? SecuredTurn { get; set; }
        /// <summary>
        /// 確保方向フラグ
        /// </summary>
        public decimal? Diflg { get; set; }
        /// <summary>
        /// 本船確保方向フラグ
        /// </summary>
        public decimal? VesselDiflg { get; set; }
        /// <summary>
        /// 本船ID
        /// </summary>
        public string? VesselId { get; set; }
        /// <summary>
        /// DISCHARGING VOYAGE NO
        /// </summary>
        public string? DsVoyageNo { get; set; }
        /// <summary>
        /// LOADING VOYAGE NO
        /// </summary>
        public string? LdVoyageNo { get; set; }
        /// <summary>
        /// 航路
        /// </summary>
        public decimal? Line { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
