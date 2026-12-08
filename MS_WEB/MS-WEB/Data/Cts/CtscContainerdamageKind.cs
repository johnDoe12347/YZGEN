using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// コンテナダメージ種類コード
    /// </summary>
    public partial class CtscContainerdamageKind
    {
        /// <summary>
        /// コンテナダメージ種類コード
        /// </summary>
        public string ContainerdamageCd { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? ContainerdamageNm { get; set; }
        /// <summary>
        /// 略称
        /// </summary>
        public string? ContainerdamageShort { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
