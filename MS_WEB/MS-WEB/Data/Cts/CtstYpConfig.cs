using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// YP設定情報
    /// </summary>
    public partial class CtstYpConfig
    {
        /// <summary>
        /// ユーザー名
        /// </summary>
        public string UserNm { get; set; } = null!;
        /// <summary>
        /// セクション名
        /// </summary>
        public string SectionName { get; set; } = null!;
        /// <summary>
        /// キー名
        /// </summary>
        public string KeyName { get; set; } = null!;
        /// <summary>
        /// 値
        /// </summary>
        public string? KeyValue { get; set; }
        /// <summary>
        /// 項目の説明
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
