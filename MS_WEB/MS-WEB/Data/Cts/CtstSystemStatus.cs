using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtstSystemStatus
    {
        /// <summary>
        /// システム状態
        /// </summary>
        public string? System { get; set; }
        /// <summary>
        /// ホスト接続状態
        /// </summary>
        public string? Host { get; set; }
        /// <summary>
        /// Y.O接続状態
        /// </summary>
        public string? Yo { get; set; }
        /// <summary>
        /// Y.O.S接続状態
        /// </summary>
        public string? Yos { get; set; }
        /// <summary>
        /// データベース接続状態
        /// </summary>
        public string? Db { get; set; }
        /// <summary>
        /// A.A接続状態
        /// </summary>
        public string? Aa { get; set; }
        /// <summary>
        /// D.C接続状態
        /// </summary>
        public string? Dc { get; set; }
        /// <summary>
        /// W.D接続状態
        /// </summary>
        public string? Wd { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime? UpdateDt { get; set; }
    }
}
