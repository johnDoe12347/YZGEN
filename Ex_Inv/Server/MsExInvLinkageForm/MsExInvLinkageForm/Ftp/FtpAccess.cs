using log4net;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    #region FTPアクセス用クラス

    /// <summary>
    /// FTPアクセス用クラス
    /// </summary>
    public class FtpAccess
    {
        //#region -- for Singleton --
        //private static volatile FtpAccess _instance;
        //private static readonly object _syncRoot = new Object();
        //#endregion

        #region -- Fields --

        /// <summary>
        /// ロガー
        /// </summary>
        private readonly ILog _log = Log.Instance(Log.LogType.Ftp);

        /// <summary>
        /// コンフィグ
        /// </summary>
        private readonly AppConfig _config = AppConfig.Instance;

        private static FtpClientSocket _ftpClient = null;

        private string _ftpHost = "";
        private string _ftpRoot = "";
        private string _ftpUser = "";
        private string _ftpPass = "";
        private string _ftpLocalDir = "";

        internal static readonly object FtpSingleAccess = new Object();
        //private static readonly object _ftpSingleAccess = new Object();

        #endregion

        #region -- Constructor --
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public FtpAccess()
        {
            //ロガー取得
            _log = Log.Instance(Log.LogType.Main);
            _ftpHost = _config.FtpHost;
            _ftpRoot = _config.FtpRemoteFolder;
            _ftpUser = _config.FtpUser;
            _ftpPass = _config.FtpPass;
            _ftpLocalDir = _config.FtpLoaclFolder;
        }

        ///// <summary>
        ///// インスタンスを返します
        ///// </summary>
        //public static FtpAccess Instance
        //{
        //    get
        //    {
        //        if (_instance == null)
        //        {
        //            lock (_syncRoot)
        //            {
        //                if (_instance == null)
        //                {
        //                    _instance = new FtpAccess();
        //                }
        //            }
        //        }
        //        return _instance;
        //    }
        //}
        #endregion

        #region -- Public Methods --

        #region FTP接続 / 切断

        /// <summary>
        /// 接続
        /// </summary>
        /// <returns></returns>
        internal bool FtpConnect()
        {
            bool ret = false;

            ////多重ログイン禁止
            //var name = Application.ExecutablePath.Replace("\\", " - ");
            //var m = new Mutex(true, name);
            try
            {
                // ret = m.WaitOne(5000, false); //5秒でタイムアウト
                //if (!ret) { return ret; }

                _ftpClient = new FtpClientSocket(_ftpHost, _ftpUser, _ftpPass);

                ret = _ftpClient.Connect();
                if (!ret)
                {
                    _log.Info("FTPサーバー接続に失敗しました。");
                    return ret;
                }
                _log.Info("FTPサーバーに接続しました。");

                ret = FtpChangeDirectory();
            }
            catch (Exception ex)
            {
                ret = false;
                _log.Error("FTPサーバー接続に失敗しました。", ex);
            }

            return ret;
        }


        internal void FtpDisconnect()
        {
            _ftpClient.Disconnect();
        }
        #endregion

        #region 情報取得など
        /// <summary>
        /// フォルダ移動
        /// </summary>
        /// <returns></returns>
        internal bool FtpChangeDirectory()
        {
            return FtpChangeDirectory(_ftpRoot);
        }
        internal bool FtpChangeDirectory(string dir)
        {
            var ret = false;
            try
            {
                _log.Info(string.Format("FTPフォルダを移動します。[{0}]", dir));

                _ftpClient.ChangeDirectory(dir);

                _log.Info("FTPフォルダを移動しました。");

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error("FTPフォルダ移動に失敗しました。", ex);
            }

            return ret;
        }

        internal void FtpChangeLocalDirectory(string dir)
        {
            _ftpLocalDir = dir;
        }
        #endregion

        #region ファイル操作

        /// <summary>
        /// FTPファイル取得
        /// </summary>   
        internal bool FtpGetFileList(string fileFilter, List<string> getFileList)
        {
            var ret = true;
            List<FtpServerFile> ftpFileList = null;

            try
            {
                //FTPファイルリストを取得
                ftpFileList = _ftpClient.GetList(fileFilter);

                foreach (var file in ftpFileList)
                {
                    getFileList.Add(file.FileName);
                }
            }
            catch (Exception ex)
            {
                _log.Error(string.Format("FTPファイルリスト取得に失敗しました。[{0}]", fileFilter), ex);
                return false;
            }


            return ret;
        }

        internal bool FtpDownloadFiles(List<string> ftpFileList)
        {
            var ret = true;
            var savFile = "";
            try
            {
                //フィルター文字のStart句とEnd句を決定
                if (ftpFileList != null || ftpFileList.Count > 0)
                {
                    foreach (var file in ftpFileList)
                    {
                        savFile = file;
                        _ftpClient.Download(file, _ftpLocalDir + @"\" + file + ".tmp");
                    }
                    foreach (var file in ftpFileList)
                    {
                        var filePatn = _ftpLocalDir + @"\" + file;
                        File.Move(filePatn + ".tmp", filePatn);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(string.Format("FTPファイル取得に失敗しました。[{0}]", savFile), ex);
                ret = false;
            }
            return ret;
        }

        /// <summary>
        /// FTPファイル削除
        /// </summary>   
        internal bool FtpDeleteFiles(List<string> deleteFileList)
        {
            var ret = true;
            foreach (var ftpFile in deleteFileList)
            {
                try
                {
                    _ftpClient.RemoveFile(ftpFile);
                    _log.Info(string.Format("FTPファイルを削除しました[{0}]", ftpFile));
                }
                catch (Exception ex)
                {
                    //エラーが出てもとりあえず最後まで回す
                    _log.Error(string.Format("FTPファイル削除に失敗しました。[{0}]", ftpFile), ex);
                    ret = false; //一件でも失敗したらFalseを返す
                }
            }
            return ret;
        }
        #endregion

        #endregion
    }
    #endregion
}
