using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace MsExInvLinkage
{
    internal class LinkageCoarriFile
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

        internal void LinkageFile(string filePath, List<string> lines, string terminal, string shippingCd)
        {
            var mstNaccs = new List<MstNacc>();

            var isDoRedist = true;
            var isNeedRegist = false;
            var isoData = new CoarriBase();
            var group = 0;
            var segBk = "";
            var lineCnt = 0;
            var segCnt = 0;
            foreach (var line in lines)
            {
                lineCnt++;
                var segLines = line.Split('\'');
                foreach (var segLine in segLines)
                {
                    if (string.IsNullOrWhiteSpace(segLine)) continue;

                    segCnt++;
                    string seg = segLine.SubStr(0, 3).Trim();

                    #region セグメント判断
                    //繰り返し対策
                    if (isNeedRegist)
                    {
                        if (group > 0)
                        {
                            if (seg == "UNA" ||
                                seg == "UNB")
                            {
                                isNeedRegist = false;
                                isDoRedist = true;
                                RegistCoarriResult(isoData, mstNaccs, terminal, shippingCd);
                                group = 0;
                            }
                        }
                        if (group > 1)
                        {
                            if (seg == "UNG" ||
                                seg == "UNH" ||
                                seg == "BGM")
                            {
                                isNeedRegist = false;
                                isDoRedist = true;
                                RegistCoarriResult(isoData, mstNaccs, terminal, shippingCd);
                                group = 0;
                            }
                        }
                    }

                    if (group == 7)
                    {
                        if (seg != "CNT" &&
                            seg != "UNT" &&
                            seg != "UNE")
                        {
                            group++;
                        }
                    }
                    if (group == 8)
                    {
                        if (seg != "UNZ")
                        {
                            group++;
                        }
                    }
                    if (group == 9)
                    {
                        if (isNeedRegist)
                        {
                            isNeedRegist = false;
                            isDoRedist = true;
                            RegistCoarriResult(isoData, mstNaccs, terminal, shippingCd);
                        }
                        group = 0;
                        isoData = new CoarriBase();
                    }

                    if (group == 0)
                    {
                        if (seg != "UNA" &&
                            seg != "UNB")
                        {
                            group++;
                        }
                        else if (!isNeedRegist)
                        {
                            isNeedRegist = true;
                            isoData.CMainList.Clear();
                            var CoarriMain = new CoarriMain();
                            isoData.CMainList.Add(CoarriMain);
                        }
                    }
                    if (group == 1)
                    {
                        if (seg != "UNG" &&
                            seg != "UNH" &&
                            seg != "BGM" &&
                            seg != "FTX" &&
                            seg != "RFF")
                        {
                            group++;
                        }
                        else if (!isNeedRegist)
                        {
                            isNeedRegist = true;
                            isoData.CMainList.Clear();
                            var CoarriMain = new CoarriMain();
                            isoData.CMainList.Add(CoarriMain);
                        }
                    }
                    if (group == 2)
                    {
                        if (seg != "TDT" &&
                            seg != "RFF" &&
                            seg != "LOC" &&
                            seg != "DTM")
                        {
                            group++;
                        }
                        else if (!isNeedRegist)
                        {
                            isNeedRegist = true;
                            isoData.CMainList.Clear();
                            var CoarriMain = new CoarriMain();
                            isoData.CMainList.Add(CoarriMain);
                        }
                    }
                    if (group == 3)
                    {
                        if (seg != "NAD" &&
                            seg != "CTA")
                        {
                            group++;
                        }
                    }
                    if (group == 4 || group == 5 || group == 6)
                    {
                        if (group == 4)
                        {
                            if (seg != "EQD" &&
                                seg != "RFF" &&
                                seg != "TMD" &&
                                seg != "DTM" &&
                                seg != "LOC" &&
                                seg != "MEA" &&
                                seg != "DIM" &&
                                seg != "TMP" &&
                                seg != "RNG" &&
                                seg != "SEL" &&
                                seg != "FTX" &&
                                seg != "DGS" &&
                                seg != "EQA")
                            {
                                group++;
                            }
                        }
                        if (group == 5)
                        {
                            if (seg != "DAM")
                            {
                                if (seg == "EQD")
                                {
                                    group = 4;
                                }
                                else
                                {
                                    group++;
                                }
                            }
                        }
                        if (group == 6)
                        {
                            if (seg != "TDT" &&
                                seg != "LOC" &&
                                seg != "DTM" &&
                                seg != "NAD")
                            {
                                if (seg == "EQD")
                                {
                                    group = 4;
                                }
                                else
                                {
                                    group++;
                                }
                            }
                        }
                    }
                    if (group == 7)
                    {
                        if (seg != "CNT" &&
                            seg != "UNT" &&
                            seg != "UNE")
                        {
                            group++;
                        }
                    }
                    if (group == 8)
                    {
                        if (seg != "UNZ")
                        {
                            group++;
                        }
                    }
                    if (group == 9)
                    {
                        if (isNeedRegist)
                        {
                            isNeedRegist = false;
                            isDoRedist = true;
                            RegistCoarriResult(isoData, mstNaccs, terminal, shippingCd);
                        }
                        group = 0;
                        isoData = new CoarriBase();
                        continue;
                    }
                    #endregion

                    if (group == 0)
                    {
                        if (seg == "UNA")
                        {
                            isoData.CHeader.UNA.ReadLine(segLine);
                        }
                        else if (seg == "UNB")
                        {
                            isoData.CHeader.UNB.ReadLine(segLine);
                        }
                    }
                    else if (group == 1)
                    {
                        var CoarriMain = isoData.CMainList.LastOrDefault();
                        if (CoarriMain == null) continue;
                        if (seg == "UNG")
                        {
                            CoarriMain.CHeader.UNG.ReadLine(segLine);
                        }
                        else if (seg == "UNH")
                        {
                            CoarriMain.CHeader.UNH.ReadLine(segLine);
                        }
                        else if (seg == "BGM")
                        {
                            CoarriMain.CHeader.BGM.ReadLine(segLine);
                        }
                        else if (seg == "FTX")
                        {
                            var ediSeg = new EdiSegmentFTX();
                            ediSeg.ReadLine(segLine);
                            CoarriMain.CHeader.FTXList.Add(ediSeg);
                        }
                        else if (seg == "RFF")
                        {
                            var ediSeg = new EdiSegmentRFF();
                            ediSeg.ReadLine(segLine);
                            CoarriMain.CHeader.RFFList.Add(ediSeg);
                        }
                    }
                    else if (group == 2)
                    {
                        var CoarriMain = isoData.CMainList.LastOrDefault();
                        if (CoarriMain == null) continue;
                        if (seg == "TDT")
                        {
                            CoarriMain.CGroup1.TDT.ReadLine(segLine);
                        }
                        else if (seg == "RFF")
                        {
                            var ediSeg = new EdiSegmentRFF();
                            ediSeg.ReadLine(segLine);
                            CoarriMain.CGroup1.RFFList.Add(ediSeg);
                        }
                        else if (seg == "LOC")
                        {
                            var ediSeg = new EdiSegmentLOC();
                            ediSeg.ReadLine(segLine);
                            CoarriMain.CGroup1.LOCList.Add(ediSeg);
                        }
                        else if (seg == "DTM")
                        {
                            var ediSeg = new EdiSegmentDTM();
                            ediSeg.ReadLine(segLine);
                            CoarriMain.CGroup1.DTMList.Add(ediSeg);
                        }
                    }
                    else if (group == 3)
                    {
                        var CoarriMain = isoData.CMainList.LastOrDefault();
                        if (CoarriMain == null) continue;
                        if (seg == "NAD")
                        {
                            var ediGrp = new CoarriGroup2();
                            CoarriMain.CGroup2List.Add(ediGrp);
                            ediGrp.NAD.ReadLine(segLine);
                        }
                    }
                    else if (group == 4)
                    {
                        var CoarriMain = isoData.CMainList.LastOrDefault();
                        if (CoarriMain == null) continue;
                        if (seg == "EQD")
                        {
                            var ediGrp = new CoarriGroup3();
                            CoarriMain.CGroup3List.Add(ediGrp);
                            ediGrp.EQD.ReadLine(segLine);
                        }
                        else if (seg == "RFF")
                        {
                            var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentRFF();
                            ediSeg.ReadLine(segLine);
                            ediGrp.RFFList.Add(ediSeg);
                        }
                        else if (seg == "TMD")
                        {
                            var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentTMD();
                            ediSeg.ReadLine(segLine);
                            ediGrp.TMDList.Add(ediSeg);
                        }
                        else if (seg == "DTM")
                        {
                            var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentDTM();
                            ediSeg.ReadLine(segLine);
                            ediGrp.DTMList.Add(ediSeg);
                        }
                        else if (seg == "LOC")
                        {
                            var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentLOC();
                            ediSeg.ReadLine(segLine);
                            ediGrp.LOCList.Add(ediSeg);
                        }
                        else if (seg == "MEA")
                        {
                            var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentMEA();
                            ediSeg.ReadLine(segLine);
                            ediGrp.MEAList.Add(ediSeg);
                        }
                        else if (seg == "DIM")
                        {
                            var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentDIM();
                            ediSeg.ReadLine(segLine);
                            ediGrp.DIMList.Add(ediSeg);
                        }
                        else if (seg == "TMP")
                        {
                            var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentTMP();
                            ediSeg.ReadLine(segLine);
                            ediGrp.TMPList.Add(ediSeg);
                        }
                        else if (seg == "RNG")
                        {
                            var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentRNG();
                            ediSeg.ReadLine(segLine);
                            ediGrp.RNGList.Add(ediSeg);
                        }
                        else if (seg == "SEL")
                        {
                            var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentSEL();
                            ediSeg.ReadLine(segLine);
                            ediGrp.SELList.Add(ediSeg);
                        }
                        else if (seg == "FTX")
                        {
                            var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentFTX();
                            ediSeg.ReadLine(segLine);
                            ediGrp.FTXList.Add(ediSeg);
                        }
                        else if (seg == "EQA")
                        {
                            var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentEQA();
                            ediSeg.ReadLine(segLine);
                            ediGrp.EQAList.Add(ediSeg);
                        }
                    }
                    else if (group == 5)
                    {
                        var CoarriMain = isoData.CMainList.LastOrDefault();
                        if (CoarriMain == null) continue;
                        var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                        if (ediGrp == null) continue;
                        if (seg == "DAM")
                        {
                            var ediGrp2 = new CoarriGroup4();
                            ediGrp.CGroup4List.Add(ediGrp2);
                            ediGrp2.DAM.ReadLine(segLine);
                        }
                    }
                    else if (group == 6)
                    {
                        var CoarriMain = isoData.CMainList.LastOrDefault();
                        if (CoarriMain == null) continue;
                        var ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                        if (ediGrp == null) continue;
                        if (seg == "TDT")
                        {
                            ediGrp.CGroup5.TDT.ReadLine(segLine);
                        }
                        else if (seg == "LOC")
                        {
                            ediGrp.CGroup5.LOC.ReadLine(segLine);
                        }
                        else if (seg == "DTM")
                        {
                            ediGrp.CGroup5.DTM.ReadLine(segLine);
                        }
                        else if (seg == "NAD")
                        {
                            ediGrp = CoarriMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            ediGrp.NAD.ReadLine(segLine);
                        }
                    }
                    else if (group == 7)
                    {
                        var CoarriMain = isoData.CMainList.LastOrDefault();
                        if (CoarriMain == null) continue;
                        if (seg == "CNT")
                        {
                            CoarriMain.CSummary.CNT.ReadLine(segLine);
                        }
                        else if (seg == "UNT")
                        {
                            CoarriMain.CSummary.UNT.ReadLine(segLine);
                        }
                        else if (seg == "UNE")
                        {
                            CoarriMain.CSummary.UNE.ReadLine(segLine);
                        }
                    }
                    else if (group == 8)
                    {
                        if (seg == "UNZ")
                        {
                            isoData.CTrailer.UNZ.ReadLine(segLine);
                        }
                    }

                }
            }

            if (isNeedRegist)
            {
                isDoRedist = true;
                RegistCoarriResult(isoData, mstNaccs, terminal, shippingCd);
            }
            if (!isDoRedist)
            {
                //一件も登録していない
                var mstNacc = new MstNacc(shippingCd);
                mstNacc.Message = string.Format(ErrMsg.NotRegistFile);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotRegistFile;
                mstNaccs.Add(mstNacc);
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
                mstNacc.NaccsType = 6;
                mstNacc.NaccsFolder = "COARRI";
                mstNacc.NaccsReceiveFile = backupPath;
                mstNacc.ProcessTime = processTime;
            }
            InsertMstNaccs(mstNaccs);
        }

        private void RegistCoarriResult(CoarriBase isoData, List<MstNacc> mstNaccs, string terminal, string shippingCd)
        {

            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);

                _dba.RegistCoarriResult(isoData, mstNaccs, terminal, shippingCd);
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
