using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 作業基準時間履歴管理用テーブル
    /// </summary>
    public partial class CtstWorkBaseTimeHist
    {
        /// <summary>
        /// 可変基準時間(分)
        /// </summary>
        public decimal BaseTime { get; set; }
        /// <summary>
        /// 計算に使用した作業履歴の最小Index
        /// </summary>
        public decimal MinOperationIndex { get; set; }
        /// <summary>
        /// 計算に使用した作業履歴の最大Index
        /// </summary>
        public decimal MaxOperationIndex { get; set; }
        /// <summary>
        /// 標準偏差値
        /// </summary>
        public decimal Stddev { get; set; }
        /// <summary>
        /// 異常値を除いた平均値
        /// </summary>
        public decimal Avg { get; set; }
        /// <summary>
        /// 異常値
        /// </summary>
        public decimal Outlier { get; set; }
        /// <summary>
        /// 設定値(作業件数)
        /// </summary>
        public decimal WorkCount { get; set; }
        /// <summary>
        /// 設定値(基準時間係数)
        /// </summary>
        public decimal BaseTimeCoef { get; set; }
        /// <summary>
        /// 設定値(異常値係数)
        /// </summary>
        public decimal OutlierCoef { get; set; }
        /// <summary>
        /// 設定値(日次リセットフラグ)
        /// </summary>
        public decimal DailyResetFlg { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime? UpdateDt { get; set; }
    }
}
