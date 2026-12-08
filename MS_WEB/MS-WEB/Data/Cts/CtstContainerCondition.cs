using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// コンテナ動静情報
    /// </summary>
    public partial class CtstContainerCondition
    {
        /// <summary>
        /// DB_SEQ
        /// </summary>
        public decimal DbSeq { get; set; }
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string? ContainerNo { get; set; }
        /// <summary>
        /// 発行元種別
        /// </summary>
        public string? RequestingAgencyCd { get; set; }
        /// <summary>
        /// 作業種別コード
        /// </summary>
        public string? OperationkindCd { get; set; }
        /// <summary>
        /// 処理種別コード
        /// </summary>
        public decimal? ProcessingKindCd { get; set; }
        /// <summary>
        /// ＯＤＲ　ＩＤ
        /// </summary>
        public string? OdrId { get; set; }
        /// <summary>
        /// FROM
        /// </summary>
        public string? LocationFrom { get; set; }
        /// <summary>
        /// TO
        /// </summary>
        public string? LocationTo { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
