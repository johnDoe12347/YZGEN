using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// Ｂｏｏｋｉｎｇリマーク情報
    /// </summary>
    public partial class CtstBookingRemark
    {
        /// <summary>
        /// VOYAGE NO
        /// </summary>
        public string LdVoyageNo { get; set; } = null!;
        /// <summary>
        /// 本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// POD
        /// </summary>
        public string Pod { get; set; } = null!;
        /// <summary>
        /// 船社ID
        /// </summary>
        public string VesselownerId { get; set; } = null!;
        public DateTime? EtaDt { get; set; }
        /// <summary>
        /// コンテナサイズ
        /// </summary>
        public string ContainerSize { get; set; } = null!;
        /// <summary>
        /// コンテナタイプ
        /// </summary>
        public string ContainerType { get; set; } = null!;
        /// <summary>
        /// BOOKING詳細REMARK1
        /// </summary>
        public string BdRemark1 { get; set; } = null!;
        /// <summary>
        /// BOOKING詳細REMARK2
        /// </summary>
        public string BdRemark2 { get; set; } = null!;
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
