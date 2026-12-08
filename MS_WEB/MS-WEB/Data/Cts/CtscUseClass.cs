using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// エリア使用区分コードマスター
    /// </summary>
    public partial class CtscUseClass
    {
        /// <summary>
        /// エリア使用区分コード
        /// </summary>
        public decimal Code { get; set; }
        /// <summary>
        /// エリア使用区分名称
        /// </summary>
        public string? Name { get; set; }
        /// <summary>
        /// エリア担当車両名称
        /// </summary>
        public string? VehicleName { get; set; }
        /// <summary>
        /// エリア担当車両略称
        /// </summary>
        public string? VehicleShortName { get; set; }
        /// <summary>
        /// 背景色
        /// </summary>
        public decimal BackColor { get; set; }
        /// <summary>
        /// 前景色
        /// </summary>
        public decimal ForeColor { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
