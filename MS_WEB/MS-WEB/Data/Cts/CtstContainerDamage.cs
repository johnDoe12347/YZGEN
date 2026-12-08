using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// コンテナダメージ情報
    /// </summary>
    public partial class CtstContainerDamage
    {
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string ContainerNo { get; set; } = null!;
        /// <summary>
        /// 本船ID
        /// </summary>
        public string? VesselId { get; set; }
        /// <summary>
        /// DISCHARGING VOYAGE NO
        /// </summary>
        public string? DsVoyageNo { get; set; }
        /// <summary>
        /// LOADING VOYAGE NO
        /// </summary>
        public string? LdVoyageNo { get; set; }
        /// <summary>
        /// G/C_ID
        /// </summary>
        public string? GantryCraneId { get; set; }
        /// <summary>
        /// トップチェッカオペレータID
        /// </summary>
        public string? TopOpId { get; set; }
        /// <summary>
        /// トップダメージ件数
        /// </summary>
        public decimal? TopDamageCnt { get; set; }
        /// <summary>
        /// トップダメージ
        /// </summary>
        public string? TopDamageInf { get; set; }
        /// <summary>
        /// サイドチェッカオペレータID
        /// </summary>
        public string? SideOpId { get; set; }
        /// <summary>
        /// サイドダメージ件数
        /// </summary>
        public decimal? SideDamageCnt { get; set; }
        /// <summary>
        /// サイドダメージ
        /// </summary>
        public string? SideDamageInf { get; set; }
        /// <summary>
        /// コンテナ番号違い
        /// </summary>
        public string? CorrectionContainerNo { get; set; }
        /// <summary>
        /// タイプ違い
        /// </summary>
        public string? CorrectionContainerType { get; set; }
        /// <summary>
        /// ゲート入力ダメージ
        /// </summary>
        public string? GateDamageContents { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
