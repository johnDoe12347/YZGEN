using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using log4net;
using MsExInvLinkage;

namespace MsExInvLinkageForm
{
    public partial class frmMsExInvLinkage : Form
    {
        #region -- Private Fields --
        //log4net
        private ILog _log;

        /// <summary>
        /// メイン処理用オブジェクト
        /// </summary>
        private MainControl _mc;

        private AppConfig _config;

        //protected static AppConfig _app = null;

        //DBSyncWatcher _dsw = null;       //DBSyncWatcher処理クラス
        //MSWatcher _msw = null;       //MSWatcher処理クラス
        //LDWatcher _ldw = null;
        //AreaRelease _ar = null;     //エリア解放処理クラス
        //DBMaintenance _dbm = null;  //DBメンテナンス処理クラス
        ////HdtMaintenance _hdm = null; //HDT連携処理クラス
        ////FtpGet _fg = null;          //FTP管理クラス
        ////DMManager _dm = null;       //DM処理クラス
        ////WTManager _wt = null;       //WT処理クラス
        #endregion

        #region -- Constructor --
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public frmMsExInvLinkage()
        {
            InitializeComponent();
        }
        #endregion

        private void frmMsExInvLinkage_Load(object sender, EventArgs e)
        {
            try
            {
                _log = Log.Instance(Log.LogType.Main);
                //開始ログ
                _log.Info(string.Format(LogMsg.ServiceStart, LogMsg.LogStart));

                //コンフィグ取得
                _config = AppConfig.Instance;

            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
                //メイン処理管理用オブジェクトを作成
                _mc = MainControl.Instance;

            //メイン処理開始(非同期で処理)
            _mc.StartControl();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {

                if (_mc != null)
                {
                    _mc.Stop();
                }
                _mc = null;

                //Listening Stop
                _log.Info(string.Format(LogMsg.ListeningEnd));

                //timRecvQueue.Enabled = false;

                //終了ログ
                _log.Info(this.Text + " が終了しました。");
                MessageBox.Show("終了しました。");
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }

        }
    }
}
