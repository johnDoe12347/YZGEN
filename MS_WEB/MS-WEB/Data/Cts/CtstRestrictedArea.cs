using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtstRestrictedArea
    {
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// レーン
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// ベイ番号
        /// </summary>
        public decimal Bay { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
