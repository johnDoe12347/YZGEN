using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace MsExInvLinkage
{
    internal class LinkageNaccsFile
    {
        /// <summary>
        /// ロガー
        /// </summary>
        protected ILog _log = Log.Instance(Log.LogType.File);

        /// <summary>
        /// メイン処理用オブジェクト
        /// </summary>
        private MainControl _mc = MainControl.Instance;

        private AppConfig _config = AppConfig.Instance;

        private DbAccess _dba = null;

        internal void LinkageNaccsRcvFile(string filePath,List<string > lines, string terminal, string shippingCd)
        {
            var mstNaccs = new List<MstNacc>();

            var firstLine = lines.FirstOrDefault();
            var naccsBase = new NaccsRcvBase(firstLine);
            if (!CheckNaccsHeader(mstNaccs, naccsBase, terminal))
            {
                //ヘッダーチェックNG(別のターミナルフォルダに置いてしまった等)
            }
            else if (naccsBase.OutputInformationCode == "SAS0901")
            { //IMI G照会
                var naccsDate = new NaccsImiSas090(firstLine);
                naccsDate.ReadLines(lines);
                LinkageNaccsImiSas090(naccsDate, mstNaccs, terminal, shippingCd);
            }
            else if (naccsBase.OutputInformationCode == "SAS0910")
            { //IMI H照会
                var naccsDate = new NaccsImiSas091(firstLine);
                naccsDate.ReadLines(lines);
                LinkageNaccsImiSas091(naccsDate, mstNaccs, terminal, shippingCd);
            }

            if (mstNaccs.Count == 0)
            {
                var mstNacc = new MstNacc(shippingCd);
                mstNaccs.Add(mstNacc);
            }

            var processTime = DateTime.Now;
            //バックアップフォルダの日付フォルダに移動
            var backupPath = MoveBackupFolder(filePath, processTime.ToString("yyyyMMddhhmmss"));
            foreach (var mstNacc in mstNaccs)
            {
                mstNacc.NaccsType = 3;
                mstNacc.NaccsFolder = "IMI";
                mstNacc.NaccsReceiveFile = backupPath;
                mstNacc.ProcessTime = processTime;
            }
            InsertMstNaccs(mstNaccs);
        }

        private bool CheckNaccsHeader(List<MstNacc> mstNaccs, NaccsRcvBase naccsBase, string terminal)
        {
            //利用者コードの頭3桁をターミナルコードとする
            //terminalが含まれていればOK
            var ret = naccsBase.UserCode.StartsWith(terminal);
            if (!ret)
            {
                var mstNacc = new MstNacc();
                mstNacc.Message = string.Format(ErrMsg.FailNaccsTherminalMismatch, terminal, naccsBase.UserCode);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_FailNaccsTherminalMismatch;
                mstNaccs.Add(mstNacc);
            }
            return ret;
        }

        private void LinkageNaccsImiSas090(NaccsImiSas090 naccsDate, List<MstNacc> mstNaccs, string terminal, string shippingCd)
        {
            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);
                //B/Lテーブルへの登録処理
                var mc = MainControl.Instance;
                if (!_dba.MergeNaccsBl(naccsDate, mstNaccs, terminal, shippingCd))
                {
                    _log.Info("B/Lテーブルへの登録に失敗したが、処理は継続");
                }
            }
            catch (Exception ex)
            {
                var mstNacc = new MstNacc();
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_SysemException;
                mstNacc.Message = ErrMsg.SysemException;
                mstNacc.ShippingCd = shippingCd;
                mstNaccs.Add(mstNacc);
                _log.Error("DB処理に失敗[" + ex.Message + "]", ex);
            }
            finally
            {
                DbClose();
            }
        }

        private void LinkageNaccsImiSas091(NaccsImiSas091 naccsDate, List<MstNacc> mstNaccs, string terminal, string shippingCd)
        {
            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);
                //コンテナ、B/Lテーブルへの登録処理
                var mc = MainControl.Instance;
                if (!_dba.MergeNaccsBlContainer(naccsDate, mstNaccs, terminal, shippingCd))
                {
                    _log.Info("コンテナ、B/Lテーブルへの登録に失敗したが、処理は継続");
                }
            }
            catch (Exception ex)
            {
                var mstNacc = new MstNacc();
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_SysemException;
                mstNacc.Message = ErrMsg.SysemException;
                mstNacc.ShippingCd = shippingCd;
                mstNaccs.Add(mstNacc);
                _log.Error("DB処理に失敗[" + ex.Message + "]", ex);
            }
            finally
            {
                DbClose();
            }
        }

        #region -- 共通関数関連 --
        private string MoveBackupFolder(string filePath, string processTime)
        {
            var file = filePath;
            var fileName = Path.GetFileName(file);
            var backupPath = file.SubStr(_config.ShareFolder.Length);
            backupPath = _config.BackupFolder + backupPath;
            backupPath = Path.GetDirectoryName(backupPath);
            backupPath = Path.Combine(backupPath, processTime);
            if (!Directory.Exists(backupPath))
            {
                Directory.CreateDirectory(backupPath);
            }
            backupPath = Path.Combine(backupPath, fileName);
            //File.Delete(_config.BackupFolder + @"\" + _directory.DayString + @"\" + Path.GetFileName(file));
            File.Move(file, backupPath);

            return backupPath;
        }

        private void InsertMstNaccs(List<MstNacc> mstNaccs)
        {
            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);
                //入港予定テーブルへの登録処理
                foreach (var mstNacc in mstNaccs)
                {
                    if (!_dba.InsertMstNacc(mstNacc))
                    {
                        _log.Info("外部連携テーブルへの登録に失敗");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                DbClose();
            }
        }

        #endregion

        #region -- DB関連 --
        private void DbOpen(string Host, string DbName, string User, string Pass)
        {
            _log.Debug("DB オープン Start");
            _dba = new DbAccess();
            _dba.DbOpen(Host, DbName, User, Pass);
            _log.Debug("DB オープン End");
        }

        private void DbClose()
        {
            _log.Debug("DB クローズ Start");
            _dba.DbClose();
            _dba = null;
            _log.Debug("DB クローズ End");
        }

        #endregion
    }
}
