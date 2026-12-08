using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace MsExInvLinkage
{
    internal class LinkageCodecoFile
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

            var isDoRedist = false;
            var isNeedRegist = false;
            var isoData = new CodecoBase();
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
                                RegistCodecoResult(isoData, mstNaccs, terminal, shippingCd);
                                group = 0;
                            }
                        }
                        if (group > 1)
                        {
                            if (seg == "UNH" ||
                                seg == "BGM")
                            {
                                isNeedRegist = false;
                                isDoRedist = true;
                                RegistCodecoResult(isoData, mstNaccs, terminal, shippingCd);
                                group = 0;
                            }
                        }
                    }


                    if (group == 9)
                    {
                        if (seg != "CNT" &&
                            seg != "UNT")
                        {
                            group++;
                        }
                    }
                    if (group == 10)
                    {
                        if (seg != "UNZ")
                        {
                            group++;
                        }
                    }
                    if (group == 11)
                    {
                        if (isNeedRegist)
                        {
                            isNeedRegist = false;
                            isDoRedist = true;
                            RegistCodecoResult(isoData, mstNaccs, terminal, shippingCd);
                        }
                        group = 0;
                        isoData = new CodecoBase();
                    }

                    if (group == 0)
                    {
                        if (seg != "UNA" &&
                            seg != "UNB")
                        {
                            group++;
                        }
                        else if(!isNeedRegist)
                        {
                            isNeedRegist = true;
                            isoData.CMainList.Clear();
                            var codecoMain = new CodecoMain();
                            isoData.CMainList.Add(codecoMain);
                        }
                    }
                    if (group == 1)
                    {
                        if (seg != "UNH" &&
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
                            var codecoMain = new CodecoMain();
                            isoData.CMainList.Add(codecoMain);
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
                        else if(!isNeedRegist)
                        {
                            isNeedRegist = true;
                            isoData.CMainList.Clear();
                            var codecoMain = new CodecoMain();
                            isoData.CMainList.Add(codecoMain);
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
                    if (group == 4 || group == 5)
                    {
                        if (group == 4)
                        {
                            if (seg != "GID" &&
                                seg != "HAN" &&
                                seg != "FTX" &&
                                seg != "PIA" &&
                                seg != "MEA" &&
                                seg != "TMP" &&
                                seg != "RNG" &&
                                seg != "SGP")
                            {
                                group++;
                            }
                        }
                        if (group == 5)
                        {
                            if (seg != "DGS" &&
                            seg != "FTX")
                            {
                                if (seg == "GID")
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
                    if (group == 6 || group == 7 || group == 8)
                    {
                        if (group == 6)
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
                                seg != "EQA")
                            {
                                group++;
                            }
                        }
                        if (group == 7)
                        {
                            if (seg != "DAM" &&
                            seg != "COD")
                            {
                                if (seg == "EQD")
                                {
                                    group = 6;
                                }
                                else
                                {
                                    group++;
                                }
                            }
                        }

                        if (group == 8)
                        {
                            if (seg != "TDT" &&
                                seg != "LOC" &&
                                seg != "DTM" &&
                                seg != "NAD")
                            {
                                if (seg == "EQD")
                                {
                                    group = 6;
                                }
                                else
                                {
                                    group++;
                                }
                            }
                        }
                    }
                    if (group == 9)
                    {
                        if (seg != "CNT" &&
                            seg != "UNT")
                        {
                            group++;
                        }
                    }
                    if (group == 10)
                    {
                        if (seg != "UNZ")
                        {
                            group++;
                        }
                    }
                    if (group == 11)
                    {
                        if (isNeedRegist)
                        {
                            isNeedRegist = false;
                            isDoRedist = true;
                            RegistCodecoResult(isoData , mstNaccs, terminal, shippingCd);
                        }
                        group = 0;
                        isoData = new CodecoBase();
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
                        var codecoMain = isoData.CMainList.LastOrDefault();
                        if (codecoMain == null) continue;
                        if (seg == "UNH")
                        {
                            codecoMain.CHeader.UNH.ReadLine(segLine);
                        }
                        else if (seg == "BGM")
                        {
                            codecoMain.CHeader.BGM.ReadLine(segLine);
                        }
                        else if (seg == "FTX")
                        {
                            var ediSeg=new EdiSegmentFTX();
                            ediSeg.ReadLine(segLine);
                            codecoMain.CHeader.FTXList.Add(ediSeg);
                        }
                        else if (seg == "RFF")
                        {
                            var ediSeg = new EdiSegmentRFF();
                            ediSeg.ReadLine(segLine);
                            codecoMain.CHeader.RFFList.Add(ediSeg);
                        }
                    }
                    else if (group == 2)
                    {
                        var codecoMain = isoData.CMainList.LastOrDefault();
                        if (codecoMain == null) continue;
                        if (seg == "TDT")
                        {
                            codecoMain.CGroup1.TDT.ReadLine(segLine);
                        }
                        else if (seg == "RFF")
                        {
                            var ediSeg = new EdiSegmentRFF();
                            ediSeg.ReadLine(segLine);
                            codecoMain.CGroup1.RFFList.Add(ediSeg);
                        }
                        else if (seg == "LOC")
                        {
                            var ediSeg = new EdiSegmentLOC();
                            ediSeg.ReadLine(segLine);
                            codecoMain.CGroup1.LOCList.Add(ediSeg);
                        }
                        else if (seg == "DTM")
                        {
                            var ediSeg = new EdiSegmentDTM();
                            ediSeg.ReadLine(segLine);
                            codecoMain.CGroup1.DTMList.Add(ediSeg);
                        }
                    }
                    else if (group == 3)
                    {
                        var codecoMain = isoData.CMainList.LastOrDefault();
                        if (codecoMain == null) continue;
                        if (seg == "NAD")
                        {
                            var ediGrp = new CodecoGroup2();
                            codecoMain.CGroup2List.Add(ediGrp);
                            ediGrp.NAD.ReadLine(segLine);
                        }
                        else if (seg == "CTA")
                        {
                            var ediGrp = codecoMain.CGroup2List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentCTA();
                            ediSeg.ReadLine(segLine);
                            ediGrp.CTAList.Add(ediSeg);
                        }
                    }
                    else if (group == 4)
                    {
                        var codecoMain = isoData.CMainList.LastOrDefault();
                        if (codecoMain == null) continue;
                        if (seg == "GID")
                        {
                            var ediGrp = new CodecoGroup3();
                            codecoMain.CGroup3List.Add(ediGrp);
                            ediGrp.GID.ReadLine(segLine);
                        }
                        else if (seg == "HAN")
                        {
                            var ediGrp = codecoMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentHAN();
                            ediSeg.ReadLine(segLine);
                            ediGrp.HANList.Add(ediSeg);
                        }
                        else if (seg == "FTX")
                        {
                            var ediGrp = codecoMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentFTX();
                            ediSeg.ReadLine(segLine);
                            ediGrp.FTXList.Add(ediSeg);
                        }
                        else if (seg == "PIA")
                        {
                            var ediGrp = codecoMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentPIA();
                            ediSeg.ReadLine(segLine);
                            ediGrp.PIAList.Add(ediSeg);
                        }
                        else if (seg == "MEA")
                        {
                            var ediGrp = codecoMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentMEA();
                            ediSeg.ReadLine(segLine);
                            ediGrp.MEAList.Add(ediSeg);
                        }
                        else if (seg == "TMP")
                        {
                            var ediGrp = codecoMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentTMP();
                            ediSeg.ReadLine(segLine);
                            ediGrp.TMPList.Add(ediSeg);
                        }
                        else if (seg == "RNG")
                        {
                            var ediGrp = codecoMain.CGroup3List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentRNG();
                            ediSeg.ReadLine(segLine);
                            ediGrp.RNGList.Add(ediSeg);
                        }
                        else if (seg == "SPG")
                        {
                            //var ediGrp = codecoMain.CGroup3List.LastOrDefault();
                            //if (ediGrp == null) continue;
                            //var ediSeg = new EdiSegmentSPG();
                            //ediSeg.ReadLine(segLine);
                            //ediGrp.SPGList.Add(ediSeg);
                        }
                    }
                    else if (group == 5)
                    {
                        var codecoMain = isoData.CMainList.LastOrDefault();
                        if (codecoMain == null) continue;
                        var ediGrp = codecoMain.CGroup3List.LastOrDefault();
                        if (ediGrp == null) continue;
                        if (seg == "DGS")
                        {
                            var ediGrp2 = new CodecoGroup4();
                            ediGrp.CGroup4List.Add(ediGrp2);
                            ediGrp2.DGS.ReadLine(segLine);
                        }
                        else if (seg == "FTX")
                        {
                            var ediGrp2 = ediGrp.CGroup4List.LastOrDefault();
                            if (ediGrp2 == null) continue;
                            var ediSeg = new EdiSegmentFTX();
                            ediSeg.ReadLine(segLine);
                            ediGrp2.FTXList.Add(ediSeg);
                        }
                    }
                    else if (group == 6)
                    {
                        var codecoMain = isoData.CMainList.LastOrDefault();
                        if (codecoMain == null) continue;
                        if (seg == "EQD")
                        {
                            var ediGrp = new CodecoGroup5();
                            codecoMain.CGroup5List.Add(ediGrp);
                            ediGrp.EQD.ReadLine(segLine);
                        }
                        else if (seg == "RFF")
                        {
                            var ediGrp = codecoMain.CGroup5List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentRFF();
                            ediSeg.ReadLine(segLine);
                            ediGrp.RFFList.Add(ediSeg);
                        }
                        else if (seg == "TMD")
                        {
                            var ediGrp = codecoMain.CGroup5List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentTMD();
                            ediSeg.ReadLine(segLine);
                            ediGrp.TMDList.Add(ediSeg);
                        }
                        else if (seg == "DTM")
                        {
                            var ediGrp = codecoMain.CGroup5List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentDTM();
                            ediSeg.ReadLine(segLine);
                            ediGrp.DTMList.Add(ediSeg);
                        }
                        else if (seg == "LOC")
                        {
                            var ediGrp = codecoMain.CGroup5List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentLOC();
                            ediSeg.ReadLine(segLine);
                            ediGrp.LOCList.Add(ediSeg);
                        }
                        else if (seg == "MEA")
                        {
                            var ediGrp = codecoMain.CGroup5List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentMEA();
                            ediSeg.ReadLine(segLine);
                            ediGrp.MEAList.Add(ediSeg);
                        }
                        else if (seg == "DIM")
                        {
                            var ediGrp = codecoMain.CGroup5List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentDIM();
                            ediSeg.ReadLine(segLine);
                            ediGrp.DIMList.Add(ediSeg);
                        }
                        else if (seg == "SEL")
                        {
                            var ediGrp = codecoMain.CGroup5List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentSEL();
                            ediSeg.ReadLine(segLine);
                            ediGrp.SELList.Add(ediSeg);
                        }
                        else if (seg == "FTX")
                        {
                            var ediGrp = codecoMain.CGroup5List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentFTX();
                            ediSeg.ReadLine(segLine);
                            ediGrp.FTXList.Add(ediSeg);
                        }
                        else if (seg == "EQA")
                        {
                            var ediGrp = codecoMain.CGroup5List.LastOrDefault();
                            if (ediGrp == null) continue;
                            var ediSeg = new EdiSegmentEQA();
                            ediSeg.ReadLine(segLine);
                            ediGrp.EQAList.Add(ediSeg);
                        }
                    }
                    else if (group == 7)
                    {
                        var codecoMain = isoData.CMainList.LastOrDefault();
                        if (codecoMain == null) continue;
                        var ediGrp = codecoMain.CGroup5List.LastOrDefault();
                        if (ediGrp == null) continue;
                        if (seg == "DAM")
                        {
                            var ediGrp2 = new CodecoGroup6();
                            ediGrp.CGroup6List.Add(ediGrp2);
                            ediGrp2.DAM.ReadLine(segLine);
                        }
                        else if (seg == "COD")
                        {
                            var ediGrp2 = ediGrp.CGroup6List.LastOrDefault();
                            if (ediGrp2 == null) continue;
                            ediGrp2.COD.ReadLine(segLine);
                        }
                    }
                    else if (group == 8)
                    {
                        var codecoMain = isoData.CMainList.LastOrDefault();
                        if (codecoMain == null) continue;
                        var ediGrp = codecoMain.CGroup5List.LastOrDefault();
                        if (ediGrp == null) continue;
                        if (seg == "TDT")
                        {
                            var ediGrp2 = new CodecoGroup7();
                            ediGrp.CGroup7List.Add(ediGrp2);
                            ediGrp2.TDT.ReadLine(segLine);
                        }
                        else if (seg == "LOC")
                        {
                            var ediGrp2 = ediGrp.CGroup7List.LastOrDefault();
                            if (ediGrp2 == null) continue;
                            ediGrp2.LOC.ReadLine(segLine);
                        }
                        else if (seg == "DTM")
                        {
                            var ediGrp2 = ediGrp.CGroup7List.LastOrDefault();
                            if (ediGrp2 == null) continue;
                            ediGrp2.DTM.ReadLine(segLine);
                        }
                        else if (seg == "NAD")
                        {
                            var ediSeg = new EdiSegmentNAD();
                            ediSeg.ReadLine(segLine);
                            ediGrp.NADList.Add(ediSeg);
                        }
                    }
                    else if (group == 9)
                    {
                        var codecoMain = isoData.CMainList.LastOrDefault();
                        if (codecoMain == null) continue;
                        if (seg == "CNT")
                        {
                            codecoMain.CSummary.CNT.ReadLine(segLine);
                        }
                        else if (seg == "UNT")
                        {
                            codecoMain.CSummary.UNT.ReadLine(segLine);
                        }
                    }
                    else if (group == 10)
                    {
                        var codecoMain = isoData.CMainList.LastOrDefault();
                        if (codecoMain == null) continue;
                        if (seg == "UNZ")
                        {
                            codecoMain.CSummary.UNZ.ReadLine(segLine);
                        }
                    }

                }
            }

            if (isNeedRegist)
            {
                isDoRedist = true;
                RegistCodecoResult(isoData, mstNaccs, terminal, shippingCd);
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
                mstNacc.NaccsType = 5;
                mstNacc.NaccsFolder = "CODECO";
                mstNacc.NaccsReceiveFile = backupPath;
                mstNacc.ProcessTime = processTime;
            }
            InsertMstNaccs(mstNaccs);
        }

        private void RegistCodecoResult(CodecoBase isoData, List<MstNacc> mstNaccs, string terminal, string shippingCd)
        {

            try
            {
                DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);

                _dba.RegistCodecoResult(isoData, mstNaccs, terminal, shippingCd);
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
