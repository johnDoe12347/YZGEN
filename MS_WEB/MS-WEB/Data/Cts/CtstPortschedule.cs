using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 本船入港予定
    /// </summary>
    public partial class CtstPortschedule
    {
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// 本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// DISCHARGING_VOYAGE_NO
        /// </summary>
        public string DsVoyageNo { get; set; } = null!;
        /// <summary>
        /// LOADING_VOYAGE_NO
        /// </summary>
        public string LdVoyageNo { get; set; } = null!;
        /// <summary>
        /// ターミナル オペレータID
        /// </summary>
        public string TerminalOperatorId { get; set; } = null!;
        /// <summary>
        /// 船社ID
        /// </summary>
        public string? VesselownerId { get; set; }
        /// <summary>
        /// LINE
        /// </summary>
        public string? Line { get; set; }
        /// <summary>
        /// 前港
        /// </summary>
        public string? PortOfBefore { get; set; }
        /// <summary>
        /// POD 2nd
        /// </summary>
        public string? PortOfNextDestination { get; set; }
        /// <summary>
        /// 最終仕向港
        /// </summary>
        public string? PortOfFinalDestination { get; set; }
        /// <summary>
        /// ETA
        /// </summary>
        public DateTime? EtaDt { get; set; }
        /// <summary>
        /// ETD
        /// </summary>
        public DateTime? EtdDt { get; set; }
        /// <summary>
        /// ATA
        /// </summary>
        public DateTime? AtaDt { get; set; }
        /// <summary>
        /// ATD
        /// </summary>
        public DateTime? AtdDt { get; set; }
        /// <summary>
        /// 荷役開始日時
        /// </summary>
        public DateTime? CargohandlingStartDt { get; set; }
        /// <summary>
        /// 荷役終了日時
        /// </summary>
        public DateTime? CargohandlingEndDt { get; set; }
        /// <summary>
        /// CY　CUT 年月日
        /// </summary>
        public DateTime? CycutDt { get; set; }
        /// <summary>
        /// CY OPEN 年月日
        /// </summary>
        public DateTime? CyopenDt { get; set; }
        /// <summary>
        /// CFS CUT 年月日
        /// </summary>
        public DateTime? CfscutDt { get; set; }
        /// <summary>
        /// LOADED_DATE
        /// </summary>
        public DateTime? LoadedDateDt { get; set; }
        /// <summary>
        /// GATE IN CY
        /// </summary>
        public string? GateInCyNm { get; set; }
        /// <summary>
        /// 本船仕役
        /// </summary>
        public string? VesselSiyakuNm { get; set; }
        /// <summary>
        /// フルス
        /// </summary>
        public string? FulsuNm { get; set; }
        /// <summary>
        /// 特殊貨物
        /// </summary>
        public string? SpecialfreightNm { get; set; }
        /// <summary>
        /// 積みリスト取得
        /// </summary>
        public string? LoadingListCnt { get; set; }
        /// <summary>
        /// ハウス ビットバースID
        /// </summary>
        public string? HouseBitBerth { get; set; }
        /// <summary>
        /// ハウス ビット位置
        /// </summary>
        public string? HouseBitPosition { get; set; }
        /// <summary>
        /// 接舷向きコード
        /// </summary>
        public string? AlongSideId { get; set; }
        /// <summary>
        /// 揚荷数 20FT
        /// </summary>
        public decimal? DischargingContainer20ftCnt { get; set; }
        /// <summary>
        /// 揚荷数 40FT
        /// </summary>
        public decimal? DischargingContainer40ftCnt { get; set; }
        /// <summary>
        /// 積荷数 20FT
        /// </summary>
        public decimal? LoadingContainer20ftCnt { get; set; }
        /// <summary>
        /// 積荷数 40FT
        /// </summary>
        public decimal? LoadingContainer40ftCnt { get; set; }
        /// <summary>
        /// シフト 20FT（セルセル）
        /// </summary>
        public decimal? ShiftCel2cel20ftCnt { get; set; }
        /// <summary>
        /// シフト 40FT（セルセル）
        /// </summary>
        public decimal? ShiftCel2cel40ftCnt { get; set; }
        /// <summary>
        /// シフト 20FT（ワンスランド）
        /// </summary>
        public decimal? ShiftOnceland20ftCnt { get; set; }
        /// <summary>
        /// シフト 40FT（ワンスランド）
        /// </summary>
        public decimal? ShiftOnceland40ftCnt { get; set; }
        /// <summary>
        /// 取り扱い合計
        /// </summary>
        public decimal? HandlingTotalsCnt { get; set; }
        /// <summary>
        /// ギャング数
        /// </summary>
        public decimal? NumberOfGangCnt { get; set; }
        /// <summary>
        /// G/C1 
        /// </summary>
        public string? GantryCraneId1 { get; set; }
        /// <summary>
        /// G/C2
        /// </summary>
        public string? GantryCraneId2 { get; set; }
        /// <summary>
        /// G/C3
        /// </summary>
        public string? GantryCraneId3 { get; set; }
        /// <summary>
        /// G/C4
        /// </summary>
        public string? GantryCraneId4 { get; set; }
        /// <summary>
        /// G/C5
        /// </summary>
        public string? GantryCraneId5 { get; set; }
        /// <summary>
        /// G/C1の作業開始予定日時
        /// </summary>
        public DateTime? Gc1StartDt { get; set; }
        /// <summary>
        /// G/C1の作業終了予定日時
        /// </summary>
        public DateTime? Gc1EndDt { get; set; }
        /// <summary>
        /// G/C2の作業開始予定日時
        /// </summary>
        public DateTime? Gc2StartDt { get; set; }
        /// <summary>
        /// G/C2の作業終了予定日時
        /// </summary>
        public DateTime? Gc2EndDt { get; set; }
        /// <summary>
        /// G/C3の作業開始予定日時
        /// </summary>
        public DateTime? Gc3StartDt { get; set; }
        /// <summary>
        /// G/C3の作業終了予定日時
        /// </summary>
        public DateTime? Gc3EndDt { get; set; }
        /// <summary>
        /// G/C4の作業開始予定日時
        /// </summary>
        public DateTime? Gc4StartDt { get; set; }
        /// <summary>
        /// G/C4の作業終了予定日時
        /// </summary>
        public DateTime? Gc4EndDt { get; set; }
        /// <summary>
        /// 特記事項 1（輸入）
        /// </summary>
        public string? RemarkDischarge { get; set; }
        /// <summary>
        /// 特記事項 2（輸出）
        /// </summary>
        public string? RemarkLoading { get; set; }
        /// <summary>
        /// 特記事項 3（本船）
        /// </summary>
        public string? RemarkVessel { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// 本船作業ステータス
        /// </summary>
        public decimal? VesselWorkSts { get; set; }
        public decimal? VesselWorkEnd { get; set; }
        /// <summary>
        /// 本船プランステータス
        /// </summary>
        public decimal? VesselPlanSts { get; set; }
        /// <summary>
        /// 削除フラグ
        /// </summary>
        public decimal? DeleteFlg { get; set; }
        /// <summary>
        /// 本船積みFFコンテナのバンドル情報
        /// </summary>
        public string? BdlGrp { get; set; }
        /// <summary>
        /// 本船作業開始ステータス
        /// </summary>
        public decimal? VesselStartSts { get; set; }
        /// <summary>
        /// 揚げ作業終了ステータス
        /// </summary>
        public decimal? VesselDischargingSts { get; set; }
        /// <summary>
        /// 積み作業終了ステータス
        /// </summary>
        public decimal? VesselLoadingSts { get; set; }
        /// <summary>
        /// 本船揚げ作業終了日時
        /// </summary>
        public DateTime? DsEndDt { get; set; }
        /// <summary>
        /// 揚げエリア管理画面の確保済みエリア描画用
        /// </summary>
        public string? DisAreaBackcolor { get; set; }
        /// <summary>
        /// リーファレーンはテナー1機に配車する（0:GC別、1:テナー1機）
        /// </summary>
        public decimal? IgnoreDifgcReefer { get; set; }
        /// <summary>
        /// 植検レーンはテナー1機に配車する（0:GC別、1:テナー1機）
        /// </summary>
        public decimal? IgnoreDifgcInspection { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
        /// <summary>
        /// 元請コード
        /// </summary>
        public string? OrgnlContractorCd { get; set; }
        /// <summary>
        /// 内航船フラグ（0：外航船、1：内航船）
        /// </summary>
        public decimal? CoastLineFlg { get; set; }
        /// <summary>
        /// 確定フラグ（0：未確定、1：確定）
        /// </summary>
        public decimal? FixedFlg { get; set; }
        /// <summary>
        /// &quot;ON Dockフラグ（ON Dock：1、OFF Dock：2）&quot;
        /// </summary>
        public string? OndockFlg { get; set; }
        public DateTime? Gc5StartDt { get; set; }
        public DateTime? Gc5EndDt { get; set; }
    }
}
