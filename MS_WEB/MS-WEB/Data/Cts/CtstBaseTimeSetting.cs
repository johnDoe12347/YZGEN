using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 可変基準時間用設定管理テーブル
    /// </summary>
    public partial class CtstBaseTimeSetting
    {
        /// <summary>
        /// 可変基準時間の計算に用いる作業件数
        /// </summary>
        public decimal WorkCount { get; set; }
        /// <summary>
        /// 可変基準時間の計算に使用する平均値用の係数(%)
        /// </summary>
        public decimal BaseTimeCoef { get; set; }
        /// <summary>
        /// 異常値判定用の係数(1～3)
        /// </summary>
        public decimal OutlierCoef { get; set; }
        /// <summary>
        /// 日次リセットを行うかどうかのフラグ(0:行わない、1:行う)
        /// </summary>
        public decimal DailyResetFlg { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime? UpdateDt { get; set; }
    }
}
