using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 作業時間マスタ
    /// </summary>
    public partial class CtsmWorktime
    {
        /// <summary>
        /// コンテナサイズ(20、40)
        /// </summary>
        public string ContainerSize { get; set; } = null!;
        /// <summary>
        /// 実入／空種別コード
        /// </summary>
        public string FreightStatusId { get; set; } = null!;
        /// <summary>
        /// 揚げ／積み種別
        /// </summary>
        public string OperationkindCd { get; set; } = null!;
        /// <summary>
        /// 作業時間
        /// </summary>
        public decimal WorkTime { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
