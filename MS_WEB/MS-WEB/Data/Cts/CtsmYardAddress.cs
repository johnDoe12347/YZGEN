using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// ヤードアドレス（GPS用）
    /// </summary>
    public partial class CtsmYardAddress
    {
        /// <summary>
        /// バースID
        /// </summary>
        public string BerthId { get; set; } = null!;
        /// <summary>
        /// レーン名称
        /// </summary>
        public string Lane { get; set; } = null!;
        /// <summary>
        /// レーンインデックス
        /// </summary>
        public string Block { get; set; } = null!;
        /// <summary>
        /// アドレスタイプ(0=RTG,1=TL)
        /// </summary>
        public string AddressType { get; set; } = null!;
        /// <summary>
        /// 基本ベイ
        /// </summary>
        public string BaseBay { get; set; } = null!;
        /// <summary>
        /// ベイ数
        /// </summary>
        public decimal NumberOfBays { get; set; }
        /// <summary>
        /// ベイ幅
        /// </summary>
        public decimal BayWidth { get; set; }
        /// <summary>
        /// 基本ロウ
        /// </summary>
        public decimal BaseRowNo { get; set; }
        /// <summary>
        /// ロウ数
        /// </summary>
        public decimal NumberOfRows { get; set; }
        /// <summary>
        /// ロウ幅
        /// </summary>
        public decimal RowWidth { get; set; }
        /// <summary>
        /// 平面直角座標系(1-19)
        /// </summary>
        public decimal CoordinateType { get; set; }
        /// <summary>
        /// 基準点0-X
        /// </summary>
        public decimal Point0X { get; set; }
        /// <summary>
        /// 基準点0-Y
        /// </summary>
        public decimal Point0Y { get; set; }
        /// <summary>
        /// 基準点0-Z
        /// </summary>
        public decimal Point0Z { get; set; }
        /// <summary>
        /// 基準点1-X
        /// </summary>
        public decimal Point1X { get; set; }
        /// <summary>
        /// 基準点1-Y
        /// </summary>
        public decimal Point1Y { get; set; }
        /// <summary>
        /// 基準点1-Z
        /// </summary>
        public decimal Point1Z { get; set; }
        /// <summary>
        /// 基準点2-X
        /// </summary>
        public decimal Point2X { get; set; }
        /// <summary>
        /// 基準点2-Y
        /// </summary>
        public decimal Point2Y { get; set; }
        /// <summary>
        /// 基準点2-Z
        /// </summary>
        public decimal Point2Z { get; set; }
        /// <summary>
        /// ロウ上通路
        /// </summary>
        public decimal RowTopStreet { get; set; }
        /// <summary>
        /// ロウ下通路
        /// </summary>
        public decimal RowBottomStreet { get; set; }
        /// <summary>
        /// ベイ小側STNUM (不要な場合は-1)
        /// </summary>
        public decimal? StreetNoSmallBay { get; set; }
        /// <summary>
        /// ベイ小側ST幅 (不要な場合は0)
        /// </summary>
        public decimal? StreetWidthSmallBay { get; set; }
        /// <summary>
        /// ベイ大側STNUM (不要な場合は-1)
        /// </summary>
        public decimal? StreetNoLargeBay { get; set; }
        /// <summary>
        /// ベイ大側ST幅 (不要な場合は0)
        /// </summary>
        public decimal? StreetWidthLargeBay { get; set; }
        /// <summary>
        /// 棚高さ
        /// </summary>
        public decimal? BottomPosition { get; set; }
        /// <summary>
        /// キャビン定位置 (0=1ロウ側,1=6ロウ側)
        /// </summary>
        public string CabinPosition { get; set; } = null!;
        /// <summary>
        /// シャーシ降位置 (0=1ロウ側,1=6ロウ側)
        /// </summary>
        public string ChassisPosition { get; set; } = null!;
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
