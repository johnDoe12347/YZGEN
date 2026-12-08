using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class MainControl
    {
        #region -- Private Fields --
        #region -- for Singleton --
        private static volatile MainControl _instance;
        private static readonly object SyncRoot = new Object();
        #endregion

        /// <summary>
        /// ロガー
        /// </summary>
        private readonly ILog _log;// = Log.Instance(Log.LogType.Main);

        ///// <summary>
        ///// コンフィグ
        ///// </summary>
        //private readonly AppConfig _config = AppConfig.Instance;

        /// <summary>
        /// 標準ワーカー
        /// </summary>
        private readonly MainWorker _mainWorker;

        /// <summary>
        /// FTPファイル監視ワーカー
        /// </summary>
        private readonly FtpMonitoringWorker _ftpMonitoringWorker;

        /// <summary>
        /// ファイル監視ワーカー
        /// </summary>
        private readonly FileMonitoringWorker _fileMonitoringWorker;

        /// <summary>
        /// Database監視ワーカー
        /// </summary>
        private readonly DBMonitoringWorker _dbMonitoringWorker;

        #endregion

        #region -- Constructor --

        /// <summary>
        /// コンストラクタ
        /// </summary>
        private MainControl()
        {
            //ロガー取得
            _log = Log.Instance(Log.LogType.Main);

            //未処理の例外を処理するためのイベントハンドラを追加
            Thread.GetDomain().UnhandledException += MainControl_UnhandledException;

            //ワーカーオブジェクト作成
            _mainWorker = new MainWorker();

            _ftpMonitoringWorker = new FtpMonitoringWorker();

            _fileMonitoringWorker = new FileMonitoringWorker();

            _dbMonitoringWorker = new DBMonitoringWorker();
        }

        /// <summary>
        /// インスタンスを返します
        /// </summary>
        public static MainControl Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (SyncRoot)
                    {
                        if (_instance == null)
                        {
                            _instance = new MainControl();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// 未処理の例外が発生した場合、ここに来る
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void MainControl_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                var ex = (Exception)e.ExceptionObject;
                var msg = "未処理の例外を検知しました:" + ex.Message;

                //ログ
                if (e.IsTerminating)
                {
                    //終了中の場合はログ出力のみ
                    _log.Error(msg);
                }
                else
                {
                    //if (null != _logic)
                    //{
                    //    //可能であれば画面に通知する
                    //    _logic.AlarmOut(msg);
                    //}
                }
                _log.Error(e.ExceptionObject);

            }
            catch (Exception ex)
            {
                try
                {
                    _log.Error(ex);
                }
                catch (Exception ex2)
                {
                    Console.WriteLine(ex2);
                }
            }
        }
        #endregion

        #region -- Methods --
        #region ▼ 開始、停止処理

        /// <summary>
        /// 処理開始
        /// </summary>
        /// <returns></returns>
        internal void StartControl()
        {
            var act = new Action(Start);
            act.BeginInvoke(StartEnd, act);
        }

        /// <summary>
        /// 起動処理
        /// </summary>
        private void Start()
        {
            try
            {
                //各ワーカー開始
                _mainWorker.Run();
                _ftpMonitoringWorker.Run();
                _fileMonitoringWorker.Run();
                _dbMonitoringWorker.Run();

            }
            catch (Exception ex)
            {
                _log.Fatal(ex);
            }
        }

        /// <summary>
        /// 開始処理終了時のコールバックメソッド
        /// </summary>
        /// <param name="ar"></param>
        private void StartEnd(IAsyncResult ar)
        {
            try
            {
                ((Action)ar.AsyncState).EndInvoke(ar);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        /// <summary>
        /// 処理停止
        /// </summary>
        internal bool StopControl()
        {
            _log.Info("終了処理開始");

            return true;
        }

        /// <summary>
        /// 処理停止
        /// </summary>
        internal void Stop()
        {
            try
            {
                //ソケット切断

                //各ワーカー停止
                _mainWorker.Stop();
                _ftpMonitoringWorker.Stop();
                _fileMonitoringWorker.Stop();
                _dbMonitoringWorker.Stop();
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
        #endregion

        #endregion
    }
}
