using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    #region -- delegate --

    #endregion

    internal class WorkerBase
    {
        #region -- Events --

        /// <summary>
        /// 作業スレッド用デリゲート
        /// </summary>
        private delegate void WorkerThreadDelegate();
        private WorkerThreadDelegate _workDelegate;

        #endregion

        #region -- Private Fields --

        /// <summary>
        /// ワーカー名
        /// </summary>
        protected string MyName = "";

        /// <summary>
        /// ロガー
        /// </summary>
        protected ILog _log = Log.Instance(Log.LogType.Main);

        /// <summary>
        /// コンフィグ
        /// </summary>
        protected readonly AppConfig _config = AppConfig.Instance;

        /// <summary>
        /// スレッド実行フラグ
        /// </summary>
        protected bool RunFlg = true;

        /// <summary>
        /// スレッド同期用オブジェクト
        /// </summary>
        private readonly object _waitObj = new object();

        /// <summary>
        /// 作業管理キュー
        /// </summary>
        private readonly Queue<QueueItem> _workQueue;

        #endregion

        #region -- Constructor --

        /// <summary> 
        /// コンストラクタ
        /// </summary>
        protected WorkerBase()
        {
            //ロガー取得
            _log = Log.Instance(Log.LogType.Main);

            ////コンフィグ取得
            //Config = AppConfig.Instance;

            //作業管理キュー作成
            _workQueue = new Queue<QueueItem>();
        }
        #endregion

        #region -- 排他制御 --

        /// <summary>
        /// 排他ロックを取得します
        /// </summary>
        private void EnterCriticalSection()
        {
            try
            {
                Monitor.Enter(_waitObj);
            }
            catch (Exception e)
            {
                _log.Error(e);
            }
        }

        /// <summary>
        /// 排他ロックを解放します
        /// </summary>
        private void ExitCriticalSection()
        {
            try
            {
                Monitor.Exit(_waitObj);
            }
            catch (Exception e)
            {
                _log.Error(e);
            }
        }

        /// <summary>
        /// 排他ロックを解放し、スレッドをブロックする
        /// </summary>
        private void Wait()
        {
            try
            {
                Monitor.Wait(_waitObj);
            }
            catch (Exception e)
            {
                _log.Error(e);
            }
        }

        /// <summary>
        /// 待機中の全てのスレッドを起こします
        /// </summary>
        private void PulseAll()
        {
            try
            {
                Monitor.PulseAll(_waitObj);
            }
            catch (Exception e)
            {
                _log.Error(e);
            }
        }
        #endregion

        #region -- 非同期処理 --

        /// <summary>
        /// 非同期処理開始
        /// </summary>
        internal void Run()
        {
            if (_workDelegate != null)
            {
                throw new Exception("スレッドは既に実行中です");
            }
            RunFlg = true;
            _workDelegate = WorkerThread;
            _workDelegate.BeginInvoke(WorkerThreadCallback, null);
        }

        /// <summary>
        /// 非同期処理停止
        /// </summary>
        internal void Stop()
        {
            RunFlg = false;
        }

        /// <summary>
        /// 作業スレッド
        /// </summary>
        private void WorkerThread()
        {
            try
            {
                //DB接続
                //var ret = Logic.ConnectDB();
                //SystemStatus.Db = ret ? MonitoredStatus.Normal : MonitoredStatus.Stop;

                //処理開始
                WorkerThreadProc();

            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        /// <summary>
        /// 作業スレッド(継承先で使用)
        /// </summary>
        protected virtual void WorkerThreadProc()
        {
            _log.Error("継承元でオーバーライドされていません。");
        }

        /// <summary>
        /// 作業スレッド終了時のコールバックメソッド
        /// </summary>
        protected void WorkerThreadCallback(IAsyncResult ar)
        {
            _workDelegate.EndInvoke(ar);

            //継承先毎の処理
            CallBackProc();

            _workDelegate = null;
        }

        /// <summary>
        /// 作業スレッド終了時の処理
        /// </summary>
        protected virtual void CallBackProc()
        {
            _log.Error("継承元でオーバーライドされていません。");
        }

        #endregion

        #region -- キュー制御 --

        /// <summary>
        /// キューに作業を追加する
        /// </summary>
        /// <param name="data"></param>
        internal void Enqueue(QueueItem data)
        {
            try
            {
                //クリティカルセクションに入る
                EnterCriticalSection();

                _workQueue.Enqueue(data);

                //スレッドを起こす
                PulseAll();

            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                //クリティカルセクションを出る
                ExitCriticalSection();
            }
        }

        /// <summary>
        /// キューから作業を取り出す
        /// </summary>
        /// <returns></returns>
        public QueueItem Dequeu()
        {

            QueueItem obj = null;
            try
            {
                //クリティカルセクションに入る
                EnterCriticalSection();

                if (_workQueue.Count <= 0)
                {
                    // キューが空の場合はウェイトセットに入る    
                    Wait();
                }

                //キューから取り出す
                obj = _workQueue.Dequeue();

            }
            catch (Exception ex)
            {
                _log.Error(ex);

            }
            finally
            {
                //クリティカルセクションを出る
                ExitCriticalSection();
            }
            return obj;
        }

        /// <summary>
        /// Queuに積まれた作業件数
        /// </summary>
        public int QueuCount
        {
            get
            {
                var ret = 0;
                try
                {
                    ret = _workQueue.Count;
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                }
                return ret;
            }
        }

        #endregion

    }
}
