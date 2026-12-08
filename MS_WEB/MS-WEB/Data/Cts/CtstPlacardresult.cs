using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// プラカード実績
    /// </summary>
    public partial class CtstPlacardresult
    {
        /// <summary>
        /// プラカード番号
        /// </summary>
        public string PlacardNo { get; set; } = null!;
        /// <summary>
        /// 受付ゲートレーン番号
        /// </summary>
        public string? GateLaneNo { get; set; }
        /// <summary>
        /// 搬出入日時
        /// </summary>
        public DateTime InoutDt { get; set; }
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string ContainerNo { get; set; } = null!;
        /// <summary>
        /// Booking_No
        /// </summary>
        public string? BookingNo { get; set; }
        /// <summary>
        /// 本船ID
        /// </summary>
        public string? VesselId { get; set; }
        /// <summary>
        /// VOYAGE NO
        /// </summary>
        public string? VoyageNo { get; set; }
        /// <summary>
        /// INLAND PLACE
        /// </summary>
        public string? InlandPlaceNm { get; set; }
        /// <summary>
        /// INLAND CARRIER
        /// </summary>
        public string? InlandCarrierNm { get; set; }
        /// <summary>
        /// ロケーション
        /// </summary>
        public string? Location { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
