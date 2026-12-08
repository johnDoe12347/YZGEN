using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// リーファ作業管理
    /// </summary>
    public partial class CtstReeferWork
    {
        /// <summary>
        /// リーファ作業指示のユニークなID
        /// </summary>
        public decimal DbSeq { get; set; }
        /// <summary>
        /// 対象作業指示のDB_SEQ
        /// </summary>
        public decimal TargetDbSeq { get; set; }
        /// <summary>
        /// 対象作業指示のODR_ID
        /// </summary>
        public string? TargetOdrId { get; set; }
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string ContainerNo { get; set; } = null!;
        /// <summary>
        /// 荷繰りの親コンテナ番号
        /// </summary>
        public string? GroupContainerNo { get; set; }
        /// <summary>
        /// リーファフラグ
        /// </summary>
        public string? ReeferClass { get; set; }
        /// <summary>
        /// 作業種別コード
        /// </summary>
        public string? OperationkindCd { get; set; }
        /// <summary>
        /// プライベート作業種別コード(From)
        /// </summary>
        public string? PrivateOperationkindFrom { get; set; }
        /// <summary>
        /// プライベート作業種別コード(To)
        /// </summary>
        public string? PrivateOperationkindTo { get; set; }
        /// <summary>
        /// バースID
        /// </summary>
        public string? BerthId { get; set; }
        /// <summary>
        /// コンテナ蔵置元ロケーション
        /// </summary>
        public string? LocationFrom { get; set; }
        /// <summary>
        /// コンテナ蔵置先ロケーション
        /// </summary>
        public string? LocationTo { get; set; }
        /// <summary>
        /// マーシャリングプラン番号
        /// </summary>
        public decimal? PlanningGroupNo { get; set; }
        /// <summary>
        /// プラカード番号
        /// </summary>
        public string? PlacardNo { get; set; }
        /// <summary>
        /// 本船荷役順
        /// </summary>
        public string? AlterCargohandlingNo { get; set; }
        /// <summary>
        /// リーファ作業種別
        /// </summary>
        public decimal? RefWorkStatusCd { get; set; }
        /// <summary>
        /// 荷繰りフラグ
        /// </summary>
        public decimal? ShiftFlg { get; set; }
        /// <summary>
        /// RC利用者判別用フラグ 0：通常(辰巳商会様扱い) 1：商船様扱い 2～9：予備
        /// </summary>
        public decimal UserFlg { get; set; }
        /// <summary>
        /// レコード作成日時
        /// </summary>
        public DateTime CreateDt { get; set; }
        /// <summary>
        /// DBの更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
