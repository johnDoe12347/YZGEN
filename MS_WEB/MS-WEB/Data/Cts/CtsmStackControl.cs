using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 蔵置制御情報
    /// </summary>
    public partial class CtsmStackControl
    {
        /// <summary>
        /// 20重量開始Row
        /// </summary>
        public string? Heavy20Start { get; set; }
        /// <summary>
        /// 20重量終了Row
        /// </summary>
        public string? Heavy20End { get; set; }
        /// <summary>
        /// 20軽量開始Row
        /// </summary>
        public string? Light20Start { get; set; }
        /// <summary>
        /// 20軽量終了Row
        /// </summary>
        public string? Light20End { get; set; }
        /// <summary>
        /// 20共用開始Row
        /// </summary>
        public string? Common20Start { get; set; }
        /// <summary>
        /// 20共用終了Row
        /// </summary>
        public string? Commom20End { get; set; }
        /// <summary>
        /// 20ＤＧ開始Row
        /// </summary>
        public string? Dg20Start { get; set; }
        /// <summary>
        /// 20ＤＧ終了Row
        /// </summary>
        public string? Dg20End { get; set; }
        /// <summary>
        /// 20重量判断基準
        /// </summary>
        public string? Standard20Weight { get; set; }
        /// <summary>
        /// 20UD扱い
        /// </summary>
        public string? Ud20Class { get; set; }
        /// <summary>
        /// 40混在ベイDD開始Row
        /// </summary>
        public string? Mixture40HeavyStart { get; set; }
        /// <summary>
        /// 40混在ベイDD終了Row
        /// </summary>
        public string? Mixture40HeavyEnd { get; set; }
        /// <summary>
        /// 40混在ベイDH開始Row
        /// </summary>
        public string? Mixture40LightStart { get; set; }
        /// <summary>
        /// 40混在ベイDH終了Row
        /// </summary>
        public string? Mixture40LightEnd { get; set; }
        /// <summary>
        /// 40混在ベイ共用開始Row
        /// </summary>
        public string? Mixture40CommonStart { get; set; }
        /// <summary>
        /// 40混在ベイ共用終了Row
        /// </summary>
        public string? Mixture40CommomEnd { get; set; }
        /// <summary>
        /// 40重量判断基準
        /// </summary>
        public string? Standard40Weight { get; set; }
        /// <summary>
        /// 40UD扱い
        /// </summary>
        public string? Ud40Class { get; set; }
        /// <summary>
        /// 40専用ベイ重量開始Row
        /// </summary>
        public string? Exclusive40HeavyStart { get; set; }
        /// <summary>
        /// 40専用ベイ重量終了Row
        /// </summary>
        public string? Exclusive40HeavyEnd { get; set; }
        /// <summary>
        /// 40専用ベイ軽量開始Row
        /// </summary>
        public string? Exclusive40LightStart { get; set; }
        /// <summary>
        /// 40専用ベイ軽量終了Row
        /// </summary>
        public string? Exclusive40LightEnd { get; set; }
        /// <summary>
        /// 40専用ベイ共用開始Row
        /// </summary>
        public string? Exclusive40CommonStart { get; set; }
        /// <summary>
        /// 40専用ベイ共用終了Row
        /// </summary>
        public string? Exclusive40CommomEnd { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
