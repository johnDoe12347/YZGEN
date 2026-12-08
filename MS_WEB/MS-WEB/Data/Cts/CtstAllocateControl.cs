using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// アロケーション制御情報
    /// </summary>
    public partial class CtstAllocateControl
    {
        /// <summary>
        /// 1BAY基本蔵置数
        /// </summary>
        public decimal? Basic1bay { get; set; }
        /// <summary>
        /// 1BAY設定最小数
        /// </summary>
        public decimal? Min1bay { get; set; }
        /// <summary>
        /// 1BAY設定最大数
        /// </summary>
        public decimal? Max1bay { get; set; }
        /// <summary>
        /// 2BAY設定最小数
        /// </summary>
        public decimal? Min2bay { get; set; }
        /// <summary>
        /// 40DH専用BAY設定条件数
        /// </summary>
        public decimal? Min40 { get; set; }
        /// <summary>
        /// 40DH専用BAY設定最小数
        /// </summary>
        public decimal? Min40dh { get; set; }
        /// <summary>
        /// 確保サイクルタイム
        /// </summary>
        public string? EntryTime { get; set; }
        /// <summary>
        /// 40ft禁止BAY
        /// </summary>
        public string? Prohibition40 { get; set; }
        /// <summary>
        /// 20ft禁止BAY
        /// </summary>
        public string? Prohibition20 { get; set; }
        /// <summary>
        /// ブルドージング対象在庫の閾値
        /// </summary>
        public decimal? BdShift { get; set; }
        /// <summary>
        /// 空きエリア数不足予測時の確保閾値
        /// </summary>
        public decimal? EmptyAreaMin { get; set; }
        /// <summary>
        /// BOOKING増加数に対するエリア確保閾値
        /// </summary>
        public decimal? IncreaseMin { get; set; }
    }
}
