using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 過去本船積み情報
    /// </summary>
    public partial class CtstLdStatistic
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
        /// 船社ID
        /// </summary>
        public string VesselownerId { get; set; } = null!;
        /// <summary>
        /// コンテナサイズ
        /// </summary>
        public string ContainerSize { get; set; } = null!;
        /// <summary>
        /// コンテナタイプ
        /// </summary>
        public string ContainerType { get; set; } = null!;
        /// <summary>
        /// 実入り/空種別
        /// </summary>
        public string FreightformCd { get; set; } = null!;
        /// <summary>
        /// 代表POD
        /// </summary>
        public string Podgroup { get; set; } = null!;
        /// <summary>
        /// サイズタイプ別本数
        /// </summary>
        public decimal SizetypeCount { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
