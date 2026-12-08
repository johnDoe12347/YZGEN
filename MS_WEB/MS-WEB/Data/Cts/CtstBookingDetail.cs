using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// Ｂｏｏｋｉｎｇコンテナ詳細情報
    /// </summary>
    public partial class CtstBookingDetail
    {
        /// <summary>
        /// BOOKING NO
        /// </summary>
        public string BookingNo { get; set; } = null!;
        /// <summary>
        /// VOYAGE NO
        /// </summary>
        public string LdVoyageNo { get; set; } = null!;
        /// <summary>
        /// 本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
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
        /// サイズタイプ別本数
        /// </summary>
        public decimal? SizetypeCount { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
        /// <summary>
        /// 元請コード
        /// </summary>
        public string? OrgnlContractorCd { get; set; }
        /// <summary>
        /// 貨物種類コード
        /// </summary>
        public string? CargoTypeId { get; set; }
        /// <summary>
        /// 搬入先CYフラグ（0：他CY、1：本CY）
        /// </summary>
        public string? ReturnToCy { get; set; }
    }
}
