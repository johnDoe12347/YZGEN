using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtstRouteInfo
    {
        /// <summary>
        /// ODRID
        /// </summary>
        public string OdrId { get; set; } = null!;
        /// <summary>
        /// FROMまたはTOのODRIDが入る
        /// </summary>
        public string TargetOdrId { get; set; } = null!;
        /// <summary>
        /// 車両ID
        /// </summary>
        public string? VehicleId { get; set; }
        /// <summary>
        /// 経路の数（現状MAX4）
        /// </summary>
        public decimal CourseCnt { get; set; }
        /// <summary>
        /// T/Cへの経路指示保存領域
        /// </summary>
        public string? CourseInf { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
