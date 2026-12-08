using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// メニュー情報を管理するテーブル
    /// </summary>
    public partial class CtsmMenu
    {
        /// <summary>
        /// メニューを一意に識別するためのID
        /// </summary>
        public decimal MenuId { get; set; }
        /// <summary>
        /// メニュー名称
        /// </summary>
        public string MenuName { get; set; } = null!;
        /// <summary>
        /// メニュー表示順序
        /// </summary>
        public decimal MenuOrder { get; set; }
        /// <summary>
        /// 親のメニューID トップレベルの場合は0
        /// </summary>
        public decimal ParentId { get; set; }
        /// <summary>
        /// メニュー実行権限
        /// </summary>
        public decimal Permissions { get; set; }
        /// <summary>
        /// アイコンファイル名
        /// </summary>
        public string IconName { get; set; } = null!;
        /// <summary>
        /// コマンド
        /// </summary>
        public decimal CommandNo { get; set; }
        /// <summary>
        /// 画面ID
        /// </summary>
        public decimal? FormId { get; set; }
        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
