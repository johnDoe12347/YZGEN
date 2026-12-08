using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// マップ表示用マスターテーブル
    /// </summary>
    public partial class CtsmMapView
    {
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// レーン名
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// ブロック番号
        /// </summary>
        public string Block { get; set; } = null!;
        /// <summary>
        /// 表示用ブロック番号
        /// </summary>
        public string DispBlock { get; set; } = null!;
        public string DispBlockKind { get; set; } = null!;
        /// <summary>
        /// 表示用ブロックの FROM ベイ
        /// </summary>
        public string? DispBayFrom { get; set; }
        /// <summary>
        /// 表示用ブロックの TO ベイ
        /// </summary>
        public string? DispBayTo { get; set; }
        /// <summary>
        /// レーンマップ表示上のグループ番号(1～)
        /// </summary>
        public decimal? DispGroup { get; set; }
        /// <summary>
        /// ヤードマップで使用。レーン名称（&quot;A&quot;など）をどこに表示じするか、もしくはしないか。(0:無し(default) 1:左 2:右 3:上部 4:下部)
        /// </summary>
        public decimal? LabelViewFlg { get; set; }
        /// <summary>
        /// レーンの番号振りはどの方向か。(0:左 -&gt; 右(default) 1:右 -&gt; 左 2:上 -&gt; 下 3:下 -&gt; 上)
        /// </summary>
        public decimal? LaneDirection { get; set; }
        /// <summary>
        /// ベイが2つ毎に逆順になっている場合のフラグ。(例：通常 21,22,23,24 と並ぶ処を 22,21,24,23 と並ぶ場合）(0:通常の並び(default) 1:2ベイ毎に逆順)
        /// </summary>
        public decimal? BayInvertFlg { get; set; }
        /// <summary>
        /// ベイ間のマージン値。(Default:0) BlockView コントロール設定値に使用。
        /// </summary>
        public decimal? BayMargin { get; set; }
        /// <summary>
        /// 各レーンにおけるロウ番号の振りはどの方向か 0: 上 -&gt; 下(default)(海側から昇順) 1: 下 -&gt; 上(山側から昇順) 2: 左 -&gt; 右(海を上に左側から昇順) 3: 右 -&gt; 左(海を上に右側から昇順)
        /// </summary>
        public decimal? RowDirection { get; set; }
        /// <summary>
        /// 表示におけるレーンの回転方向（レーンマップで使用） 0:そのまま 1:右に 90 度回転 2:左に 90 度回転 3:180 度回転
        /// </summary>
        public decimal? LaneRotation { get; set; }
        /// <summary>
        /// ターンテーブルまでの距離(Default:0)
        /// </summary>
        public decimal? TurntableDistance { get; set; }
    }
}
