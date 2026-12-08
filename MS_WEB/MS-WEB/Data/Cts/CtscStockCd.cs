using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 在庫フラグ情報
    /// </summary>
    public partial class CtscStockCd
    {
        /// <summary>
        /// 在庫フラグ
        /// </summary>
        public decimal StockCd { get; set; }
        /// <summary>
        /// 在庫フラグ名称
        /// </summary>
        public string? StockCdNm { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
