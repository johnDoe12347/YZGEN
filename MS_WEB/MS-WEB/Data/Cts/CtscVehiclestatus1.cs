using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 車輌状態コード
    /// </summary>
    public partial class CtscVehiclestatus1
    {
        /// <summary>
        /// 車輌状態コード
        /// </summary>
        public decimal VehiclestatusCd { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string? VehiclestatusNm { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
