using log4net;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    /// <summary>
    /// 設定情報管理用
    /// </summary>
    internal class AppConfig
    {
        #region -- Private Fields --
        //log4net
        private static readonly ILog _log = Log.Instance(Log.LogType.Main);

        private static volatile AppConfig _instance = null;
        private static object _syncRoot = new Object();

        #endregion

        #region -- Constructor --

        /// <summary>
        /// コンストラクタ
        /// </summary>
        private AppConfig()
        {
            //設定情報取得
            LoadSetting();

            //設定情報ログ出力
            WriteLog();
        }
        #endregion

        #region -- for Singleton --
        /// <summary>
        /// インスタンスを返します
        /// </summary>
        public static AppConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_syncRoot)
                    {
                        if (_instance == null)
                            _instance = new AppConfig();
                    }
                }
                return _instance;
            }
        }
        #endregion

        #region -- Methods --

        /// <summary>
        /// 設定情報を読込む
        /// </summary>
        private void LoadSetting()
        {
            try
            {
                //システム設定
                ParallelCount = LoadSettingStr("ParallelCount");
                IntervalFileWatch = LoadSettingStr("IntervalFileWatch");
                if (IntervalFileWatch.ToInt() <= 1000) { IntervalFileWatch = "30000"; }
                //DB接続情報
                DbHost = LoadSettingStr("DbHost");
                DbName = LoadSettingStr("DbName");
                DbUser = LoadSettingStr("DbUser");
                DbPass = LoadSettingStr("DbPass");
                //FTP接続情報
                FtpHost = LoadSettingStr("FtpHost");
                FtpUser = LoadSettingStr("FtpUser");
                FtpPass = LoadSettingStr("FtpPass");
                FtpRemoteFolder = LoadSettingStr("FtpRemoteFolder");
                FtpLoaclFolder = LoadSettingStr("FtpLoaclFolder");
                //ファイル監視情報
                ShareFolder = LoadSettingStr("ShareFolder");
                EdiFolder = LoadSettingStr("EdiFolder");
                ImiFolder = LoadSettingStr("ImiFolder");
                CodecoFolder = LoadSettingStr("CodecoFolder");
                CoarriFolder = LoadSettingStr("CoarriFolder");
                ShareRootFolder = LoadSettingStr("ShareRootFolder");
                ShareUser = LoadSettingStr("ShareUser");
                SharePass = LoadSettingStr("SharePass");
                BackupFolder = LoadSettingStr("BackupFolder");
                //実績出力フォルダ
                OutPutFolder = LoadSettingStr("OutPutFolder");

                MailSendSvr = ConfigurationManager.AppSettings["MailSendSvr"];
                MailSendUser = ConfigurationManager.AppSettings["MailSendUser"];
                MailSendPass = ConfigurationManager.AppSettings["MailSendPass"];
                MailSendSsl = ConfigurationManager.AppSettings["MailSendSsl"];
                MailSendPort = ConfigurationManager.AppSettings["MailSendPort"];
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        /// <summary>
        /// 数値型の設定情報を読み込む
        /// </summary>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        private string LoadSettingStr(string key, string defaultValue = "")
        {
            return ConfigurationManager.AppSettings[key]?.Trim() ?? defaultValue;
        }

        /// <summary>
        /// 数値型の設定情報を読み込む
        /// </summary>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        private int LoadSettingInt(string key, int defaultValue)
        {
            return LoadSettingInt(key, defaultValue, null);
        }

        /// <summary>
        /// 数値型の設定情報を読み込む
        /// </summary>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <param name="minValue"></param>
        /// <returns></returns>
        private int LoadSettingInt(string key, int defaultValue, int? minValue)
        {
            int ret;
            string buf = ConfigurationManager.AppSettings[key];
            if (!int.TryParse(buf, out ret))
            {
                ret = defaultValue;
            }
            if (null != minValue && ret < minValue)
            {
                //最小値
                ret = (int)minValue;
            }
            return ret;
        }
        /// <summary>
        /// 設定情報をロギング
        /// </summary>
        private void WriteLog()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine();
                sb.AppendLine("************* 設定情報 *************");
                sb.Append(GetSettings());
                sb.Append("************************************");
                _log.Info(sb.ToString());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        /// <summary>
        /// 設定情報ロギング用の文字列を取得
        /// </summary>
        /// <returns></returns>
        private string GetSettings()
        {
            Type t = this.GetType();
            StringBuilder sb = new StringBuilder();

            //プロパティを列挙
            foreach (MemberInfo mi in t.GetProperties(BindingFlags.Instance
                                                    | BindingFlags.Public))
            {
                if (mi.MemberType != MemberTypes.Property)
                {
                    continue;
                }
                PropertyInfo pi = (PropertyInfo)mi;
                sb.Append(pi.Name);
                sb.Append(":");
                sb.Append(pi.GetValue(this, null));
                sb.AppendLine();
            }
            return sb.ToString();
        }
        #endregion

        #region -- Public Property --

        #region ▼ システム設定
        //並列処理分割数 (0や空白の場合はCPUコア数とする)
        public string ParallelCount { get; private set; } = string.Empty;

        //ファイル監視周期(ミリ秒)
        public string IntervalFileWatch { get; private set; } = "30000";

        #endregion

        #region ▼ DB設定
        //DBのDB接続文字列
        public string DbHost { get; private set; } = string.Empty;
        public string DbName { get; private set; } = string.Empty;
        public string DbUser { get; private set; } = string.Empty;
        public string DbPass { get; private set; } = string.Empty;
        #endregion

        #region ▼ FTP設定

        //FTP接続設定
        public string FtpHost { get; private set; } = string.Empty;
        public string FtpUser { get; private set; } = string.Empty;
        public string FtpPass { get; private set; } = string.Empty;
        public string FtpRemoteFolder { get; private set; } = string.Empty;
        public string FtpLoaclFolder { get; private set; } = string.Empty;
        #endregion

        #region ▼ ファイル監視情報
        //監視フォルダ
        public string ShareFolder { get; private set; } = string.Empty;
        public string EdiFolder { get; private set; } = string.Empty;
        public string ImiFolder { get; private set; } = string.Empty;
        public string CodecoFolder { get; private set; } = string.Empty;
        public string CoarriFolder { get; private set; } = string.Empty;
        public string ShareRootFolder { get; private set; } = string.Empty;
        public string ShareUser { get; private set; } = string.Empty;
        public string SharePass { get; private set; } = string.Empty;
        //バックアップフォルダ
        public string BackupFolder { get; private set; } = string.Empty;

        #endregion

        #region ▼ メール送信設定
        public string MailSendSvr { get; private set; } = string.Empty;
        public string MailSendUser { get; private set; } = string.Empty;
        public string MailSendPass { get; private set; } = string.Empty;
        public string MailSendSsl { get; private set; } = string.Empty;
        public string MailSendPort { get; private set; } = string.Empty;

        #endregion

        #region ▼ 作業実績出力
        public string OutPutFolder { get; private set; } = string.Empty;
        #endregion

        #endregion

    }
}
