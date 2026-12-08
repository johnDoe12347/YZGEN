using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace MsExInvLinkage
{
    internal class LinkageEdiFile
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

        internal void LinkageEdiVs(EdiFile ediFile)
        {
            var file = ediFile.FilePath;
            _log.Info("ファイル読み込み処理[" + file + "]");

            if (!File.Exists(file))
            {
                _log.Info("ファイルが存在しない[" + file + "]");
                return;
            }

            var mstNaccs = new List<MstNacc>();
            var mstNacc = new MstNacc(ediFile.FilePartShipper);
            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);
                //ファイル読み込み
                var buff = string.Empty;
                var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                var sr = new StreamReader(fs, Encoding.GetEncoding("shift-jis"));

                var ediDateList = new List<VsSnd>();
                while (!sr.EndOfStream)
                {
                    VsSnd ediDate;
                    try
                    {
                        buff = sr.ReadLine();
                        if (string.IsNullOrWhiteSpace(buff)) continue;

                        ediDate = new VsSnd(buff);
                    }
                    catch (Exception ex)
                    {
                        _log.Error("ファイルの読み込み処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }
                    ediDateList.Add(ediDate);
                }
                sr.Dispose();
                sr.Close();
                fs.Dispose();
                fs.Close();
                sr = null;
                fs = null;

                //メイン運航船社の方を先に処理する
                ediDateList = ediDateList.OrderByDescending(x => x.MainShipShipperFlag).ToList();
                //var mc = MainControl.Instance;
                foreach (var ediDate in ediDateList)
                {
                    try
                    {
                        //入港予定テーブルへの登録処理

                        if (ediDate.MainShipShipperFlag == "1")
                        {
                            if (!_dba.MergePortSchedule(ediDate, mstNacc))
                            {
                                if (mstNacc.NaccsErrorCd.ToInt() != 0)
                                    mstNaccs.Add(mstNacc);
                                mstNacc = new MstNacc(ediFile.FilePartShipper);
                                _log.Info("入港予定テーブルへの登録に失敗したが、処理は継続");
                            }
                        }
                        else
                        {
                            if (!_dba.MergeSubPortSchedule(ediDate, mstNacc))
                            {
                                if (mstNacc.NaccsErrorCd.ToInt() != 0)
                                    mstNaccs.Add(mstNacc);
                                mstNacc = new MstNacc(ediFile.FilePartShipper);
                                _log.Info("入港予定テーブルへのサブ船社登録に失敗したが、処理は継続");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error("データ登録処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }


                }
            }
            catch (Exception ex)
            {
                _log.Error("ファイルの読み込み処理に失敗[" + file + "]", ex);
            }
            finally
            {
                DbClose();
            }

            if (mstNaccs.Count == 0)
            {
                mstNaccs.Add(mstNacc);
            }
            var processTime = DateTime.Now;
            //バックアップフォルダの日付フォルダに移動
            var backupPath = MoveBackupFolder(ediFile, processTime.ToString("yyyyMMddhhmmss"));
            foreach (var nacc in mstNaccs)
            {
                nacc.NaccsType = 4;
                nacc.NaccsFolder = "YPCS";
                nacc.NaccsReceiveFile = backupPath;
                nacc.ProcessTime = processTime;
            }
            InsertMstNaccs(mstNaccs);
        }

        internal void LinkageImbLst(EdiFile ediFile)
        {
            var file = ediFile.FilePath;
            _log.Info("ファイル読み込み処理[" + file + "]");

            if (!File.Exists(file))
            {
                _log.Info("ファイルが存在しない[" + file + "]");
                return;
            }

            var mstNaccs = new List<MstNacc>();
            var mstNacc = new MstNacc(ediFile.FilePartShipper);
            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);
                //ファイル読み込み
                var buff = string.Empty;
                var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                var sr = new StreamReader(fs, Encoding.GetEncoding("shift-jis"));

                while (!sr.EndOfStream)
                {
                    ImbExbSnd ediDate;
                    try
                    {
                        buff = sr.ReadLine();
                        if (string.IsNullOrWhiteSpace(buff)) continue;

                        ediDate = new ImbExbSnd(buff);
                    }
                    catch (Exception ex)
                    {
                        _log.Error("ファイルの読み込み処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }

                    try
                    {
                        //B/Lテーブルへの登録処理
                        var mc = MainControl.Instance;
                        if (!_dba.MergeBl(ediDate, mstNacc))
                        {
                            if (mstNacc.NaccsErrorCd.ToInt() != 0)
                                mstNaccs.Add(mstNacc);
                            mstNacc = new MstNacc(ediFile.FilePartShipper);
                            _log.Info("B/Lテーブルへの登録に失敗したが、処理は継続");
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error("データ登録処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }
                }
                sr.Dispose();
                sr.Close();
                fs.Dispose();
                fs.Close();
                sr = null;
                fs = null;
            }
            catch (Exception ex)
            {
                _log.Error("ファイルの読み込み処理に失敗[" + file + "]", ex);
            }
            finally
            {
                DbClose();
            }

            if (mstNaccs.Count == 0)
            {
                mstNaccs.Add(mstNacc);
            }
            var processTime = DateTime.Now;
            //バックアップフォルダの日付フォルダに移動
            var backupPath = MoveBackupFolder(ediFile, processTime.ToString("yyyyMMddhhmmss"));
            foreach (var nacc in mstNaccs)
            {
                nacc.NaccsType = 4;
                nacc.NaccsFolder = "YPCS";
                nacc.NaccsReceiveFile = backupPath;
                nacc.ProcessTime = processTime;
            }
            InsertMstNaccs(mstNaccs);
        }

        internal void LinkageExbLst(EdiFile ediFile)
        {
            var file = ediFile.FilePath;
            _log.Info("ファイル読み込み処理[" + file + "]");

            if (!File.Exists(file))
            {
                _log.Info("ファイルが存在しない[" + file + "]");
                return;
            }

            var mstNaccs = new List<MstNacc>();
            var mstNacc = new MstNacc(ediFile.FilePartShipper);
            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);
                //ファイル読み込み
                var buff = string.Empty;
                var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                var sr = new StreamReader(fs, Encoding.GetEncoding("shift-jis"));

                while (!sr.EndOfStream)
                {
                    ImbExbSnd ediDate;
                    try
                    {
                        buff = sr.ReadLine();
                        if (string.IsNullOrWhiteSpace(buff)) continue;

                        ediDate = new ImbExbSnd(buff);
                    }
                    catch (Exception ex)
                    {
                        _log.Error("ファイルの読み込み処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }

                    try
                    {
                        //Booingテーブルへの登録処理
                        var mc = MainControl.Instance;
                        if (!_dba.MergeBooking(ediDate, mstNacc))
                        {
                            if (mstNacc.NaccsErrorCd.ToInt() != 0)
                                mstNaccs.Add(mstNacc);
                            mstNacc = new MstNacc(ediFile.FilePartShipper);
                            _log.Info("Bookingテーブルへの登録に失敗したが、処理は継続");
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error("データ登録処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }
                }
                sr.Dispose();
                sr.Close();
                fs.Dispose();
                fs.Close();
                sr = null;
                fs = null;
            }
            catch (Exception ex)
            {
                _log.Error("ファイルの読み込み処理に失敗[" + file + "]", ex);
            }
            finally
            {
                DbClose();
            }

            if (mstNaccs.Count == 0)
            {
                mstNaccs.Add(mstNacc);
            }
            var processTime = DateTime.Now;
            //バックアップフォルダの日付フォルダに移動
            var backupPath = MoveBackupFolder(ediFile, processTime.ToString("yyyyMMddhhmmss"));
            foreach (var nacc in mstNaccs)
            {
                nacc.NaccsType = 4;
                nacc.NaccsFolder = "YPCS";
                nacc.NaccsReceiveFile = backupPath;
                nacc.ProcessTime = processTime;
            }
            InsertMstNaccs(mstNaccs);
        }

        internal void LinkageImcLst(EdiFile ediFile)
        {
            var file = ediFile.FilePath;
            _log.Info("ファイル読み込み処理[" + file + "]");

            if (!File.Exists(file))
            {
                _log.Info("ファイルが存在しない[" + file + "]");
                return;
            }

            var mstNaccs = new List<MstNacc>();
            var mstNacc = new MstNacc(ediFile.FilePartShipper);
            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);
                //ファイル読み込み
                var buff = string.Empty;
                var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                var sr = new StreamReader(fs, Encoding.GetEncoding("shift-jis"));

                while (!sr.EndOfStream)
                {
                    ImcExcSnd ediDate;
                    try
                    {
                        buff = sr.ReadLine();
                        if (string.IsNullOrWhiteSpace(buff)) continue;

                        ediDate = new ImcExcSnd(buff);
                    }
                    catch (Exception ex)
                    {
                        _log.Error("ファイルの読み込み処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }

                    try
                    {
                        //コンテナ情報テーブルへの登録処理
                        var mc = MainControl.Instance;
                        if (!_dba.MergeBlContainer(ediDate, mstNacc))
                        {
                            if (mstNacc.NaccsErrorCd.ToInt() != 0)
                                mstNaccs.Add(mstNacc);
                            mstNacc = new MstNacc(ediFile.FilePartShipper);
                            _log.Info("コンテナ情報テーブルへの登録に失敗したが、処理は継続");
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error("データ登録処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }
                }
                sr.Dispose();
                sr.Close();
                fs.Dispose();
                fs.Close();
                sr = null;
                fs = null;
            }
            catch (Exception ex)
            {
                _log.Error("ファイルの読み込み処理に失敗[" + file + "]", ex);
            }
            finally
            {
                DbClose();
            }

            if (mstNaccs.Count == 0)
            {
                mstNaccs.Add(mstNacc);
            }
            var processTime = DateTime.Now;
            //バックアップフォルダの日付フォルダに移動
            var backupPath = MoveBackupFolder(ediFile, processTime.ToString("yyyyMMddhhmmss"));
            foreach (var nacc in mstNaccs)
            {
                nacc.NaccsType = 4;
                nacc.NaccsFolder = "YPCS";
                nacc.NaccsReceiveFile = backupPath;
                nacc.ProcessTime = processTime;
            }
            InsertMstNaccs(mstNaccs);
        }

        internal void LinkageExcLst(EdiFile ediFile)
        {
            var file = ediFile.FilePath;
            _log.Info("ファイル読み込み処理[" + file + "]");

            if (!File.Exists(file))
            {
                _log.Info("ファイルが存在しない[" + file + "]");
                return;
            }

            var mstNaccs = new List<MstNacc>();
            var mstNacc = new MstNacc(ediFile.FilePartShipper);
            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);
                //ファイル読み込み
                var buff = string.Empty;
                var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                var sr = new StreamReader(fs, Encoding.GetEncoding("shift-jis"));

                while (!sr.EndOfStream)
                {
                    ImcExcSnd ediDate;
                    try
                    {
                        buff = sr.ReadLine();
                        if (string.IsNullOrWhiteSpace(buff)) continue;

                        ediDate = new ImcExcSnd(buff);
                    }
                    catch (Exception ex)
                    {
                        _log.Error("ファイルの読み込み処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }

                    try
                    {
                        //コンテナ情報テーブルへの登録処理
                        var mc = MainControl.Instance;
                        if (!_dba.MergeBookingContainer(ediDate, mstNacc))
                        {
                            if (mstNacc.NaccsErrorCd.ToInt() != 0)
                                mstNaccs.Add(mstNacc);
                            mstNacc = new MstNacc(ediFile.FilePartShipper);
                            _log.Info("コンテナ情報テーブルへの登録に失敗したが、処理は継続");
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error("データ登録処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }
                }
                sr.Dispose();
                sr.Close();
                fs.Dispose();
                fs.Close();
                sr = null;
                fs = null;
            }
            catch (Exception ex)
            {
                _log.Error("ファイルの読み込み処理に失敗[" + file + "]", ex);
            }
            finally
            {
                DbClose();
            }

            if (mstNaccs.Count == 0)
            {
                mstNaccs.Add(mstNacc);
            }
            var processTime = DateTime.Now;
            //バックアップフォルダの日付フォルダに移動
            var backupPath = MoveBackupFolder(ediFile, processTime.ToString("yyyyMMddhhmmss"));
            foreach (var nacc in mstNaccs)
            {
                nacc.NaccsType = 4;
                nacc.NaccsFolder = "YPCS";
                nacc.NaccsReceiveFile = backupPath;
                nacc.ProcessTime = processTime;
            }
            InsertMstNaccs(mstNaccs);
        }

        internal void LinkageEdiLst(EdiFile ediFile)
        {
            var file = ediFile.FilePath;
            _log.Info("ファイル読み込み処理[" + file + "]");

            if (!File.Exists(file))
            {
                _log.Info("ファイルが存在しない[" + file + "]");
                return;
            }

            var mstNaccs = new List<MstNacc>();
            var mstNacc = new MstNacc(ediFile.FilePartShipper);
            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);
                //ファイル読み込み
                var buff = string.Empty;
                var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                var sr = new StreamReader(fs, Encoding.GetEncoding("shift-jis"));

                while (!sr.EndOfStream)
                {
                    LstSnd ediDate;
                    try
                    {
                        buff = sr.ReadLine();
                        if (string.IsNullOrWhiteSpace(buff)) continue;

                        ediDate = new LstSnd(buff);
                    }
                    catch (Exception ex)
                    {
                        _log.Error("ファイルの読み込み処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }

                    try
                    {
                        //コンテナ許可情報テーブルへの登録処理
                        var mc = MainControl.Instance;
                        var errors = _dba.MergePermitContainer(ediDate);
                        if (errors.Any())
                        {
                            foreach (var error in errors)
                            {
                                mstNaccs.Add(error);
                            }
                            _log.Info("コンテナ許可情報テーブルへの登録に失敗したが、処理は継続");
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error("データ登録処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }
                }
                sr.Dispose();
                sr.Close();
                fs.Dispose();
                fs.Close();
                sr = null;
                fs = null;
            }
            catch (Exception ex)
            {
                _log.Error("ファイルの読み込み処理に失敗[" + file + "]", ex);
            }
            finally
            {
                DbClose();
            }

            if (mstNaccs.Count == 0)
            {
                mstNaccs.Add(mstNacc);
            }
            var processTime = DateTime.Now;
            //バックアップフォルダの日付フォルダに移動
            var backupPath = MoveBackupFolder(ediFile, processTime.ToString("yyyyMMddhhmmss"));
            foreach (var nacc in mstNaccs)
            {
                nacc.NaccsType = 4;
                nacc.NaccsFolder = "YPCS";
                nacc.NaccsReceiveFile = backupPath;
                nacc.ProcessTime = processTime;
            }
            InsertMstNaccs(mstNaccs);
        }

        internal void LinkageActLst(EdiFile ediFile)
        {
            var file = ediFile.FilePath;
            _log.Info("ファイル読み込み処理[" + file + "]");

            if (!File.Exists(file))
            {
                _log.Info("ファイルが存在しない[" + file + "]");
                return;
            }

            var mstNaccs = new List<MstNacc>();
            var mstNacc = new MstNacc(ediFile.FilePartShipper);
            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);
                //ファイル読み込み
                var buff = string.Empty;
                var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                var sr = new StreamReader(fs, Encoding.GetEncoding("shift-jis"));

                ActHSnd ediDateH = null;
                ActDSnd ediDateD = null;
                bool isNeedRegist = false;
                while (!sr.EndOfStream)
                {
                    try
                    {
                        buff = sr.ReadLine();
                        if (string.IsNullOrWhiteSpace(buff)) continue;

                        if (buff.StartsWith("HDR"))
                        { //ヘッダ
                            if (isNeedRegist)
                            {
                                isNeedRegist = false;
                                if (!_dba.RegistActResult(ediDateH, ediDateD, mstNacc))
                                {
                                    if (mstNacc.NaccsErrorCd.ToInt() != 0)
                                        mstNaccs.Add(mstNacc);
                                    mstNacc = new MstNacc(ediFile.FilePartShipper);
                                    _log.Info("実績テーブルへの登録に失敗したが、処理は継続");
                                }
                            }
                            ediDateH = new ActHSnd(buff);
                            ediDateD = null;
                            isNeedRegist = true;
                        }
                        else if (buff.StartsWith("FL1"))
                        { //明細行
                            ediDateD = new ActDSnd(buff);
                        }
                        else if (buff.StartsWith("DATAEND"))
                        { //終端
                            if (isNeedRegist)
                            {
                                isNeedRegist = false;
                                if (!_dba.RegistActResult(ediDateH, ediDateD, mstNacc))
                                {
                                    if (mstNacc.NaccsErrorCd.ToInt() != 0)
                                        mstNaccs.Add(mstNacc);
                                    mstNacc = new MstNacc(ediFile.FilePartShipper);
                                    _log.Info("実績テーブルへの登録に失敗したが、処理は継続");
                                }
                            }
                        }
                        else
                        {
                            continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error("ファイルの読み込み処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }
                }
                if (isNeedRegist)
                {
                    isNeedRegist = false;
                    if (!_dba.RegistActResult(ediDateH, ediDateD, mstNacc))
                    {
                        if (mstNacc.NaccsErrorCd.ToInt() != 0)
                            mstNaccs.Add(mstNacc);
                        mstNacc = new MstNacc(ediFile.FilePartShipper);
                        _log.Info("実績テーブルへの登録に失敗したが、処理は継続");
                    }
                }
                sr.Dispose();
                sr.Close();
                fs.Dispose();
                fs.Close();
                sr = null;
                fs = null;
            }
            catch (Exception ex)
            {
                _log.Error("ファイルの読み込み処理に失敗[" + file + "]", ex);
            }
            finally
            {
                DbClose();
            }

            if (mstNaccs.Count == 0)
            {
                mstNaccs.Add(mstNacc);
            }
            var processTime = DateTime.Now;
            //バックアップフォルダの日付フォルダに移動
            var backupPath = MoveBackupFolder(ediFile, processTime.ToString("yyyyMMddhhmmss"));
            foreach (var nacc in mstNaccs)
            {
                nacc.NaccsType = 4;
                nacc.NaccsFolder = "YPCS";
                nacc.NaccsReceiveFile = backupPath;
                nacc.ProcessTime = processTime;
            }
            InsertMstNaccs(mstNaccs);
        }

        internal void LinkageDlcLst(EdiFile ediFile)
        {
            var file = ediFile.FilePath;
            _log.Info("ファイル読み込み処理[" + file + "]");

            if (!File.Exists(file))
            {
                _log.Info("ファイルが存在しない[" + file + "]");
                return;
            }

            var mstNaccs = new List<MstNacc>();
            var mstNacc = new MstNacc(ediFile.FilePartShipper);
            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);
                //ファイル読み込み
                var buff = string.Empty;
                var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                var sr = new StreamReader(fs, Encoding.GetEncoding("shift-jis"));

                DlcHSnd ediDateH = null;
                DlcD1Snd ediDateD1 = null;
                DlcD2Snd ediDateD2 = null;
                bool isNeedRegist = false;
                while (!sr.EndOfStream)
                {
                    try
                    {
                        buff = sr.ReadLine();
                        if (string.IsNullOrWhiteSpace(buff)) continue;

                        if (buff.StartsWith("HDR"))
                        { //ヘッダ(本船情報)
                            if (isNeedRegist)
                            {
                                if (!_dba.RegistDlcResult(ediDateH, ediDateD1, ediDateD2, mstNacc))
                                {
                                    if (mstNacc.NaccsErrorCd.ToInt() != 0)
                                        mstNaccs.Add(mstNacc);
                                    mstNacc = new MstNacc(ediFile.FilePartShipper);
                                    _log.Info("実績テーブルへの登録に失敗したが、処理は継続");
                                }
                                isNeedRegist = false;
                            }
                            ediDateH = new DlcHSnd(buff);
                            ediDateD1 = null;
                            ediDateD2 = null;
                            isNeedRegist = true;
                        }
                        else if (buff.StartsWith("FL1"))
                        { //明細行(コンテナ情報)
                            if (isNeedRegist)
                            {
                                ediDateD1 = new DlcD1Snd(buff);
                                ediDateD2 = new DlcD2Snd();
                                if (!_dba.RegistDlcResult(ediDateH, ediDateD1, ediDateD2, mstNacc))
                                {
                                    if (mstNacc.NaccsErrorCd.ToInt() != 0)
                                        mstNaccs.Add(mstNacc);
                                    mstNacc = new MstNacc(ediFile.FilePartShipper);
                                    _log.Info("実績テーブルへの登録に失敗したが、処理は継続");
                                }
                                isNeedRegist = false;
                            }
                            ediDateD2 = null;
                            isNeedRegist = true;
                        }
                        else if (buff.StartsWith("FL2"))
                        { //明細行(危険品)
                            if (ediDateD1 == null)
                                ediDateD1 = new DlcD1Snd();

                            ediDateD2 = new DlcD2Snd(buff);
                            if (isNeedRegist)
                            {
                                if (!_dba.RegistDlcResult(ediDateH, ediDateD1, ediDateD2, mstNacc))
                                {
                                    if (mstNacc.NaccsErrorCd.ToInt() != 0)
                                        mstNaccs.Add(mstNacc);
                                    mstNacc = new MstNacc(ediFile.FilePartShipper);
                                    _log.Info("実績テーブルへの登録に失敗したが、処理は継続");
                                }
                                isNeedRegist = true;
                            }
                        }
                        else if (buff.StartsWith("DATAEND"))
                        { //終端
                            isNeedRegist = false;
                        }
                        else
                        {
                            continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error("ファイルの読み込み処理に失敗[" + file + "] Data[" + buff + "]", ex);
                        //break;
                        continue;
                    }
                }
                if (isNeedRegist)
                {
                    if (!_dba.RegistDlcResult(ediDateH, ediDateD1, ediDateD2, mstNacc))
                    {
                        if (mstNacc.NaccsErrorCd.ToInt() != 0)
                            mstNaccs.Add(mstNacc);
                        mstNacc = new MstNacc(ediFile.FilePartShipper);
                        _log.Info("実績テーブルへの登録に失敗したが、処理は継続");
                    }
                    isNeedRegist = false;
                }
                sr.Dispose();
                sr.Close();
                fs.Dispose();
                fs.Close();
                sr = null;
                fs = null;
            }
            catch (Exception ex)
            {
                _log.Error("ファイルの読み込み処理に失敗[" + file + "]", ex);
            }
            finally
            {
                DbClose();
            }

            if (mstNaccs.Count == 0)
            {
                mstNaccs.Add(mstNacc);
            }
            var processTime = DateTime.Now;
            //バックアップフォルダの日付フォルダに移動
            var backupPath = MoveBackupFolder(ediFile, processTime.ToString("yyyyMMddhhmmss"));
            foreach (var nacc in mstNaccs)
            {
                nacc.NaccsType = 4;
                nacc.NaccsFolder = "YPCS";
                nacc.NaccsReceiveFile = backupPath;
                nacc.ProcessTime = processTime;
            }
            InsertMstNaccs(mstNaccs);
        }



        #region -- 共通関数関連 --
        private string MoveBackupFolder(EdiFile ediFile,string processTime)
        {
            var file = ediFile.FilePath;
            var fileName = ediFile.FileName;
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
