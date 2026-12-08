using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class FileMonitoringWorker : WorkerBase
    {

        #region -- Constructor --

        /// <summary> 
        /// コンストラクタ
        /// </summary>
        internal FileMonitoringWorker() : base()
        {
            MyName = "FileMonitoringWorker";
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
                    //指定フォルダ以下の全てのファイルを取得
                    string[] files = Directory.GetFiles(_config.ShareFolder, "*.*", SearchOption.AllDirectories);
                    if (files.Length == 0)
                    {
                        //スリープ
                        Thread.Sleep(_config.IntervalFileWatch.ToInt());
                        continue;
                    }

                    if (mc == null) { continue; }

                    //まずはEDIファイルのみ取り込み
                    //拡張子が一致するもののみ抽出
                    string[] patterns = { ".snd" };
                    files = files.Where(file => patterns.Any(pattern => file.ToLower().EndsWith(pattern))).ToArray();
                    var ediList = new List<EdiFile>();
                    foreach (var fi in files)
                    {
                        _log.Debug(fi.ToString());

                        var edi = new EdiFile(fi);
                        ediList.Add(edi);
                    }

                    //作成日付順で取り込み処理開始
                    ediList.Sort((c1, c2) =>
                    {
                        var order = c1.FilePartCreateDate.CompareTo(c2.FilePartCreateDate);
                        if (order != 0) return order;
                        return c1.FileDataTypeOrder.CompareTo(c2.FileDataTypeOrder);
                    });

                    LinkageEdiFile _lnkageEdiFile = new LinkageEdiFile();
                    foreach (var fi in ediList)
                    {
                        try
                        {
                            switch (fi.FilePartDataType)
                            {
                                case "VS": //本船動静
                                    _log.Info($"ファイル取り込み：[本船動静][{fi.FileName}]");
                                    _lnkageEdiFile.LinkageEdiVs(fi);
                                    break;
                                case "LST": //積卸情報
                                    _log.Info($"ファイル取り込み：[積卸情報][{fi.FileName}]");
                                    _lnkageEdiFile.LinkageEdiLst(fi);
                                    break;
                                case "IMC": //輸入コンテナ情報
                                    _log.Info($"ファイル取り込み：[輸入コンテナ情報][{fi.FileName}]");
                                    _lnkageEdiFile.LinkageImcLst(fi);
                                    break;
                                case "EXC": //輸出コンテナ情報
                                    _log.Info($"ファイル取り込み：[輸出コンテナ情報][{fi.FileName}]");
                                    _lnkageEdiFile.LinkageExcLst(fi);
                                    break;
                                case "IMB": //輸入ボリューム情報
                                    _log.Info($"ファイル取り込み：[輸入ボリューム情報][{fi.FileName}]");
                                    _lnkageEdiFile.LinkageImbLst(fi);
                                    break;
                                case "EXB": //輸出ボリューム情報
                                    _log.Info($"ファイル取り込み：[輸出ボリューム情報][{fi.FileName}]");
                                    _lnkageEdiFile.LinkageExbLst(fi);
                                    break;
                                case "AC6": //Activity(ゲート実績)
                                case "CN6": //コンテナ情報通知？
                                    _log.Info($"ファイル取り込み：[Activity(ゲート実績)][{fi.FileName}]");
                                    _lnkageEdiFile.LinkageActLst(fi);
                                    break;
                                case "DL6": //Stowage(本船実績)
                                    _log.Info($"ファイル取り込み：[Stowage(本船実績)][{fi.FileName}]");
                                    _lnkageEdiFile.LinkageDlcLst(fi);
                                    break;
                                default:
                                    _log.Info($"ファイル取り込みスキップ：[不明なデータタイプ][{fi.FilePartDataType}][{fi.FileName}]");
                                    break;
                            }
                        }
                        catch (Exception ex)
                        {
                            _log.Error(ex);
                        }
                    }

                    //EDIファイル以外（IMI、CODECO、COARRI）
                    LinkageNaccsFile _linkageNaccsFile = new LinkageNaccsFile();
                    LinkageCodecoFile _linkageCodecoFile = new LinkageCodecoFile();
                    LinkageCoarriFile _linkageCoarriFile = new LinkageCoarriFile();
                    //指定フォルダ以下の全てのファイルを取得
                    files = Directory.GetFiles(_config.ShareFolder, "*.*", SearchOption.AllDirectories);
                    files = files.Where(file => !patterns.Any(pattern => file.ToLower().EndsWith(pattern))).ToArray();
                    foreach (var fi in files)
                    {
                        _log.Debug(fi.ToString());

                        //Shareフォルダへのルート部分は不要
                        var filePath = fi.SubStr(_config.ShareFolder.Length);
                        var dirs = filePath.Split('\\');
                        if (dirs.Length > 2)
                        {
                            var lines = Utility.ReadFileToStringLines(fi);
                            if (lines.Count == 0) continue;

                            //Shareフォルダ以下は「ターミナル」-「ファイル種類」-「船社」-「ファイル名」の構成（船社以降はあまり細かく見ない）
                            var terminal = dirs[1];
                            var fileType = dirs[2].ToLower();
                            var shippingCd = dirs.Length > 4 ? dirs[3] : "";
                            terminal = ConvertTerminalFolder(terminal);

                            if (fileType == _config.ImiFolder.ToLower())
                            {
                                _linkageNaccsFile.LinkageNaccsRcvFile(fi, lines, terminal, shippingCd);
                            }
                            else if (fileType == _config.CodecoFolder.ToLower())
                            {
                                _linkageCodecoFile.LinkageFile(fi, lines, terminal, shippingCd);
                            }
                            else if (fileType == _config.CoarriFolder.ToLower())
                            {
                                _linkageCoarriFile.LinkageFile(fi, lines, terminal, shippingCd);
                            }
                        }
                    }

                    Thread.Sleep(_config.IntervalFileWatch.ToInt());
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                }
            }
        }

        private string ConvertTerminalFolder(string terminal)
        {
            var ret = terminal;
            if (terminal.Contains("C18"))
            {
                ret = "C18";
            }
            else if (terminal.Contains("C16"))
            {
                ret = "C16";
            }
            else if (terminal.Contains("C13"))
            {
                ret = "C13";
            }

            return ret;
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
