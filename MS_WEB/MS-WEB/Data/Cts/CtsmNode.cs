using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// DCの経路探索で使用するノードのマスター
    /// </summary>
    public partial class CtsmNode
    {
        /// <summary>
        /// ノードを一意に識別するためのIndex
        /// </summary>
        public decimal NodeIndex { get; set; }
        /// <summary>
        /// ノード名称
        /// </summary>
        public string? NodeName { get; set; }
        /// <summary>
        /// ノードに紐付くバースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// ノードに紐付くレーン番号
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// ノードに紐付くブロック番号
        /// </summary>
        public decimal Block { get; set; }
        /// <summary>
        /// ノードに紐付くベイ番号
        /// </summary>
        public decimal Bay { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
