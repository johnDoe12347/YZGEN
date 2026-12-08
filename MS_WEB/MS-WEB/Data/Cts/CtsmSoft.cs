using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// ソフト管理
    /// </summary>
    public partial class CtsmSoft
    {
        /// <summary>
        /// アプリケーション ID
        /// </summary>
        public string AplId { get; set; } = null!;
        /// <summary>
        /// 名称
        /// </summary>
        public string SoftNm { get; set; } = null!;
        /// <summary>
        /// 略称
        /// </summary>
        public string Abbreviation { get; set; } = null!;
        /// <summary>
        /// バージョン
        /// </summary>
        public decimal Version { get; set; }
        /// <summary>
        /// 起動優先順序
        /// </summary>
        public string ActivationPriority { get; set; } = null!;
        /// <summary>
        /// 起動制限数
        /// </summary>
        public decimal NumberOfLimit { get; set; }
        /// <summary>
        /// メンテナンス許可
        /// </summary>
        public decimal? PermitMaintenanceClass { get; set; }
        /// <summary>
        /// DB接続ホスト名
        /// </summary>
        public string DbHost { get; set; } = null!;
        /// <summary>
        /// DB接続名
        /// </summary>
        public string DbSvrname { get; set; } = null!;
        /// <summary>
        /// DB接続ユーザー名
        /// </summary>
        public string DbUser { get; set; } = null!;
        /// <summary>
        /// DB接続ユーザー パスワード
        /// </summary>
        public string DbPassword { get; set; } = null!;
        /// <summary>
        /// 登りヘルスチェック有無
        /// </summary>
        public string UpHelthcheckSw { get; set; } = null!;
        /// <summary>
        /// 登りヘルスチェックリトライ回数
        /// </summary>
        public string UpHelthcheckRetry { get; set; } = null!;
        /// <summary>
        /// 登りヘルスチェックタイムアウト値
        /// </summary>
        public string UpHelthcheckTimeout { get; set; } = null!;
        /// <summary>
        /// 登りヘルスチェック周期
        /// </summary>
        public string UpHelthcheckCycle { get; set; } = null!;
        /// <summary>
        /// 下りヘルスチェック有無
        /// </summary>
        public string DwHelthcheckSw { get; set; } = null!;
        /// <summary>
        /// 下りヘルスチェックリトライ回数
        /// </summary>
        public string DwHelthcheckRetry { get; set; } = null!;
        /// <summary>
        /// 下りヘルスチェックタイムアウト値
        /// </summary>
        public string DwHelthcheckTimeout { get; set; } = null!;
        /// <summary>
        /// 下りヘルスチェック周期
        /// </summary>
        public string DwHelthcheckCycle { get; set; } = null!;
        /// <summary>
        /// コメント
        /// </summary>
        public string? Comments { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
