using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 作業実績レポート出力用サマリーテーブル
    /// </summary>
    public partial class CtstWorkReport
    {
        /// <summary>
        /// DB_SEQ
        /// </summary>
        public decimal DbSeq { get; set; }
        /// <summary>
        /// 登録日
        /// </summary>
        public string RegistDt { get; set; } = null!;
        /// <summary>
        /// 車輌ID
        /// </summary>
        public string VehicleId { get; set; } = null!;
        /// <summary>
        /// II　カウント
        /// </summary>
        public decimal? IiCnt { get; set; }
        /// <summary>
        /// EI　カウント
        /// </summary>
        public decimal? EiCnt { get; set; }
        /// <summary>
        /// CI　カウント
        /// </summary>
        public decimal? CiCnt { get; set; }
        /// <summary>
        /// IO　カウント
        /// </summary>
        public decimal? IoCnt { get; set; }
        /// <summary>
        /// EO　カウント
        /// </summary>
        public decimal? EoCnt { get; set; }
        /// <summary>
        /// CO　カウント
        /// </summary>
        public decimal? CoCnt { get; set; }
        /// <summary>
        /// VI　カウント
        /// </summary>
        public decimal? ViCnt { get; set; }
        /// <summary>
        /// VO　カウント
        /// </summary>
        public decimal? VoCnt { get; set; }
        /// <summary>
        /// DS　カウント
        /// </summary>
        public decimal? DsCnt { get; set; }
        /// <summary>
        /// LD　カウント
        /// </summary>
        public decimal? LdCnt { get; set; }
        /// <summary>
        /// RS　カウント
        /// </summary>
        public decimal? RsCnt { get; set; }
        /// <summary>
        /// BS　カウント
        /// </summary>
        public decimal? BsCnt { get; set; }
        /// <summary>
        /// PI　カウント
        /// </summary>
        public decimal? PiCnt { get; set; }
        /// <summary>
        /// PO　カウント
        /// </summary>
        public decimal? PoCnt { get; set; }
        /// <summary>
        /// コメント欄
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
