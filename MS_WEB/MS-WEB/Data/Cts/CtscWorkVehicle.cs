using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 作業該当車輌情報
    /// </summary>
    public partial class CtscWorkVehicle
    {
        /// <summary>
        /// 作業該当車輌
        /// </summary>
        public decimal WorkVehicleCd { get; set; }
        /// <summary>
        /// 作業該当車輌名称
        /// </summary>
        public string WorkVehicleNm { get; set; } = null!;
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
