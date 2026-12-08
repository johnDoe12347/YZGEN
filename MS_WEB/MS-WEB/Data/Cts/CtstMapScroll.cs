using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// マップスクロール用データ管理
    /// </summary>
    public partial class CtstMapScroll
    {
        /// <summary>
        /// 種別（C4、C3、C2、BACKYARD、VIRTUALなどのスクロール位置の種別）
        /// </summary>
        public string Kind { get; set; } = null!;
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// レーン番号
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// ブロック番号
        /// </summary>
        public decimal Block { get; set; }
        /// <summary>
        /// マップ表示用のブロック番号
        /// </summary>
        public decimal? MapBlock { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
