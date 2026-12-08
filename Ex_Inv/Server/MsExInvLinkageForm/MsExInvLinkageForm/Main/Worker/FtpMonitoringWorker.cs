using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class FtpMonitoringWorker : WorkerBase
    {
        #region -- Constructor --

        /// <summary> 
        /// コンストラクタ
        /// </summary>
        internal FtpMonitoringWorker() : base()
        {
            MyName = "FtpMonitoringWorker";
        }
        #endregion

        #region -- Private Fields --

        /// <summary>
        /// スレッド同期用オブジェクト
        /// </summary>
        private readonly object _waitObj = new object();

        ///// <summary>
        ///// 同時実行数制限用セマフォ
        ///// </summary>
        //private static SemaphoreSlim _semaphore;

        //private LinkageEdiFile _lnkageEdiFile = new LinkageEdiFile();
        #endregion

        #region -- Methods --

        #region 作業スレッド

        /// <summary>
        /// 作業スレッド
        /// </summary>
        protected override sealed void WorkerThreadProc()
        {
            var mc = MainControl.Instance;

            //ログを専用のものに切り替え
            _log = Log.Instance(Log.LogType.File);
            _log.Info(string.Format(LogMsg.WkStart, MyName));

            ////並列処理数制限
            //var parallelCount = 1;
            //try
            //{
            //    if (_config.ParallelCount.ToInt() > 0)
            //    {
            //        //並列処理分割数
            //        parallelCount = _config.ParallelCount.ToInt();
            //    }
            //    else
            //    {
            //        //分割数は論理コア数と同じとする
            //        parallelCount = Environment.ProcessorCount;
            //    }
            //    _log.Debug($"画像処理 並列処理分割数:{parallelCount}");
            //}
            //catch (Exception ex)
            //{
            //    //ここでのエラーは無視
            //    _log.Error(ex);
            //}
            ////セマフォの下限上限を設定
            //_semaphore = new SemaphoreSlim(0, parallelCount);
            ////上限まで使用可能にする
            //_semaphore.Release(parallelCount);

            while (RunFlg)
            {
                try
                {
                    //保存先フォルダ
                    if (!Directory.Exists(_config.FtpLoaclFolder))
                    {
                        Directory.CreateDirectory(_config.FtpLoaclFolder);
                    }

                    //FTPサーバに接続
                    var fa = new FtpAccess();
                    var ret = fa.FtpConnect();
                    if (!ret)
                    {
                        Thread.Sleep(_config.IntervalFileWatch.ToInt());
                        continue;
                    }

                    var fileList = new List<string>();
                    try
                    {
                        //FTPファイル取得
                        fa.FtpGetFileList("*.snd", fileList);
                        fa.FtpDownloadFiles(fileList);
                        //FTPファイル削除
                        fa.FtpDeleteFiles(fileList);
                    }
                    finally
                    {
                        fa.FtpDisconnect();
                    }

                    Thread.Sleep(_config.IntervalFileWatch.ToInt());
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                }
            }
        }

        /// <summary>
        /// 作業スレッド終了時のコールバックメソッド
        /// </summary>
        protected override sealed void CallBackProc()
        {
            _log.Info(string.Format(LogMsg.WkEnd, MyName));
        }


        #endregion

        #endregion

    }
}
