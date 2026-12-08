using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// コンテナ情報
    /// </summary>
    public partial class CtstContainer
    {
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string ContainerNo { get; set; } = null!;
        /// <summary>
        /// ターミナルオペレータＩＤ
        /// </summary>
        public string? TerminalOperatorId { get; set; }
        /// <summary>
        /// コンテナサイズコード
        /// </summary>
        public string? ContainerSize { get; set; }
        /// <summary>
        /// オリジナルサイズコード
        /// </summary>
        public string? ContainerOriginalSize { get; set; }
        /// <summary>
        /// コンテナタイプコード
        /// </summary>
        public string? ContainerType { get; set; }
        public string? ContainerOriginalType { get; set; }
        /// <summary>
        /// HEIGHT
        /// </summary>
        public string? ContainerHeight { get; set; }
        /// <summary>
        /// LENGTH
        /// </summary>
        public string? ContainerLength { get; set; }
        /// <summary>
        /// WIDE
        /// </summary>
        public string? ContainerWide { get; set; }
        /// <summary>
        /// マテリアル
        /// </summary>
        public string? ContainerMaterial { get; set; }
        public bool? IsFrame { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
