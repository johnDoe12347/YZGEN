using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// マテリアルコード
    /// </summary>
    public partial class CtscMaterial
    {
        /// <summary>
        /// マテリアルコード
        /// </summary>
        public string MaterialCd { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? MaterialNm { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
