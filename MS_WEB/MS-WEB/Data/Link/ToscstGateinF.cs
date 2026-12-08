using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Link
{
    public partial class ToscstGateinF
    {
        /// <summary>
        /// 通知レコード登録番号
        /// </summary>
        public long Seq { get; set; }
        /// <summary>
        /// 処理結果（０：正常完了、≠０：エラーコード）
        /// </summary>
        public string StatusCd { get; set; } = null!;
        /// <summary>
        /// コンテナ番号
        /// </summary>
        public string ContainerNo { get; set; } = null!;
        /// <summary>
        /// ロケーション設定フラグ（0：自動、1：ゲート手入力）
        /// </summary>
        public string AllocationFlag { get; set; } = null!;
        /// <summary>
        /// ヤードロケーション（卸し場所）
        /// </summary>
        public string Location { get; set; } = null!;
        /// <summary>
        /// 共有データレコード状態（1：INS、2：UPD、3：DEL）
        /// </summary>
        public int RecordStatus { get; set; }
        /// <summary>
        /// 共有データ取得時エラーフラグ
        /// </summary>
        public int ErrorCnt { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
