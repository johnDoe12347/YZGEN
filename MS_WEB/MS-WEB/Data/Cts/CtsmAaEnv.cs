using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// AA環境設定テーブル
    /// </summary>
    public partial class CtsmAaEnv
    {
        /// <summary>
        /// 水洗い場行き搬入コンテナの作業指示発行遅延時間
        /// </summary>
        public decimal? WashInDelayIssueTime { get; set; }
    }
}
