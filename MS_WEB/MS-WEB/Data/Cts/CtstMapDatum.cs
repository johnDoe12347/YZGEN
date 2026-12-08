using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// マップ表示用データ管理
    /// </summary>
    public partial class CtstMapDatum
    {
        /// <summary>
        /// 所属するマップのID
        /// </summary>
        public decimal MapId { get; set; }
        /// <summary>
        /// アイテムを一意に識別するためのID
        /// </summary>
        public decimal ItemIndex { get; set; }
        /// <summary>
        /// アイテムの種類（1:レーン、2:施設、3:その他 4：レーン名称）
        /// </summary>
        public decimal ItemType { get; set; }
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// レーン番号
        /// </summary>
        public string? Lane { get; set; }
        /// <summary>
        /// ブロック番号
        /// </summary>
        public decimal? Block { get; set; }
        /// <summary>
        /// マップ表示用のブロック番号
        /// </summary>
        public decimal? MapBlock { get; set; }
        /// <summary>
        /// 開始ベイ番号
        /// </summary>
        public decimal? BayFrom { get; set; }
        /// <summary>
        /// 終了ベイ番号
        /// </summary>
        public decimal? BayTo { get; set; }
        /// <summary>
        /// エリア使用区分(1:ロケーション,2:バンプール,3:両方)
        /// </summary>
        public decimal? DispUseClass { get; set; }
        /// <summary>
        /// ベイ番号の表示位置(1:上,2:下,3:右,4:左)
        /// </summary>
        public decimal? BayPosition { get; set; }
        /// <summary>
        /// 施設コード
        /// </summary>
        public string? FacilityCode { get; set; }
        /// <summary>
        /// 施設名称
        /// </summary>
        public string? FacilityName { get; set; }
        /// <summary>
        /// 施設略称
        /// </summary>
        public string? FacilityShortName { get; set; }
        /// <summary>
        /// 施設名記述方向(0:横書き,1:縦書き)
        /// </summary>
        public decimal? WritingDirection { get; set; }
        /// <summary>
        /// フォントサイズ(pt)
        /// </summary>
        public decimal? FontSize { get; set; }
        /// <summary>
        /// 背景色
        /// </summary>
        public decimal? BackColor { get; set; }
        /// <summary>
        /// 背景表示モード(0:通常,1:透明)
        /// </summary>
        public decimal? BackStyle { get; set; }
        /// <summary>
        /// 文字色
        /// </summary>
        public decimal? FontColor { get; set; }
        /// <summary>
        /// 文字の背景色
        /// </summary>
        public decimal? TextBackColor { get; set; }
        /// <summary>
        /// 文字背景表示モード(0:通常,1:透明)
        /// </summary>
        public decimal? TextBackStyle { get; set; }
        /// <summary>
        /// 枠線の表示・非表示(0:表示,1:非表示)
        /// </summary>
        public decimal? BorderVisible { get; set; }
        /// <summary>
        /// 枠線の幅
        /// </summary>
        public decimal? BorderWidth { get; set; }
        /// <summary>
        /// 枠線の表示色
        /// </summary>
        public decimal? BorderColor { get; set; }
        /// <summary>
        /// 枠線の種類
        /// </summary>
        public decimal? BorderType { get; set; }
        /// <summary>
        /// 網掛けの種類
        /// </summary>
        public decimal? HatchType { get; set; }
        /// <summary>
        /// 表示・非表示(0:表示,1:非表示)
        /// </summary>
        public decimal Visible { get; set; }
        /// <summary>
        /// X座標
        /// </summary>
        public decimal PositionX { get; set; }
        /// <summary>
        /// Y座標
        /// </summary>
        public decimal PositionY { get; set; }
        /// <summary>
        /// 表示する幅
        /// </summary>
        public decimal SizeWidth { get; set; }
        /// <summary>
        /// 表示する高さ
        /// </summary>
        public decimal SizeHeight { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
