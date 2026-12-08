using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 本船STOWAGE情報
    /// </summary>
    public partial class CtstVesselStowage
    {
        /// <summary>
        /// DISCHARGING_VOYAGE_NO
        /// </summary>
        public string DsVoyageNo { get; set; } = null!;
        /// <summary>
        /// LOADING_VOYAGE_NO
        /// </summary>
        public string LdVoyageNo { get; set; } = null!;
        /// <summary>
        /// 本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// 本船ロケーション
        /// </summary>
        public string? VesselLocation { get; set; }
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string ContainerNo { get; set; } = null!;
        /// <summary>
        /// 船社ID
        /// </summary>
        public string? VesselownerId { get; set; }
        /// <summary>
        /// CASP_POD
        /// </summary>
        public string? CaspPod { get; set; }
        /// <summary>
        /// CASP_POD 2nd
        /// </summary>
        public string? CaspNextPod { get; set; }
        /// <summary>
        /// CASP_Final POD
        /// </summary>
        public string? CaspFinalPod { get; set; }
        /// <summary>
        /// コンテナサイズ
        /// </summary>
        public string? ContainerSize { get; set; }
        /// <summary>
        /// コンテナタイプ
        /// </summary>
        public string? ContainerType { get; set; }
        /// <summary>
        /// 実入／空種別コード
        /// </summary>
        public string? FreightStatusId { get; set; }
        /// <summary>
        /// リーファ設定温度
        /// </summary>
        public string? ReeferTemp { get; set; }
    }
}
