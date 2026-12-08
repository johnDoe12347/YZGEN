using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 配車条件管理テーブル
    /// </summary>
    public partial class CtstDispatchCondition
    {
        /// <summary>
        /// 車両種別(TC or TL)
        /// </summary>
        public string VehiclekindCd { get; set; } = null!;
        /// <summary>
        /// 配車モード(1:通常時(昼用),2:夜用)
        /// </summary>
        public decimal ModeCode { get; set; }
        /// <summary>
        /// ベイ通過時間(秒)
        /// </summary>
        public decimal BayTransitTime { get; set; }
        /// <summary>
        /// 移動調整時間(秒)
        /// </summary>
        public decimal MoveAdjustTime { get; set; }
        /// <summary>
        /// レーン通過時間(秒)
        /// </summary>
        public decimal LaneTransitTime { get; set; }
        /// <summary>
        /// レーン変更調整時間(秒)
        /// </summary>
        public decimal LaneChangeTime { get; set; }
        /// <summary>
        /// 蔵置作業時間(秒)
        /// </summary>
        public decimal StackingTime { get; set; }
        /// <summary>
        /// 取出作業時間(秒)
        /// </summary>
        public decimal PickingTime { get; set; }
        /// <summary>
        /// 優先作業範囲(ベイ数)
        /// </summary>
        public decimal PriorityRange { get; set; }
        /// <summary>
        /// 本船作業保有車両へのﾃﾞﾘﾊﾞﾘｰ配車可能作業範囲(ベイ数)
        /// </summary>
        public decimal VesselPriorityRange { get; set; }
        /// <summary>
        /// 同一レーン配車時にシフト優先配車対象となる範囲(ベイ数)
        /// </summary>
        public decimal ShiftPriorityRange { get; set; }
        /// <summary>
        /// シフト作業分割基準範囲(ベイ数)
        /// </summary>
        public decimal ShiftSplitRange { get; set; }
        /// <summary>
        /// 再配車判定基準時間(秒)
        /// </summary>
        public decimal RedispatchBaseTime { get; set; }
        /// <summary>
        /// 再配車時に車両を検索する縦範囲
        /// </summary>
        public decimal RedispatchVRange { get; set; }
        /// <summary>
        /// 再配車時に車両を検索する横範囲
        /// </summary>
        public decimal RedispatchHRange { get; set; }
        /// <summary>
        /// 再配車時に対象外となる作業保持数
        /// </summary>
        public decimal RedispatchExcludedWorks { get; set; }
        /// <summary>
        /// レーン変更時に作業の再割当てを行うかどうか(0:行わない,1:行う)
        /// </summary>
        public decimal ReassignOnChangeLane { get; set; }
        /// <summary>
        /// 作業開始時に作業の再割当てを行うかどうか(0:行わない,1:行う)
        /// </summary>
        public decimal ReassignOnStartWork { get; set; }
        /// <summary>
        /// 作業完了時に作業の再割当てを行うかどうか(0:行わない,1:行う)
        /// </summary>
        public decimal ReassignOnEndWork { get; set; }
        /// <summary>
        /// 異なるギャングのMOVE保有時に作業の再割当てを行うかどうか(0:行わない,1:行う)
        /// </summary>
        public decimal ReassignOnMoveWork { get; set; }
        /// <summary>
        /// 車両起動時に作業の再割当てを行うかどうか(0:行わない,1:行う)
        /// </summary>
        public decimal ReassignOnStartVehicle { get; set; }
        /// <summary>
        /// 通常再配車を行うかどうか(0:行わない,1:行う)
        /// </summary>
        public decimal ReassignNormal { get; set; }
        /// <summary>
        /// 通常配車(ゲート)を行うかどうか(0:行わない,1:行う)
        /// </summary>
        public decimal DispatchGate { get; set; }
        /// <summary>
        /// 通常配車(本船)を行うかどうか(0:行わない,1:行う)
        /// </summary>
        public decimal DispatchVessel { get; set; }
        /// <summary>
        /// 通常配車(シフト)を行うかどうか(0:行わない,1:行う)
        /// </summary>
        public decimal DispatchShift { get; set; }
        /// <summary>
        /// 同一レーンとして扱うブロック範囲
        /// </summary>
        public decimal SameLaneRange { get; set; }
        /// <summary>
        /// ﾃﾞﾘﾊﾞﾘｰ優先配車範囲(MS保有車両)
        /// </summary>
        public decimal SameLaneRangeMsHolder { get; set; }
        /// <summary>
        /// 配車除外ベイ一覧(一覧に含まれるベイ上に存在する車両は配車対象外となる)
        /// </summary>
        public string? ExcludedBays { get; set; }
        /// <summary>
        /// コストベース配車の動作モード(0:作業発行順、1:現在地優先)
        /// </summary>
        public decimal CostBaseMode { get; set; }
        /// <summary>
        /// 車両がクロスレーンに進入してから作業選択可能になるまでの時間(秒数)
        /// </summary>
        public decimal SelectableTimeOnCrosslane { get; set; }
        /// <summary>
        /// 作業選択時に参照する作業実績の時間(秒数)(0指定の場合は処理無効)
        /// </summary>
        public decimal SelectableTimeAfterEnd { get; set; }
        /// <summary>
        /// 空車両優先配車を行うかどうか(0:行わない、1:行う)
        /// </summary>
        public decimal SearchEmptyVehicle { get; set; }
        /// <summary>
        /// 空車両優先配車を行う基準ベイ範囲(作業位置がベイ範囲内の場合は空車両検索を行わない)
        /// </summary>
        public decimal NeedEmptyVehicleRange { get; set; }
        /// <summary>
        /// 空車両優先配車を行う基準作業数
        /// </summary>
        public decimal NeedEmptyVehicleBorder { get; set; }
        /// <summary>
        /// 空車両として扱う基準作業数
        /// </summary>
        public decimal EmptyVehicleBorder { get; set; }
        /// <summary>
        /// 空車両として扱う最終作業完了時からの経過時間(0の場合は無効)
        /// </summary>
        public decimal EmptyVehicleWaitingTime { get; set; }
        /// <summary>
        /// 他レーン作業の空車両再分配を行うかどうか(0:行わない、1:行う)
        /// </summary>
        public decimal ReassignEmptyVehicle { get; set; }
        /// <summary>
        /// 本船作業中判定用の実績時間範囲(秒数)
        /// </summary>
        public decimal VesselWorkResultTime { get; set; }
        /// <summary>
        /// リーファ・植検レーンの優先配車を行うかどうか(0:行わない、1:行う)
        /// </summary>
        public decimal PrioritizeOnReeferPlant { get; set; }
        /// <summary>
        /// 前回配車車両のチェックを行うかどうか(0:行わない、1:行う)
        /// </summary>
        public decimal CheckBeforeVehicle { get; set; }
        /// <summary>
        /// レーン単位での他車両作業取得処理で単一レーンや作業順で先頭レーンの作業は除外する(0:除外しない、1:除外する)
        /// </summary>
        public decimal ExcludedSingleLaneWorks { get; set; }
        /// <summary>
        /// DBの更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
