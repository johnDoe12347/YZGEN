using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 在庫更新ステータス変更履歴
    /// </summary>
    public partial class CtstChangestatusHist
    {
        /// <summary>
        /// データベースに書き込んだ順番のカウンタデータベースに書き込んだ順番のカウンタ
        /// </summary>
        public decimal DbSeq { get; set; }
        /// <summary>
        /// バースID
        /// </summary>
        public string? BerthId { get; set; }
        /// <summary>
        /// ロケーション
        /// </summary>
        public string? Location { get; set; }
        /// <summary>
        /// PREFIX + 6桁数字 + チェックディジット
        /// </summary>
        public string? ContainerNo { get; set; }
        /// <summary>
        /// コンテナサイズ。コンテナサイズコードを参照の事。
        /// </summary>
        public string? ContainerSize { get; set; }
        /// <summary>
        /// コンテナタイプ。コンテナタイプコードを参照の事。
        /// </summary>
        public string? ContainerType { get; set; }
        /// <summary>
        /// ゲート搬入出時のDISTコード
        /// </summary>
        public string? Dist { get; set; }
        /// <summary>
        /// コンテナの空／実入り判別フラグ。実入／空種別コードを参照の事。
        /// </summary>
        public string? FreightStatusId { get; set; }
        /// <summary>
        /// BL No
        /// </summary>
        public string? BlNumberNm { get; set; }
        /// <summary>
        /// Booking_No
        /// </summary>
        public string? BookingNo { get; set; }
        /// <summary>
        /// ゲート搬出入時のPOD
        /// </summary>
        public string? Pod { get; set; }
        /// <summary>
        /// シール番号１
        /// </summary>
        public string? SealNumber1Nm { get; set; }
        /// <summary>
        /// シール番号２
        /// </summary>
        public string? SealNumber2Nm { get; set; }
        /// <summary>
        /// 実際の重量（ｔ単位の記載少数点有り　例40.5t）
        /// </summary>
        public string? GrossWeight { get; set; }
        /// <summary>
        /// 本船　ID
        /// </summary>
        public string? VesselId { get; set; }
        /// <summary>
        /// DISCHARGING_VOYAGE_NO
        /// </summary>
        public string? DsVoyageNo { get; set; }
        /// <summary>
        /// LOADING_VOYAGE_NO
        /// </summary>
        public string? LdVoyageNo { get; set; }
        /// <summary>
        /// 船社　ID。
        /// </summary>
        public string? VesselownerId { get; set; }
        /// <summary>
        /// ゲート搬入、VPプラン時に入力される貨物種別
        /// </summary>
        public string? CargoTypeId { get; set; }
        /// <summary>
        /// リーファコンテナ用の設定温度
        /// </summary>
        public string? SetReeferTemp { get; set; }
        /// <summary>
        /// L/F区分。トランシップ区分コード参照の事。L:ローカル F:フィーダ
        /// </summary>
        public string? TranshipClassId { get; set; }
        /// <summary>
        /// ゲート搬出入時のPOT
        /// </summary>
        public string? Pot { get; set; }
        /// <summary>
        /// LINE
        /// </summary>
        public string? Line { get; set; }
        /// <summary>
        /// FINAL_DESTINATION
        /// </summary>
        public string? FinalDestinationNm { get; set; }
        /// <summary>
        /// ゲートリマーク１
        /// </summary>
        public string? GateRemark1 { get; set; }
        /// <summary>
        /// ゲートリマーク２
        /// </summary>
        public string? GateRemark2 { get; set; }
        /// <summary>
        /// ゲート搬入出日時
        /// </summary>
        public string? GateInDate { get; set; }
        /// <summary>
        /// ステータス。E：EXPORT、I：IMPORT、V：VAN在庫
        /// </summary>
        public string? Status { get; set; }
        /// <summary>
        /// エラーフラグ
        /// </summary>
        public decimal ErrorCnt { get; set; }
        /// <summary>
        /// 強制取込みフラグ
        /// </summary>
        public decimal? ForceFlg { get; set; }
        /// <summary>
        /// 更新日付
        /// </summary>
        public DateTime UpdateDt { get; set; }
        /// <summary>
        /// 取込み日時
        /// </summary>
        public DateTime GetDt { get; set; }
    }
}
