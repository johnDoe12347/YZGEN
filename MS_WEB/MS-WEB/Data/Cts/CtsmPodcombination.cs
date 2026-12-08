using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// POD色情報
    /// </summary>
    public partial class CtsmPodcombination
    {
        /// <summary>
        /// LINE
        /// </summary>
        public string Line { get; set; } = null!;
        /// <summary>
        /// 本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// 代表POD
        /// </summary>
        public string Podgroup { get; set; } = null!;
        /// <summary>
        /// POD
        /// </summary>
        public string Pod { get; set; } = null!;
        /// <summary>
        /// 代表POD色情報
        /// </summary>
        public string? BackgroundRgb1 { get; set; }
        /// <summary>
        /// POD色情報
        /// </summary>
        public string? BackgroundRgb2 { get; set; }
        /// <summary>
        /// 代表PODフォント情報
        /// </summary>
        public string? FontRgb1 { get; set; }
        /// <summary>
        /// PODフォント情報
        /// </summary>
        public string? FontRgb2 { get; set; }
        /// <summary>
        /// 更新日付
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
