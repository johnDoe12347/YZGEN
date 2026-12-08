using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 本船作業LOSSTIME
    /// </summary>
    public partial class CtstVesselLosstime
    {
        /// <summary>
        /// 本船ID
        /// </summary>
        public string VesselId { get; set; } = null!;
        /// <summary>
        /// DS_VOYAGE
        /// </summary>
        public string DsVoyageNo { get; set; } = null!;
        /// <summary>
        /// LD_VOYAGE
        /// </summary>
        public string LdVoyageNo { get; set; } = null!;
        /// <summary>
        /// VPのプラン時に付与されるシーケンス番号
        /// </summary>
        public decimal SequenceNo { get; set; }
        /// <summary>
        /// シーケンス枝番号
        /// </summary>
        public decimal SeqBranchNo { get; set; }
        /// <summary>
        /// 作業種別コードを参照のこと HO:ハッチオープン、HC:ハッチクローズ、BR：休憩時間、HT:ハウス越え
        /// </summary>
        public string OperationkindCd { get; set; } = null!;
        /// <summary>
        /// ガントリークレーンID
        /// </summary>
        public string GantryCraneId { get; set; } = null!;
        /// <summary>
        /// ＤＢの更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
