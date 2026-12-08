using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 車輌マスタ
    /// </summary>
    public partial class CtsmVehicle
    {
        /// <summary>
        /// 車輌種別
        /// </summary>
        public string? VehiclekindCd { get; set; }
        /// <summary>
        /// ベイ移動時間
        /// </summary>
        public decimal? BTransTime { get; set; }
        /// <summary>
        /// ベイ移動調整時間
        /// </summary>
        public decimal? BAdjustTime { get; set; }
        /// <summary>
        /// レーン移動時間
        /// </summary>
        public decimal? LTransTime { get; set; }
        /// <summary>
        /// レーンチェンジ調整時間
        /// </summary>
        public decimal? LAdjustTime { get; set; }
        /// <summary>
        /// 蔵置時間
        /// </summary>
        public decimal? StorageTime { get; set; }
        /// <summary>
        /// 取出時間
        /// </summary>
        public decimal? PickingTime { get; set; }
        /// <summary>
        /// 本船作業中ベイ数
        /// </summary>
        public decimal? VesselWkBayList { get; set; }
        /// <summary>
        /// 本船作業以外ベイ数
        /// </summary>
        public decimal? YardWkBayList { get; set; }
        /// <summary>
        /// デリバリ基準時間
        /// </summary>
        public decimal? DcStrdTime { get; set; }
        /// <summary>
        /// 本船基準時間
        /// </summary>
        public decimal? VesselStnrdTime { get; set; }
        /// <summary>
        /// レーンチェンジ指示件数
        /// </summary>
        public decimal? LChgInd { get; set; }
        /// <summary>
        /// レーンチェンジ指示オフ件数
        /// </summary>
        public decimal? LChgNotInd { get; set; }
        /// <summary>
        /// 移動先BAYの距離（ベイ数）
        /// </summary>
        public decimal? BTransDistance { get; set; }
        /// <summary>
        /// シフト作業中優先作業範囲
        /// </summary>
        public decimal? ShiftWkBayList { get; set; }
        /// <summary>
        /// ＢＳ作業時を分割しないベイ範囲
        /// </summary>
        public decimal? ShiftWkVehicleRange { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime? UpdateDt { get; set; }
    }
}
