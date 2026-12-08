using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtsmUseArea
    {
        /// <summary>
        /// バースＩＤ
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// 船社ＩＤ
        /// </summary>
        public string VesselownerId { get; set; } = null!;
        /// <summary>
        /// ヤードLANE
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// BAY番号　BLOCK毎の場合0を設定
        /// </summary>
        public decimal Bay { get; set; }
        /// <summary>
        /// BLOCK番号
        /// </summary>
        public decimal Block { get; set; }
        /// <summary>
        /// 確保順番
        /// </summary>
        public decimal SecuredTurn { get; set; }
        /// <summary>
        /// 確保方向フラグLANE内での確保方向（０：昇順　１：降順）
        /// </summary>
        public decimal Diflg { get; set; }
        /// <summary>
        /// 揚げ積みLANEの識別（DS:揚げ、LD:積み、OTHER:混載）
        /// </summary>
        public string DsLdKind { get; set; } = null!;
        /// <summary>
        /// コンテナ種別（D:ドライ、R:リーファー、E:空、I:植検）
        /// </summary>
        public string ContainerSb { get; set; } = null!;
        /// <summary>
        /// DB更新日付
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
