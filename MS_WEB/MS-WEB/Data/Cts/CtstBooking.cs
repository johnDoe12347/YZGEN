using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// Ｂｏｏｋｉｎｇ情報
    /// </summary>
    public partial class CtstBooking
    {
        /// <summary>
        /// BOOKING NO
        /// </summary>
        public string BookingNo { get; set; } = null!;
        /// <summary>
        /// VOYAGE NO
        /// </summary>
        public string LdVoyageNo { get; set; } = null!;
        /// <summary>
        /// 本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// 船社ID
        /// </summary>
        public string VesselownerId { get; set; } = null!;
        /// <summary>
        /// ETA
        /// </summary>
        public DateTime? EtaDt { get; set; }
        /// <summary>
        /// 貨物受取期間FROM
        /// </summary>
        public DateTime? ReceiveFromDt { get; set; }
        /// <summary>
        /// 貨物受取期間TO
        /// </summary>
        public DateTime? ReceiveToDt { get; set; }
        /// <summary>
        /// LOADED DATETIME
        /// </summary>
        public DateTime? LoadedDateDt { get; set; }
        /// <summary>
        /// CY CUT年月日
        /// </summary>
        public DateTime? CycutDt { get; set; }
        /// <summary>
        /// 荷主名
        /// </summary>
        public string? ShipperNm { get; set; }
        /// <summary>
        /// 代理店ID
        /// </summary>
        public string? ForwardingAgentId { get; set; }
        /// <summary>
        /// 代表POD
        /// </summary>
        public string? Podgroup { get; set; }
        /// <summary>
        /// POD
        /// </summary>
        public string? Pod { get; set; }
        /// <summary>
        /// POD名称
        /// </summary>
        public string? PodNm { get; set; }
        /// <summary>
        /// DEST
        /// </summary>
        public string? Dest { get; set; }
        /// <summary>
        /// CLOSING CFS
        /// </summary>
        public DateTime? ClosingCfsDt { get; set; }
        /// <summary>
        /// GATE IN CY
        /// </summary>
        public string? GateInCyNm { get; set; }
        /// <summary>
        /// 空コン搬出場所
        /// </summary>
        public string? AvailFromNm { get; set; }
        /// <summary>
        /// コンテナ搬入場所
        /// </summary>
        public string? FullCarryInPlaceNm { get; set; }
        /// <summary>
        /// 特記事項１（貨物種別）
        /// </summary>
        public string? Remark1 { get; set; }
        /// <summary>
        /// 特記事項２（設定温度等）
        /// </summary>
        public string? Remark2 { get; set; }
        /// <summary>
        /// 20ftコンテナ使用数
        /// </summary>
        public decimal? Fcl20UseCount { get; set; }
        /// <summary>
        /// 40ftコンテナ使用数
        /// </summary>
        public decimal? Fcl40UseCount { get; set; }
        /// <summary>
        /// その他コンテナ使用数
        /// </summary>
        public decimal? OtherUseCount { get; set; }
        /// <summary>
        /// BOOKING REMARKS1
        /// </summary>
        public string? BookingRemarks1 { get; set; }
        /// <summary>
        /// BOOKING REMARKS2
        /// </summary>
        public string? BookingRemarks2 { get; set; }
        /// <summary>
        /// 貨物形態コード
        /// </summary>
        public string? FreightfromCd { get; set; }
        /// <summary>
        /// スタッキング区分
        /// </summary>
        public string? StackingClass { get; set; }
        /// <summary>
        /// FULL IN CYコード
        /// </summary>
        public string? FullInCyPortId { get; set; }
        /// <summary>
        /// 新管理者コード
        /// </summary>
        public string? AdministratorId { get; set; }
        /// <summary>
        /// トランシップコード
        /// </summary>
        public string? TranshipClassId { get; set; }
        /// <summary>
        /// 新管理者名
        /// </summary>
        public string? AdministratorNm { get; set; }
        /// <summary>
        /// ポジショニング区分
        /// </summary>
        public string? PositioningClass { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
        /// <summary>
        /// 元請コード
        /// </summary>
        public string? OrgnlContractorCd { get; set; }
        /// <summary>
        /// 実／空種別コード（F：実入、E：空）
        /// </summary>
        public string? FreightStatusId { get; set; }
        public string? Podgroup5digit { get; set; }
        public string? Pod5digit { get; set; }
    }
}
