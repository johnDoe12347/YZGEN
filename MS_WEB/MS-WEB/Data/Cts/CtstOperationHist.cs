using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 作業予定操作履歴管理テーブル
    /// </summary>
    public partial class CtstOperationHist
    {
        /// <summary>
        /// 操作履歴管理用Index
        /// </summary>
        public decimal OperationIndex { get; set; }
        /// <summary>
        /// 操作対象作業予定のDB_SEQ
        /// </summary>
        public decimal TargetDbSeq { get; set; }
        /// <summary>
        /// 操作対象作業予定のODR_ID
        /// </summary>
        public string TargetOdrId { get; set; } = null!;
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string ContainerNo { get; set; } = null!;
        /// <summary>
        /// Fromロケーション
        /// </summary>
        public string? LocationFrom { get; set; }
        /// <summary>
        /// Toロケーション
        /// </summary>
        public string? LocationTo { get; set; }
        /// <summary>
        /// バースID
        /// </summary>
        public string? BerthId { get; set; }
        /// <summary>
        /// 作業種別
        /// </summary>
        public string? OperationkindCd { get; set; }
        /// <summary>
        /// 車両IDFrom
        /// </summary>
        public string? VehicleIdFrom { get; set; }
        /// <summary>
        /// 車両IDTo
        /// </summary>
        public string? VehicleIdTo { get; set; }
        /// <summary>
        /// 操作タイプ
        /// </summary>
        public decimal OperationType { get; set; }
        /// <summary>
        /// オペレータ
        /// </summary>
        public string Operator { get; set; } = null!;
        /// <summary>
        /// オペレータ名
        /// </summary>
        public string? OperatorName { get; set; }
        /// <summary>
        /// 操作日時
        /// </summary>
        public DateTime OperationDate { get; set; }
        public string FromTo { get; set; } = null!;
        /// <summary>
        /// 備考
        /// </summary>
        public string? Note { get; set; }
        /// <summary>
        /// DBの更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
