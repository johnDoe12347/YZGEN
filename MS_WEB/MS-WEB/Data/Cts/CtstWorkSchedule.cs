using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 作業予定
    /// </summary>
    public partial class CtstWorkSchedule
    {
        /// <summary>
        /// データベースに書き込んだ順番のカウンタデータベースに書き込んだ順番のカウンタ
        /// </summary>
        public decimal DbSeq { get; set; }
        /// <summary>
        /// 作業指示のユニークなID
        /// </summary>
        public string? OdrId { get; set; }
        /// <summary>
        /// 作業指示のユニークなID（FROM車輌用）
        /// </summary>
        public string? OdrIdFrom { get; set; }
        /// <summary>
        /// 作業指示のユニークなID（TO車両用）
        /// </summary>
        public string? OdrIdTo { get; set; }
        /// <summary>
        /// リーファチェッカメッセージ通知フラグ。0:無 1:FROM 2:TO 3:両方
        /// </summary>
        public string? ReeferClass { get; set; }
        /// <summary>
        /// PREFIX + 6桁数字 + チェックディジット
        /// </summary>
        public string? ContainerNo { get; set; }
        /// <summary>
        /// コンテナタイプ。コンテナタイプコードを参照の事。
        /// </summary>
        public string? ContainerType { get; set; }
        /// <summary>
        /// コンテナサイズ。コンテナサイズコードを参照の事。
        /// </summary>
        public string? ContainerSize { get; set; }
        /// <summary>
        /// コンテナタイプに紐付けされている実際の高さ。コンテナタイプコードを参照の事。
        /// </summary>
        public string? ContainerHeight { get; set; }
        /// <summary>
        /// 実際の重量（ｔ単位の記載少数点有り　例40.5t）
        /// </summary>
        public string? GrossWeight { get; set; }
        /// <summary>
        /// コンテナの空／実入り判別フラグ。実入／空種別コードを参照の事。
        /// </summary>
        public string? FreightStatusId { get; set; }
        /// <summary>
        /// 作業開始予定時間。（作業指示への処理開始時間）YPプラン作成時は、プランニンググループで同一時間
        /// </summary>
        public DateTime? StartDt { get; set; }
        /// <summary>
        /// 作業作成元の識別。ソフト管理コードを参照の事。
        /// </summary>
        public string? RequestingAgencyCd { get; set; }
        /// <summary>
        /// 作業作成元のユーザ（警告発行先として使用）
        /// </summary>
        public string? RequestingUserNm { get; set; }
        /// <summary>
        /// 作業種別コードを参照のこと。
        /// </summary>
        public string? OperationkindCd { get; set; }
        /// <summary>
        /// プライベート作業種別コードを参照のこと。
        /// </summary>
        public string? PrivateOperationkindFrom { get; set; }
        /// <summary>
        /// プライベート作業種別コードを参照のこと。
        /// </summary>
        public string? PrivateOperationkindTo { get; set; }
        /// <summary>
        /// 作業の優先度。 1:最優先 ～ 5:最低。通常3
        /// </summary>
        public string? Priority { get; set; }
        /// <summary>
        /// コンテナ蔵置元ロケーション
        /// </summary>
        public string? LocationFrom { get; set; }
        /// <summary>
        /// コンテナ蔵置先ロケーション
        /// </summary>
        public string? LocationTo { get; set; }
        /// <summary>
        /// YPプラン時に指定されるFROM BAYの繰り返し回数
        /// </summary>
        public decimal? FromBayCnt { get; set; }
        /// <summary>
        /// YPプラン時に指定されるFROM BAYの繰り返し例：A51A52A61A63…
        /// </summary>
        public string? FromBayInf { get; set; }
        /// <summary>
        /// YPプラン時に指定されるTO BAYの繰り返し回数
        /// </summary>
        public decimal? ToBayCnt { get; set; }
        /// <summary>
        /// YPプラン時に指定されるTO BAYの繰り返し例：A51A52A61A63…
        /// </summary>
        public string? ToBayInf { get; set; }
        /// <summary>
        /// YPプラン時に付与されるグループ番号
        /// </summary>
        public decimal? PlanningGroupNo { get; set; }
        /// <summary>
        /// YPプラン時に付与される作業補正レベル 0:修正無 1:FROM補正のみ  2:TO上下補正含む 3:BAY内補正含む 4:BAY間補正含む
        /// </summary>
        public decimal? WorkReviseLevelCd { get; set; }
        /// <summary>
        /// YPプラン時に付与される取り出し指定 00:指定無し 01:LDコンテナ取り出し指定  02:DSコンテナ取り出し指定 1-:システムリザーブ
        /// </summary>
        public decimal? PickOrderCd { get; set; }
        /// <summary>
        /// YPプラン時に付与される置き方指定 00:指定無し 01:LDコンテナ蔵置BAY指定  02:DSコンテナ蔵置BAY指定  03:本船シーケンス蔵置SORT指定 1-:電源有無分別蔵置指定
        /// </summary>
        public decimal? StackOrderCd { get; set; }
        /// <summary>
        /// YPプラン時に付与される蔵置方向指定 00:BAY昇順ROW昇順（Ｄｅｆ） 01:BAY昇順ROW降順指定  10:BAY降順ROW昇順指定  11:BAY降順ROW降順指定
        /// </summary>
        public decimal? StackDirectionCd { get; set; }
        /// <summary>
        /// シャーシの使用有無を指定 0:指定無し（自動判断） 1:配車を指定 
        /// </summary>
        public decimal? ChassisAllocateCd { get; set; }
        /// <summary>
        /// 使用バースのID
        /// </summary>
        public string? BerthId { get; set; }
        /// <summary>
        /// ターミナルオペレータＩＤ
        /// </summary>
        public string? TerminalOperatorId { get; set; }
        /// <summary>
        /// ゲート搬入時に入力される蔵置の指定
        /// </summary>
        public string? UdOdId { get; set; }
        /// <summary>
        /// ゲート搬入、VPプラン時に入力される貨物種別
        /// </summary>
        public string? CargoTypeId { get; set; }
        /// <summary>
        /// ゲート搬出入用の番号
        /// </summary>
        public string? PlacardNo { get; set; }
        /// <summary>
        /// 本船の名称。ゲート及びVPプラン時に付与される。
        /// </summary>
        public string? VesselId { get; set; }
        /// <summary>
        /// ゲート搬出入時のＢｏｏｋｉｎｇ Noゲート搬出入時のＢｏｏｋｉｎｇ No
        /// </summary>
        public string? BookingNo { get; set; }
        /// <summary>
        /// ゲート搬出入時のPOD
        /// </summary>
        public string? Pod { get; set; }
        /// <summary>
        /// DISCHARGING_VOYAGE_NO
        /// </summary>
        public string? DsVoyageNo { get; set; }
        /// <summary>
        /// LOADING_VOYAGE_NO
        /// </summary>
        public string? LdVoyageNo { get; set; }
        /// <summary>
        /// VPのプラン時に付与される本船プラン通しでの通番号
        /// </summary>
        public decimal? VesselMasterSerialNo { get; set; }
        public decimal? VesselLinkNo { get; set; }
        /// <summary>
        /// VPのプラン時に付与されるシーケンス番号
        /// </summary>
        public decimal? SequenceNo { get; set; }
        /// <summary>
        /// VPのプラン時に付与される荷役順番
        /// </summary>
        public decimal? CargohandlingNo { get; set; }
        /// <summary>
        /// VPのプラン時にDS,LD作業での本船側ロケーションが付与される。
        /// </summary>
        public string? VesselLocation { get; set; }
        /// <summary>
        /// FROM作業指示を送信する車輌のID
        /// </summary>
        public string? VehicleIdFrom { get; set; }
        /// <summary>
        /// TO作業指示を送信する車輌のID
        /// </summary>
        public string? VehicleIdTo { get; set; }
        /// <summary>
        /// 作業指示を送信するシャーシ車輌のID
        /// </summary>
        public string? ChassisId { get; set; }
        /// <summary>
        /// コンテナ番号の誤り確認に使用するREMARK。
        /// </summary>
        public string? ContainerNoRemark { get; set; }
        /// <summary>
        /// リーファコンテナ用の設定温度
        /// </summary>
        public string? SetReeferTemp { get; set; }
        public decimal? PowersupplyFromSw { get; set; }
        public decimal? PowersupplyToSw { get; set; }
        public decimal? OvertimeSw { get; set; }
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
        /// ゲート搬入出時のDISTコード
        /// </summary>
        public string? Dist { get; set; }
        /// <summary>
        /// L/F区分。トランシップ区分コード参照の事。L:ローカル F:フィーダ
        /// </summary>
        public string? TranshipClassId { get; set; }
        /// <summary>
        /// VPのプラン時に付与される船社　ID。
        /// </summary>
        public string? VesselownerId { get; set; }
        /// <summary>
        /// VPのプラン時に付与されるG/C　ID。
        /// </summary>
        public string? GantryCraneId { get; set; }
        /// <summary>
        /// 本船作業時の変更情報記載に使用。
        /// </summary>
        public string? AlterGantryCraneId { get; set; }
        /// <summary>
        /// 本船作業時の変更情報記載に使用。
        /// </summary>
        public decimal? AlterSequenceNo { get; set; }
        /// <summary>
        /// 本船作業時の変更情報記載に使用。
        /// </summary>
        public string? AlterCargohandlingNo { get; set; }
        /// <summary>
        /// VPのプラン時に付与されるブロック番号。
        /// </summary>
        public decimal? VesselBlockNo { get; set; }
        /// <summary>
        /// VPのプラン時に付与されるブロック順番号。
        /// </summary>
        public decimal? VesselBlockIndexNo { get; set; }
        /// <summary>
        /// チェッカの作業ブロック押下順番の制御用
        /// </summary>
        public decimal VesselBlockCounter { get; set; }
        /// <summary>
        /// VPのプラン時に付与されるHOLD／DECK識別　０：HOLD、１：DECK　２：不明
        /// </summary>
        public decimal? VesselStowageType { get; set; }
        /// <summary>
        /// 本船作業時の状態管理に使用。
        /// </summary>
        public decimal? ChassisStatus { get; set; }
        /// <summary>
        /// 本船作業時の状態管理に使用。
        /// </summary>
        public decimal? VesselNcFlag { get; set; }
        /// <summary>
        /// 本船作業時の状態管理に使用。
        /// </summary>
        public decimal? VesselStatus { get; set; }
        /// <summary>
        /// 本船作業時の状態管理に使用。
        /// </summary>
        public decimal? VesselBlockStatus { get; set; }
        /// <summary>
        /// 車輌再配置カウント情報
        /// </summary>
        public decimal? VehicleLoopCount { get; set; }
        /// <summary>
        /// 車輌再配置カウント情報(SI作業専用)
        /// </summary>
        public decimal? VehicleLoopCountSi { get; set; }
        /// <summary>
        /// 蔵置Fromの状態情報0:未チェック 1:蔵置チェック完了 2:蔵置チェックNG
        /// </summary>
        public decimal? FromStackStatusCd { get; set; }
        /// <summary>
        /// 蔵置Toの状態情報0:未チェック 1:蔵置チェック完了 2:蔵置チェックNG
        /// </summary>
        public decimal? ToStackStatusCd { get; set; }
        /// <summary>
        /// 車輌Fromの状態情報0:未チェック 1:車輌チェック完了（配車） 2:配車チェックNG3:作業中 4:車輌からの拒否 9:作業完了
        /// </summary>
        public decimal? FromVehicleStatusCd { get; set; }
        /// <summary>
        /// 車輌Toの状態情報0:未チェック 1:車輌チェック完了（配車） 2:配車チェックNG3:作業中 4:車輌からの拒否 9:作業完了
        /// </summary>
        public decimal? ToVehicleStatusCd { get; set; }
        /// <summary>
        /// 作業時の変更状態情報0:変更無し 1:TO位置変更 2:FROM位置変更3:FROM&amp;TO位置変更（2&amp;3は当面使用しない）
        /// </summary>
        public decimal? ChangeStatusCd { get; set; }
        /// <summary>
        /// 作業時の状態管理情報0:未発行 1:発行済み 2:作業拒否 8:作業完了（実績転記）9:送信処理完了（実績）
        /// </summary>
        public decimal? WorkStatusCd { get; set; }
        /// <summary>
        /// 作業予定を発行した際に使用。0:未発行 1:発行済み 2:自動で拒否（WD/DC）3:手動で拒否（車載） 4:再評価待ち 5:指示配信待ち9:発行中止
        /// </summary>
        public decimal? CargohandringIssueClass { get; set; }
        /// <summary>
        /// 作業予定発行日時（車載に発行した時間）
        /// </summary>
        public DateTime? IssueTime { get; set; }
        /// <summary>
        /// 作業保留開始時間
        /// </summary>
        public DateTime? IssueHoldTime { get; set; }
        /// <summary>
        /// 作業保留状態(0:非保留,1:保留中,2:保留解除中(作業配信処理中),9:強制保留解除要求中)
        /// </summary>
        public decimal? IssueHoldStatus { get; set; }
        /// <summary>
        /// 車両付替えフラグ（FROM）
        /// </summary>
        public decimal? VehicleChangeFrom { get; set; }
        /// <summary>
        /// 車両付替えフラグ（TO）
        /// </summary>
        public decimal? VehicleChangeTo { get; set; }
        /// <summary>
        /// 前回配車されていた車両（FROM）
        /// </summary>
        public string? BeforeVehicleFrom { get; set; }
        /// <summary>
        /// 前回配車されていた車両（TO）
        /// </summary>
        public string? BeforeVehicleTo { get; set; }
        /// <summary>
        /// コメント欄
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// 作業時の状態管理に使用。
        /// </summary>
        public decimal? DeleteFlg { get; set; }
        /// <summary>
        /// チェッカのブロック開始を行った順番
        /// </summary>
        public decimal? BlockStartSequenceNo { get; set; }
        /// <summary>
        /// チェッカの作業開始を行った順番
        /// </summary>
        public decimal? WorkStartSequenceNo { get; set; }
        /// <summary>
        /// 開始チェッカのG/C ID
        /// </summary>
        public string? StChkerGantrycraneId { get; set; }
        public string? TrailerkindCd { get; set; }
        public string? GateLaneNo { get; set; }
        public DateTime UpdateDt { get; set; }
        public string? OrgnlContractorCd { get; set; }
    }
}
