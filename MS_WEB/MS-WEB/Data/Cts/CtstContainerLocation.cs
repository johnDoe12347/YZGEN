using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// コンテナロケーション情報
    /// </summary>
    public partial class CtstContainerLocation
    {
        /// <summary>
        /// コンテナロケーション情報
        /// </summary>
        public string ContainerNo { get; set; } = null!;
        /// <summary>
        /// ターミナル オペレータID
        /// </summary>
        public string? TerminalOperatorId { get; set; }
        /// <summary>
        /// バースＩＤ
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// ロケーション
        /// </summary>
        public string Location { get; set; } = null!;
        /// <summary>
        /// 蔵置ステータスコード
        /// </summary>
        public decimal StoragestatusCd { get; set; }
        /// <summary>
        /// ODR_ID
        /// </summary>
        public string? OdrId { get; set; }
        /// <summary>
        /// 設定日時
        /// </summary>
        public DateTime SetDt { get; set; }
    }
}
