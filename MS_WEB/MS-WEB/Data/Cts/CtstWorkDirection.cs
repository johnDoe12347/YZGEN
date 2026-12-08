using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 作業指示
    /// </summary>
    public partial class CtstWorkDirection
    {
        /// <summary>
        /// ＯＤＲ　ＩＤ
        /// </summary>
        public string OdrId { get; set; } = null!;
        /// <summary>
        /// ＯＤＲ　ＩＤ_FROM
        /// </summary>
        public string? OdrIdFrom { get; set; }
        /// <summary>
        /// ＯＤＲ　ＩＤ_TO
        /// </summary>
        public string? OdrIdTo { get; set; }
        /// <summary>
        /// ＧＲＯＵＰ　ＩＤ
        /// </summary>
        public string? GroupId { get; set; }
        /// <summary>
        /// リーファ通知フラグ
        /// </summary>
        public string? ReeferClass { get; set; }
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string? ContainerNo { get; set; }
        /// <summary>
        /// コンテナタイプ
        /// </summary>
        public string? ContainerType { get; set; }
        /// <summary>
        /// コンテナサイズ
        /// </summary>
        public string? ContainerSize { get; set; }
        /// <summary>
        /// ＨＥＩＧＨＴ
        /// </summary>
        public string? ContainerHeight { get; set; }
        /// <summary>
        /// 総重量
        /// </summary>
        public string? GrossWeight { get; set; }
        /// <summary>
        /// 実入／空種別コード
        /// </summary>
        public string? FreightStatusId { get; set; }
        /// <summary>
        /// 指示作成日時
        /// </summary>
        public DateTime? WorkCreationDt { get; set; }
        /// <summary>
        /// 発行元種別
        /// </summary>
        public string? RequestingAgencyCd { get; set; }
        /// <summary>
        /// 発行ユーザ
        /// </summary>
        public string? RequestingUserNm { get; set; }
        /// <summary>
        /// 作業種別コード
        /// </summary>
        public string? OperationkindCd { get; set; }
        /// <summary>
        /// プライベート作業種別FROMコード
        /// </summary>
        public string? PrivateOperationkindFrom { get; set; }
        /// <summary>
        /// プライベート作業種別TOコード
        /// </summary>
        public string? PrivateOperationkindTo { get; set; }
        /// <summary>
        /// FROM
        /// </summary>
        public string? LocationFrom { get; set; }
        /// <summary>
        /// TO
        /// </summary>
        public string? LocationTo { get; set; }
        /// <summary>
        /// FROM BAY繰り返し回数
        /// </summary>
        public decimal? FromBayCnt { get; set; }
        /// <summary>
        /// FROM BAY
        /// </summary>
        public string? FromBayInf { get; set; }
        /// <summary>
        /// TO BAY繰り返し回数
        /// </summary>
        public decimal? ToBayCnt { get; set; }
        /// <summary>
        /// TO BAY
        /// </summary>
        public string? ToBayInf { get; set; }
        /// <summary>
        /// プランニンググループ
        /// </summary>
        public decimal? PlanningGroupNo { get; set; }
        /// <summary>
        /// 作業補正レベル
        /// </summary>
        public decimal? WorkReviseLevelCd { get; set; }
        /// <summary>
        /// 取り出し種別指定
        /// </summary>
        public decimal? PickOrderCd { get; set; }
        /// <summary>
        /// 蔵置種別指定
        /// </summary>
        public decimal? StackOrderCd { get; set; }
        /// <summary>
        /// 蔵置方向指定
        /// </summary>
        public decimal? StackDirectionCd { get; set; }
        /// <summary>
        /// シャーシ使用指定
        /// </summary>
        public decimal? ChassisAllocateCd { get; set; }
        /// <summary>
        /// プラカード番号
        /// </summary>
        public string? PlacardNo { get; set; }
        /// <summary>
        /// バースID
        /// </summary>
        public string? BerthId { get; set; }
        public string? TerminalOperatorId { get; set; }
        /// <summary>
        /// UD/OD
        /// </summary>
        public string? UdOdId { get; set; }
        /// <summary>
        /// CARGO TYPE
        /// </summary>
        public string? CargoTypeId { get; set; }
        /// <summary>
        /// 本船ＩＤ
        /// </summary>
        public string? VesselId { get; set; }
        /// <summary>
        /// Booking_No
        /// </summary>
        public string? BookingNo { get; set; }
        /// <summary>
        /// ＰＯＤ
        /// </summary>
        public string? Pod { get; set; }
        /// <summary>
        /// DISCHARGING VOYAGE NO
        /// </summary>
        public string? DsVoyageNo { get; set; }
        /// <summary>
        /// LOADING VOYAGE NO
        /// </summary>
        public string? LdVoyageNo { get; set; }
        /// <summary>
        /// SEQUENCE_NO
        /// </summary>
        public decimal? SequenceNo { get; set; }
        /// <summary>
        /// 荷役順番号
        /// </summary>
        public decimal? CargohandlingNo { get; set; }
        /// <summary>
        /// 車輌ID FROM
        /// </summary>
        public string? VehicleIdFrom { get; set; }
        /// <summary>
        /// 車輌ID TO
        /// </summary>
        public string? VehicleIdTo { get; set; }
        /// <summary>
        /// シャーシＩＤ
        /// </summary>
        public string? ChassisId { get; set; }
        /// <summary>
        /// 車両ＦＲＯＭ　担当オペレータ
        /// </summary>
        public string? VehicleOperatorFrom { get; set; }
        /// <summary>
        /// 車両ＴＯ 担当オペレータ
        /// </summary>
        public string? VehicleOperatorTo { get; set; }
        /// <summary>
        /// 修正コンテナ番号
        /// </summary>
        public string? ContainerNoRemark { get; set; }
        /// <summary>
        /// リーファ設定温度
        /// </summary>
        public string? SetReeferTemp { get; set; }
        /// <summary>
        /// リーファ電源FROM
        /// </summary>
        public decimal? PowersupplyFromSw { get; set; }
        /// <summary>
        /// リーファ電源TO
        /// </summary>
        public decimal? PowersupplyToSw { get; set; }
        /// <summary>
        /// 定期時間超過通知フラグ
        /// </summary>
        public string? OvertimeSw { get; set; }
        /// <summary>
        /// 水洗いフラグ
        /// </summary>
        public decimal? WashInFlg { get; set; }
        /// <summary>
        /// 本船 植物-動物検査フラグ
        /// </summary>
        public decimal? VegetableInspectionKbn { get; set; }
        /// <summary>
        /// ＦＦ代表コンテナＮｏ
        /// </summary>
        public string? FfContainreNo { get; set; }
        /// <summary>
        /// 修理場フラグ
        /// </summary>
        public decimal? RepairFlg { get; set; }
        /// <summary>
        /// ＤＩＳＴコード
        /// </summary>
        public string? Dist { get; set; }
        /// <summary>
        /// 車輌FROM作業開始時間
        /// </summary>
        public DateTime? VehicleWorkStartFromDt { get; set; }
        /// <summary>
        /// 車輌FROM作業完了時間
        /// </summary>
        public DateTime? VehicleWorkEndFromDt { get; set; }
        /// <summary>
        /// 車輌TO作業開始時間
        /// </summary>
        public DateTime? VehicleWorkStartToDt { get; set; }
        /// <summary>
        /// 車輌TO作業完了時間
        /// </summary>
        public DateTime? VehicleWorkEndToDt { get; set; }
        /// <summary>
        /// 運用G/C_ID
        /// </summary>
        public string? AlterGantryCraneId { get; set; }
        /// <summary>
        /// 運用SEQUENCE_NO
        /// </summary>
        public decimal? AlterSequenceNo { get; set; }
        /// <summary>
        /// 運用荷役順番号
        /// </summary>
        public string? AlterCargohandlingNo { get; set; }
        /// <summary>
        /// L/F区分
        /// </summary>
        public string? TranshipClassId { get; set; }
        /// <summary>
        /// 車輌再配置カウンタ
        /// </summary>
        public decimal? VehicleLoopCount { get; set; }
        /// <summary>
        /// 蔵置FROM状態
        /// </summary>
        public decimal? FromStackStatusCd { get; set; }
        /// <summary>
        /// 蔵置TO状態
        /// </summary>
        public decimal? ToStackStatusCd { get; set; }
        /// <summary>
        /// 車輌FROM状態
        /// </summary>
        public decimal? FromVehicleStatusCd { get; set; }
        /// <summary>
        /// 車輌TO状態
        /// </summary>
        public decimal? ToVehicleStatusCd { get; set; }
        /// <summary>
        /// 作業変更状態
        /// </summary>
        public decimal? ChangeStatusCd { get; set; }
        /// <summary>
        /// 作業ステータス
        /// </summary>
        public decimal? WorkStatusCd { get; set; }
        /// <summary>
        /// 経路カウンター
        /// </summary>
        public decimal CourseCnt { get; set; }
        /// <summary>
        /// ＤＣ経路情報
        /// </summary>
        public string? CourseInf { get; set; }
        public string? TrailerkindCd { get; set; }
        public string? GateLaneNo { get; set; }
        public DateTime UpdateDt { get; set; }
        public string? OrgnlContractorCd { get; set; }
    }
}
