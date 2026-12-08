using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// オペレータ情報
    /// </summary>
    public partial class CtsmUser
    {
        /// <summary>
        /// ユーザー名
        /// </summary>
        public string UserNm { get; set; } = null!;
        /// <summary>
        /// パスワード
        /// </summary>
        public string? Password { get; set; }
        /// <summary>
        /// 担当者名
        /// </summary>
        public string? PersonInCharg { get; set; }
        /// <summary>
        /// メンテナンス許可
        /// </summary>
        public decimal PermitMaintenanceClass { get; set; }
        /// <summary>
        /// システム定義アカウント
        /// </summary>
        public decimal BuiltInFlg { get; set; }
        /// <summary>
        /// ユーザ区分
        /// </summary>
        public string UserType { get; set; } = null!;
        /// <summary>
        /// 表示順序
        /// </summary>
        public decimal DispOrder { get; set; }
        /// <summary>
        /// 許可フラグ
        /// </summary>
        public decimal UserPermission { get; set; }
        /// <summary>
        /// コメント
        /// </summary>
        public string Comments { get; set; } = null!;
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
        public string? OrgnlContractorCd { get; set; }
    }
}
