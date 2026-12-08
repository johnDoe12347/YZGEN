using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 船社マスタ
    /// </summary>
    public partial class CtsmVesselowner
    {
        /// <summary>
        /// 船社ID
        /// </summary>
        public string VesselownerId { get; set; } = null!;
        /// <summary>
        /// 会社名
        /// </summary>
        public string? Company { get; set; }
        /// <summary>
        /// ZIP
        /// </summary>
        public string? Zip { get; set; }
        /// <summary>
        /// 住所
        /// </summary>
        public string? Address { get; set; }
        /// <summary>
        /// 電話
        /// </summary>
        public string? Telephone { get; set; }
        /// <summary>
        /// FAX
        /// </summary>
        public string? Fax { get; set; }
        /// <summary>
        /// 国コード
        /// </summary>
        public string CountryCd { get; set; } = null!;
        /// <summary>
        /// 削除フラグ
        /// </summary>
        public string DeleteFlg { get; set; } = null!;
        /// <summary>
        /// 背景色
        /// </summary>
        public string? BackgroundRgb { get; set; }
        /// <summary>
        /// フォント色
        /// </summary>
        public string? ForegroundRgb { get; set; }
        /// <summary>
        /// 利用者判別用フラグ 0：通常(辰巳商会様扱い) 1：商船様扱い 2～9：予備
        /// </summary>
        public decimal UserFlg { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
        public string? ScacCd { get; set; }
        public string? ScacCd2 { get; set; }
        public string? ScacCd3 { get; set; }
        public string? ScacCd4 { get; set; }
        public string? ScacCd5 { get; set; }
    }
}
