using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// マップマスター管理用
    /// </summary>
    public partial class CtsmMap
    {
        /// <summary>
        /// マップのID
        /// </summary>
        public decimal MapId { get; set; }
        /// <summary>
        /// マップの名称
        /// </summary>
        public string? MapName { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
