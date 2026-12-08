using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// コンテナ搬入出情報
    /// </summary>
    public partial class CtstContainerInout
    {
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string ContainerNo { get; set; } = null!;
        /// <summary>
        /// 船社ID
        /// </summary>
        public string? VesselownerId { get; set; }
        /// <summary>
        /// 実入／空種別コード
        /// </summary>
        public string? FreightStatusId { get; set; }
        /// <summary>
        /// 本船ID
        /// </summary>
        public string? VesselId { get; set; }
        /// <summary>
        /// LINE
        /// </summary>
        public string? Line { get; set; }
        /// <summary>
        /// DISCHARGING VOYAGE NO
        /// </summary>
        public string? DsVoyageNo { get; set; }
        /// <summary>
        /// LOADING VOYAGE NO
        /// </summary>
        public string? LdVoyageNo { get; set; }
        /// <summary>
        /// L/F区分
        /// </summary>
        public string? TranshipClassId { get; set; }
        /// <summary>
        /// POL
        /// </summary>
        public string? Pol { get; set; }
        /// <summary>
        /// 代表POD
        /// </summary>
        public string? Podgroup { get; set; }
        /// <summary>
        /// POD
        /// </summary>
        public string? Pod { get; set; }
        /// <summary>
        /// DEST
        /// </summary>
        public string? FinalDestinationNm { get; set; }
        /// <summary>
        /// カーゴ重量
        /// </summary>
        public string? CargoWeight { get; set; }
        /// <summary>
        /// 総重量
        /// </summary>
        public string? GrossWeight { get; set; }
        /// <summary>
        /// 特記事項１
        /// </summary>
        public string? Remark1 { get; set; }
        /// <summary>
        /// 特記事項２
        /// </summary>
        public string? Remark2 { get; set; }
        /// <summary>
        /// 特記事項３
        /// </summary>
        public string? Remarks { get; set; }
        /// <summary>
        /// DISTコード
        /// </summary>
        public string? Dist { get; set; }
        /// <summary>
        /// 受付ゲートレーン番号
        /// </summary>
        public string? GateLaneNo { get; set; }
        /// <summary>
        /// プラカード番号
        /// </summary>
        public string? PlacardNo { get; set; }
        /// <summary>
        /// EIR番号
        /// </summary>
        public string? EirNo { get; set; }
        /// <summary>
        /// INLAND PLACE
        /// </summary>
        public string? InlandPlaceNm { get; set; }
        /// <summary>
        /// INLAND CARRIER
        /// </summary>
        public string? InlandCarrierNm { get; set; }
        /// <summary>
        /// CARGO TYPE
        /// </summary>
        public string? CargoTypeId { get; set; }
        /// <summary>
        /// UD/OD
        /// </summary>
        public string? UdOdId { get; set; }
        /// <summary>
        /// リーファ設定温度
        /// </summary>
        public string? SetReeferTemp { get; set; }
        /// <summary>
        /// 通関有無
        /// </summary>
        public string? CustomsClearanceSw { get; set; }
        /// <summary>
        /// マル関有無
        /// </summary>
        public decimal? CustomsSw { get; set; }
        /// <summary>
        /// CSCプレート有無
        /// </summary>
        public decimal? CscPlateSw { get; set; }
        /// <summary>
        /// SEAL　MISSING
        /// </summary>
        public decimal? SealSw { get; set; }
        /// <summary>
        /// MG SET番号
        /// </summary>
        public string? MgsetNumberNm { get; set; }
        /// <summary>
        /// シール番号１
        /// </summary>
        public string? SealNumber1Nm { get; set; }
        /// <summary>
        /// シール番号２
        /// </summary>
        public string? SealNumber2Nm { get; set; }
        /// <summary>
        /// 搬出入目的コード
        /// </summary>
        public decimal? PurposeOfGateInoutId { get; set; }
        /// <summary>
        /// Booking_No
        /// </summary>
        public string? BookingNo { get; set; }
        /// <summary>
        /// SHIPPER
        /// </summary>
        public string? ShipperNm { get; set; }
        /// <summary>
        /// CONISIGNEE
        /// </summary>
        public string? ConisigneeNm { get; set; }
        /// <summary>
        /// BL No
        /// </summary>
        public string? BlNumberNm { get; set; }
        /// <summary>
        /// リース会社コード
        /// </summary>
        public string? LeaserCodeId { get; set; }
        /// <summary>
        /// 空蔵置場所
        /// </summary>
        public string? EmptyStockPointNm { get; set; }
        /// <summary>
        /// 返却／持込場所
        /// </summary>
        public string? ReturnPlaceNm { get; set; }
        /// <summary>
        /// 修理有無
        /// </summary>
        public decimal? RepairSw { get; set; }
        /// <summary>
        /// 水洗いフラグ
        /// </summary>
        public decimal? WashInFlg { get; set; }
        /// <summary>
        /// 修理場フラグ
        /// </summary>
        public decimal? RepairFlg { get; set; }
        /// <summary>
        /// IN/OUT区分
        /// </summary>
        public string? GateInoutClassNm { get; set; }
        /// <summary>
        /// 搬入出場所
        /// </summary>
        public string? DeliveryReceiptNm { get; set; }
        /// <summary>
        /// ゲート担当者
        /// </summary>
        public string? GatePersonInChargNm { get; set; }
        /// <summary>
        /// 在庫フラグ
        /// </summary>
        public decimal? StockCd { get; set; }
        /// <summary>
        /// INOUT作業種別
        /// </summary>
        public string? InoutClassCd { get; set; }
        /// <summary>
        /// INOUT処理日時
        /// </summary>
        public string? InoutManageDt { get; set; }
        /// <summary>
        /// 本船積みロック情報
        /// </summary>
        public decimal? ExportLockSw { get; set; }
        /// <summary>
        /// DIST搬出ロック情報
        /// </summary>
        public decimal? DistLockSw { get; set; }
        /// <summary>
        /// チェッカーリマークコード
        /// </summary>
        public string? CheckerRemarkCd { get; set; }
        /// <summary>
        /// チェッカーリマークメッセージ
        /// </summary>
        public string? CheckerRemarkMsg { get; set; }
        /// <summary>
        /// コンテナチェック状態(0:未チェック,1:チェック済)
        /// </summary>
        public string? Checked { get; set; }
        /// <summary>
        /// コンテナのチェックを行った端末ID
        /// </summary>
        public string? CheckedTerminalId { get; set; }
        /// <summary>
        /// 植検フラグ
        /// </summary>
        public decimal? VegetableInspectionKbn { get; set; }
        /// <summary>
        /// FF代表コンテナ番号
        /// </summary>
        public string? FfContainreNo { get; set; }
        /// <summary>
        /// 電源プラグON/OFFフラグ(0:OFF,1:仮ON,2:ON)
        /// </summary>
        public decimal PlugOnOffFlg { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
        /// <summary>
        /// ランクコード
        /// </summary>
        public string? Rank { get; set; }
        /// <summary>
        /// シール番号３
        /// </summary>
        public string? SealNumber3Nm { get; set; }
        /// <summary>
        /// コンテナ指定での搬出ロック情報（0：アンロック、１：ロック）
        /// </summary>
        public decimal? RankLockSw { get; set; }
        /// <summary>
        /// ゲート入力ダメージ
        /// </summary>
        public string? GateDamageContents { get; set; }
        /// <summary>
        /// 搬出予定日
        /// </summary>
        public DateTime? OutScheduleDt { get; set; }
        /// <summary>
        /// ランク変更日時
        /// </summary>
        public DateTime? RankChangedDt { get; set; }
        /// <summary>
        /// 卸コンテナ許可日
        /// </summary>
        public DateTime? ClearancePermitDt { get; set; }
        /// <summary>
        /// 搬入日(蔵置日)
        /// </summary>
        public DateTime? InDt { get; set; }
        /// <summary>
        /// AS DRY（0:通常、1：AS DRY）
        /// </summary>
        public decimal? AsDryFlg { get; set; }
        public string? ReserveNo { get; set; }
        public string? PositioningNo { get; set; }
        public string? OrgnlContractorCd { get; set; }
        public string? Pol5digit { get; set; }
        public string? Podgroup5digit { get; set; }
        public string? Pod5digit { get; set; }
        public string? PlaceOfReceipt { get; set; }
    }
}
