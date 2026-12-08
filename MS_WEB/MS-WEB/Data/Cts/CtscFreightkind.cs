using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 貨物種類コード
    /// </summary>
    public partial class CtscFreightkind
    {
        /// <summary>
        /// 貨物種類コード
        /// </summary>
        public string FreightkindCd { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? FreightkindNm { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
