using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// EIR 実績
    /// </summary>
    public partial class CtstEirresult
    {
        /// <summary>
        /// 受付ゲート レーン番号
        /// </summary>
        public string? GateLaneNo { get; set; }
        /// <summary>
        /// 受付日時
        /// </summary>
        public DateTime? EntryTimeDt { get; set; }
        /// <summary>
        /// VAN IN
        /// </summary>
        public decimal? VanInFlg { get; set; }
        /// <summary>
        /// EXPORT IN
        /// </summary>
        public decimal? ExportInFlg { get; set; }
        /// <summary>
        /// IMPORT IN
        /// </summary>
        public decimal? ImportInFlg { get; set; }
        /// <summary>
        /// 税関 IN
        /// </summary>
        public decimal? CustomInFlg { get; set; }
        /// <summary>
        /// VAN OUT
        /// </summary>
        public decimal? VanOutFlg { get; set; }
        /// <summary>
        /// EXPORT OUT
        /// </summary>
        public decimal? ExportOutFlg { get; set; }
        /// <summary>
        /// IMPORT OUT
        /// </summary>
        public decimal? ImportOutFlg { get; set; }
        /// <summary>
        /// 税関 OUT
        /// </summary>
        public decimal? CustomOutFlg { get; set; }
        /// <summary>
        /// ターミナルオペレータＩＤ
        /// </summary>
        public string? TerminalOperatorId { get; set; }
        /// <summary>
        /// EIR番号
        /// </summary>
        public string EirNo { get; set; } = null!;
        /// <summary>
        /// IN/OUT区分
        /// </summary>
        public string? GateInoutClassNm { get; set; }
        /// <summary>
        /// T/S区分名称
        /// </summary>
        public string? TranshipClassNm { get; set; }
        /// <summary>
        /// STATUS
        /// </summary>
        public string? Status { get; set; }
        /// <summary>
        /// CONDITION
        /// </summary>
        public string? Condition { get; set; }
        /// <summary>
        /// オペレータ船社名
        /// </summary>
        public string? VesselownerNm { get; set; }
        /// <summary>
        /// 搬入出場所
        /// </summary>
        public string? DeliveryReceiptNm { get; set; }
        /// <summary>
        /// INLAND CARRIER
        /// </summary>
        public string? InlandCarrierNm { get; set; }
        /// <summary>
        /// 搬出入日時
        /// </summary>
        public string? InoutDt { get; set; }
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string? ContainerNo { get; set; }
        /// <summary>
        /// コンテナサイズ
        /// </summary>
        public string? ContainerSize { get; set; }
        /// <summary>
        /// コンテナタイプ
        /// </summary>
        public string? ContainerType { get; set; }
        /// <summary>
        /// VESSEL VOYAGE NO
        /// </summary>
        public string? VesselVoyageNoNm { get; set; }
        /// <summary>
        /// 総重量
        /// </summary>
        public string? GrossWeight { get; set; }
        /// <summary>
        /// BOOKING NO
        /// </summary>
        public string? BookingNo { get; set; }
        /// <summary>
        /// BL No
        /// </summary>
        public string? BlNumberNm { get; set; }
        /// <summary>
        /// シール番号１
        /// </summary>
        public string? SealNumber1Nm { get; set; }
        /// <summary>
        /// シール番号２
        /// </summary>
        public string? SealNumber2Nm { get; set; }
        /// <summary>
        /// SHIPPER
        /// </summary>
        public string? ShipperNm { get; set; }
        /// <summary>
        /// 荷主名
        /// </summary>
        public string? ConisigneeNm { get; set; }
        /// <summary>
        /// INLAND PLACE
        /// </summary>
        public string? InlandPlaceNm { get; set; }
        /// <summary>
        /// 返却／持込場所
        /// </summary>
        public string? ReturnPlaceNm { get; set; }
        /// <summary>
        /// POL名称
        /// </summary>
        public string? PolNm { get; set; }
        /// <summary>
        /// POD名称
        /// </summary>
        public string? PodNm { get; set; }
        /// <summary>
        /// 仕向港
        /// </summary>
        public string? PlaceOfReceiptNm { get; set; }
        /// <summary>
        /// リーファ設定温度
        /// </summary>
        public string? SetReeferTemp { get; set; }
        /// <summary>
        /// EIR 発行者
        /// </summary>
        public string? EirPublisherNm { get; set; }
        /// <summary>
        /// ヤード ロケーション
        /// </summary>
        public string? YardLocationDistCodeNm { get; set; }
        /// <summary>
        /// 票名称
        /// </summary>
        public string? Sheetname { get; set; }
        /// <summary>
        /// コンテナKINDマテリアル
        /// </summary>
        public string? ContainerKind { get; set; }
        /// <summary>
        /// HEIGHT
        /// </summary>
        public string? ContainerHeight { get; set; }
        /// <summary>
        /// 0：No checked/1：checked
        /// </summary>
        public string? DamagedFlg { get; set; }
        /// <summary>
        /// CHASSIS/BOGIE NO.（シャーシー、ボギー番号）
        /// </summary>
        public string? ChassisBogieNo { get; set; }
        /// <summary>
        /// PURPOSE　OF GATE-IN/OUT
        /// </summary>
        public string? PurposeOfGateInout { get; set; }
        /// <summary>
        /// PLACE OF DEPARTURE（出発地）DESTINATION（仕向地）
        /// </summary>
        public string? PolDest { get; set; }
        /// <summary>
        /// SCHEDULED RETURN DATETIME（返却予定日）
        /// </summary>
        public string? ScheduledReturnDt { get; set; }
        /// <summary>
        /// RETURN STATUS（返却状態）
        /// </summary>
        public string? ReturnStatus { get; set; }
        /// <summary>
        /// DAMEGE(損傷）関係 SOUND
        /// </summary>
        public string? DamegeSoundFlg { get; set; }
        /// <summary>
        /// DAMEGE(損傷）関係 DEFECTIVE
        /// </summary>
        public string? DamegeDefectiveFlg { get; set; }
        /// <summary>
        /// CLEANING(クリーニング）関係 CLEAN
        /// </summary>
        public string? CleaningCleanFlg { get; set; }
        /// <summary>
        /// CLEANING(クリーニング）関係 TO BE CLEANED
        /// </summary>
        public string? CleaningToCleanedFlg { get; set; }
        /// <summary>
        /// CHASSIS/BOGIE（シャーシ/ボギー）
        /// </summary>
        public string? ChassisBogieFlg { get; set; }
        /// <summary>
        /// REEFER UNIT（冷凍装置）
        /// </summary>
        public string? ReeferUnitFlg { get; set; }
        /// <summary>
        /// REEFER TEMPERATURE（冷凍温度） SETTING
        /// </summary>
        public string? SetReeferTempSet { get; set; }
        /// <summary>
        /// REEFER TEMPERATURE（冷凍温度） PRESENT
        /// </summary>
        public string? SetReeferTempPre { get; set; }
        /// <summary>
        /// YARD LOCATION
        /// </summary>
        public string? YardLocationNm { get; set; }
        /// <summary>
        /// DIST CODE
        /// </summary>
        public string? DistCodeNm { get; set; }
        /// <summary>
        /// B/L REMARKS
        /// </summary>
        public string? BlRemarks { get; set; }
        /// <summary>
        /// 搬入票 有無
        /// </summary>
        public string? CarryintagFlg { get; set; }
        /// <summary>
        /// 搬入票 シール番号1
        /// </summary>
        public string? CarryintagSealNumber1 { get; set; }
        /// <summary>
        /// 搬入票 シール番号2
        /// </summary>
        public string? CarryintagSealNumber2 { get; set; }
        /// <summary>
        /// 搬入票 BOOKING番号
        /// </summary>
        public string? CarryintagBookingNo { get; set; }
        /// <summary>
        /// 搬入票 揚港
        /// </summary>
        public string? CarryintagPod { get; set; }
        /// <summary>
        /// 搬入票 仕向地
        /// </summary>
        public string? CarryintagDest { get; set; }
        /// <summary>
        /// 搬入票 貨物種類
        /// </summary>
        public string? CarryintagContainerKind { get; set; }
        /// <summary>
        /// 搬入票 DG IMO/UN
        /// </summary>
        public string? CarryintagDgImoUn { get; set; }
        /// <summary>
        /// 搬入票 設定温度
        /// </summary>
        public string? CarryintagSetReeferTemp { get; set; }
        /// <summary>
        /// ゲート担当者
        /// </summary>
        public string? GateOperator { get; set; }
        /// <summary>
        /// DEST
        /// </summary>
        public string? FinalDestinationNm { get; set; }
        /// <summary>
        /// ローカル/フィーダ(L:LOCAL,F:FEEDER)
        /// </summary>
        public string? LocalFeeder { get; set; }
        /// <summary>
        /// コンテナ自重(KGS)
        /// </summary>
        public string? TareWeight { get; set; }
        /// <summary>
        /// コンテナ最大重量(自重含む)(KGS)
        /// </summary>
        public string? MaxGross { get; set; }
        /// <summary>
        /// EIR出力枚数
        /// </summary>
        public string? PrintCount { get; set; }
        /// <summary>
        /// LOADING PORT
        /// </summary>
        public string? LoadingPort { get; set; }
        /// <summary>
        /// 本船名
        /// </summary>
        public string? VesselNm { get; set; }
        /// <summary>
        /// VoyageNo
        /// </summary>
        public string? VoyageNo { get; set; }
        /// <summary>
        /// 適用繰り返し回数
        /// </summary>
        public decimal? RemarksCnt { get; set; }
        /// <summary>
        /// 適用
        /// </summary>
        public string? RemarksInf { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
