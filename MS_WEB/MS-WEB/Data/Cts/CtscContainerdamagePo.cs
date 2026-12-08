using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// コンテナダメージ位置コード
    /// </summary>
    public partial class CtscContainerdamagePo
    {
        /// <summary>
        /// コンテナダメージ位置コード
        /// </summary>
        public string ContainerdamagePosCd { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? ContainerdamagePosNm { get; set; }
        /// <summary>
        /// 略称
        /// </summary>
        public string? ContainerdamagePosShort { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
