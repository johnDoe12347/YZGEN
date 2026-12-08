using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// ゾーン管理
    /// </summary>
    public partial class CtsmZone
    {
        /// <summary>
        /// ZONE NO
        /// </summary>
        public string ZoneNo { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string? ZoneNm { get; set; }
        /// <summary>
        /// ZONE区分
        /// </summary>
        public string ZoneKind { get; set; } = null!;
        /// <summary>
        /// LOCATION FROM
        /// </summary>
        public string LocationFrom { get; set; } = null!;
        /// <summary>
        /// LOCATION TO
        /// </summary>
        public string LocationTo { get; set; } = null!;
        /// <summary>
        /// X AXIS FROM
        /// </summary>
        public decimal XAxisFrom { get; set; }
        /// <summary>
        /// Y AXIS FROM
        /// </summary>
        public decimal YAxisFrom { get; set; }
        /// <summary>
        /// X AXIS TO
        /// </summary>
        public decimal XAxisTo { get; set; }
        /// <summary>
        /// Y AXIS TO
        /// </summary>
        public decimal YAxisTo { get; set; }
        /// <summary>
        /// GROUND SLOT FROM
        /// </summary>
        public string GroundSlotFrom { get; set; } = null!;
        /// <summary>
        /// GROUND SLOT TO
        /// </summary>
        public string GroundSlotTo { get; set; } = null!;
        /// <summary>
        /// 蔵置最大数
        /// </summary>
        public decimal MaximumStorage { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
