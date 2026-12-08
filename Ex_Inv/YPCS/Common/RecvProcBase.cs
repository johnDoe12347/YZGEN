using Microsoft.VisualBasic;
using System.Text;
using System;

/// <summary>

/// 受信処理基本ｸﾗｽ(ｹﾞｰﾄｳｪｲｻｰﾊﾞｰ起動)

/// </summary>

/// <remarks></remarks>
public abstract class RecvProcBase
{

    /// <summary>
    /// 受信ﾓｰﾄﾞ
    /// </summary>
    protected enum RecMode : int
    {
        GWServer = 0    // ｹﾞｰﾄｳｪｲｻｰﾊﾞ受信
,
        Folder          // ﾌｫﾙﾀﾞ受信
    }

    protected abstract bool Init();
    protected abstract void MakeFileName(ref string RecvFileName);
    protected abstract bool SetRecInfo(string[] strLineLists);
    protected abstract bool DataCheck(string[] strLineLists, ref string cmpFlg);
    protected abstract int GetSaveMode();
    protected abstract bool UpdateYPCSDB();
    protected abstract bool InsertYPCSDB();

    protected abstract RecMode GetRecMode { get; }
    protected abstract string GetPgName { get;}
    protected abstract string GetPgID { get;}

    /// <summary>
    /// メイン処理
    /// </summary>
    /// <param name="CmdArgs"></param>
    /// <remarks></remarks>
    public void Main(string[] CmdArgs) // "BI","FolderPath","ProcessFolderPath","FinishedFolderPath"
    {
        string[] strLineLists = null;
        string c_FileName = "";   // 受信ﾌｧｲﾙ名
        bool result = false;   // 処理結果 [ true - 正常 / false - ｴﾗｰ ]
        string JobStatus = Common.NMA_JOB_END_ABNORMAL; // NISMAIL終了通知

        try
        {
            Common.c_PgID = GetPgID;
            Common.c_PgName = GetPgName;
            Common.MachineName = Strings.Left(Environment.MachineName, 12);

            // NACCS受信履歴初期化
            //Common.C_NcRecvHist.Init();
            //Common.C_NcRecvHist.strCmpFlg = Common.NNCRCVHIST_CMPFLG_ERROR;

            //// 【共通処理】共通INIファイルよりデータを取得
            //if (Common.GetIniSet() == false)
            //{
            //    Common.C_NcRecvHist.strMessage = "EDICOMMON.INI ファイルの読込みに失敗しました。[GetIniSet]";
            //    Common.sgOutputLog(Common.LOGKBN_ERR, Common.C_NcRecvHist.strMessage);
            //    return;
            //}

            //// DBオープン   Create DB Connection
            //if (Common.fgConnectDB(Common.c_ConctSV.EDI) == false)
            //{
            //    Common.C_NcRecvHist.strMessage = "DBオープンに失敗しました。[fgConnectDB]";
            //    Common.sgOutputLog(Common.LOGKBN_ERR, Common.C_NcRecvHist.strMessage);
            //    return;
            //}

            //switch (GetRecMode)
            //{
            //    case RecMode.GWServer:
            //        {

            //            // ｹﾞｰﾄｳｪｲｻｰﾊﾞｰより受信の場合

            //            // 引数チェック
            //            if (Common.CmdLineChk(CmdArgs, Common.c_PgName) == false)
            //            {
            //                Common.C_NcRecvHist.strMessage = "引数チェックに失敗しました。[CmdLineChk]";
            //                Common.sgOutputLog(Common.LOGKBN_ERR, Common.C_NcRecvHist.strMessage);
            //                return;
            //            }

            //            // 受信ﾌｧｲﾙのﾌｫﾙﾀﾞを取得する

            //            Common.c_SndRec = Common.c_SndRecMode.RcvGatius;
            //            Common.sgOutputLog(Common.LOGKBN_INFO, "受信(GATIUS)");

            //            // 受信ﾌｧｲﾙ名を編集する
            //            if (!Common.C_DEBUGMODE)
            //                c_FileName = System.IO.Path.Combine(Common.C_PATH_RECVFOLDER, "IMI_" + Common.c_SNO + "_" + string.Format("{0:yyyyMMddHHmmss}", DateAndTime.Now));
            //            else
            //                c_FileName = Common.fgGetIni("DEBUG", "FILE");

            //            // NACCS受信履歴のキー項目設定
            //            Common.C_NcRecvHist.DatRcvTime = DateTime.Now;
            //            Common.C_NcRecvHist.strNcWkCd = "";
            //            Common.C_NcRecvHist.strNcOutWkCd = "";
            //            Common.C_NcRecvHist.strRcvFile = System.IO.Path.GetFileName(c_FileName);

            //            // 起動ｱﾌﾟﾘｹｰｼｮﾝ実行時の初期設定を行う
            //            if (Common.fgNmeJobInitialize() == false)
            //            {
            //                Common.C_NcRecvHist.strMessage = "起動ｱﾌﾟﾘｹｰｼｮﾝ実行時の初期設定に失敗しました。[fgNmeJobInitialize]";
            //                Common.sgOutputLog(Common.LOGKBN_ERR, Common.C_NcRecvHist.strMessage);
            //                return;
            //            }

            //            // 使用ﾒｰﾙﾎﾞｯｸｽに届いているﾌｧｲﾙを、任意に指定したﾃﾝﾎﾟﾗﾘﾌｧｲﾙに書き出す
            //            if (Common.fgNmaGetUseFile(c_FileName) == false)
            //            {
            //                Common.C_NcRecvHist.strMessage = "使用ﾒｰﾙﾎﾞｯｸｽに届いているﾌｧｲﾙを、任意に指定したﾃﾝﾎﾟﾗﾘﾌｧｲﾙに書き出すのに失敗しました。[fgNmaGetUseFile]";
            //                Common.sgOutputLog(Common.LOGKBN_ERR, Common.C_NcRecvHist.strMessage);
            //                return;
            //            }

            //            // 受信ﾃﾞｰﾀを取得する
            //            if (Common.ReadRcvFile(c_FileName, ref strLineLists) == false)
            //            {
            //                Common.C_NcRecvHist.strMessage = "受信ﾌｧｲﾙの読み込みに失敗しました。[ReadRcvFile]";
            //                Common.sgOutputLog(Common.LOGKBN_ERR, Common.C_NcRecvHist.strMessage);
            //                return;
            //            }

            //            string NcUsrCd = "";  // 利用者ｺｰﾄﾞ

            //            // 業務ｺｰﾄﾞと出力情報ｺｰﾄﾞを取得する
            //            Common.GetOutputCommonItemFromLine(strLineLists[0], ref Common.C_NcRecvHist.strNcWkCd, ref Common.C_NcRecvHist.strNcOutWkCd, ref NcUsrCd);

            //            // GATIUS情報を取り除いた形でﾌｧｲﾙを再作成する
            //            if (ReMakeFile(c_FileName, strLineLists) == false)
            //            {
            //                Common.C_NcRecvHist.strMessage = "受信ﾌｧｲﾙの再作成に失敗しました。[ReMakeFile]";
            //                Common.sgOutputLog(Common.LOGKBN_ERR, Common.C_NcRecvHist.strMessage);
            //                return;
            //            }

            //            break;
            //        }

            //    case RecMode.Folder:
            //        {

            //            // ﾌｫﾙﾀﾞより受信の場合

            //            // 引数チェック  Get File Name
            //            if (Common.CmdLineChkRcvFolder(CmdArgs, ref c_FileName, Common.c_PgName) == false)
            //                return;

            //            //if (!string.IsNullOrEmpty(Common.c_MngKey1.Trim()) && !string.IsNullOrEmpty(Common.c_MngKey2.Trim()) && !string.IsNullOrEmpty(Common.c_MngKey3.Trim()))
            //            //{

            //            //    // c_MngKey1～3に値が設定されている場合は再受信処理をおこなう。

            //            //    Common.c_SndRec = Common.c_SndRecMode.ReRcv;
            //            //    Common.sgOutputLog(Common.LOGKBN_INFO, "再受信処理");
            //            //    //change convert.ToDateTime() becasue Cannot implicitly convert type 'string' to 'System.DateTime' in c#
            //            //    Common.C_NcRecvHist.DatRcvTime =Convert.ToDateTime(Common.c_MngKey1.Trim());
            //            //    Common.C_NcRecvHist.strNcWkCd = Common.c_MngKey2.Trim();
            //            //    Common.C_NcRecvHist.strNcOutWkCd = Common.c_MngKey3.Trim();
            //            //    Common.C_NcRecvHist.strRcvFile = System.IO.Path.GetFileName(Common.c_MngKey4.Trim());
            //            //}
            //            //else
            //            {

            //                // ﾌｫﾙﾀﾞ監視

            //                Common.c_SndRec = Common.c_SndRecMode.RcvFolder;
            //                Common.sgOutputLog(Common.LOGKBN_INFO, "ﾌｫﾙﾀﾞ監視");

            //                // NACCS受信履歴のキー項目設定
            //                Common.C_NcRecvHist.DatRcvTime = DateTime.Now;
            //                Common.C_NcRecvHist.strNcWkCd = "";
            //                Common.C_NcRecvHist.strNcOutWkCd = "";
            //                Common.C_NcRecvHist.strRcvFile = System.IO.Path.GetFileName(c_FileName);
            //            }

            //            // ﾌｧｲﾙ名を設定する
            //            //c_FileName = Common.c_MngKey4.Trim();

            //            // 受信ﾃﾞｰﾀを取得する  GET Data From Text File
            //            if (Common.ReadRcvFileRcvFolder(c_FileName, ref strLineLists) == false)
            //            {
            //                Common.C_NcRecvHist.strMessage = "受信ﾌｧｲﾙの読み込みに失敗しました。[ReadRcvFileRcvFolder]";
            //                Common.sgOutputLog(Common.LOGKBN_ERR, Common.C_NcRecvHist.strMessage);
            //                return;
            //            }

            //            // ﾌｫﾙﾀﾞ監視の場合は業務ｺｰﾄﾞと出力情報ｺｰﾄﾞを取得する
            //            if ((int)Common.c_SndRec == (int)Common.c_SndRecMode.RcvFolder)
            //            {
            //                string NcUsrCd = "";  // 利用者ｺｰﾄﾞ
            //                Common.GetOutputCommonItemFromLine(strLineLists[0], ref Common.C_NcRecvHist.strNcWkCd, ref Common.C_NcRecvHist.strNcOutWkCd, ref NcUsrCd);
            //            }

            //            break;
            //        }
            //}
       
            // 受信処理
            if (ProcMain(strLineLists) == false)
            {
                Common.sgOutputLog(Common.LOGKBN_NRM, Common.c_PgName + "[Main]No Data Effect!。" + Constants.vbCrLf);
                return;
            }
            
               

            // 正常終了
            JobStatus = Common.NMA_JOB_END_NORMAL;

            Common.sgOutputLog(Common.LOGKBN_NRM, Common.c_PgName + "[Main]正常終了しました。" + Constants.vbCrLf);
        }
        catch (Exception ex)
        {
            //Common.C_NcRecvHist.strMessage = "受信処理に失敗しました。[" + ex.Message + "]";
            //Common.sgOutputLog(Common.LOGKBN_ERR, Common.C_NcRecvHist.strMessage);
        }

        finally
        {

            // 終了処理
            //if ((int)Common.c_SndRec == (int)Common.c_SndRecMode.RcvGatius)
            //{

            //    // ｹﾞｰﾄｳｪｲｻｰﾊﾞｰより受信の場合

            //    // ｼﾞｮﾌﾞの終了をNISMAILに通知する
            //    if (Common.fgNmaJobEnd(JobStatus) == false)
            //    {
            //        Common.C_NcRecvHist.strMessage = "ｼﾞｮﾌﾞの終了をNISMAILに通知するのに失敗しました。[fgNmaJobEnd]";
            //        Common.sgOutputLog(Common.LOGKBN_ERR, Common.C_NcRecvHist.strMessage);
            //    }
            //}

            //// NACCS受信履歴登録
            //if ((int)Common.c_SndRec == (int)Common.c_SndRecMode.RcvGatius || (int)Common.c_SndRec == (int)Common.c_SndRecMode.RcvFolder)
            //{
            //    if (!Common.RegistNcRcvHist(Common.c_SaveMode.Insert, ref Common.C_NcRecvHist))
            //        Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "NACCS受信履歴の登録が失敗しました。[Insert]");
            //}
            //else if ((int)Common.c_SndRec == (int)Common.c_SndRecMode.ReRcv)
            //{
            //    if (!Common.RegistNcRcvHist(Common.c_SaveMode.Update, ref Common.C_NcRecvHist))
            //        Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "NACCS受信履歴の登録が失敗しました。[Update]");
            //}

            //Common.fgCloseDB(Common.c_ConctSV.EDI);

            //// 受信ﾌｧｲﾙをﾛｸﾞにｺﾋﾟｰする
            //Common.sgNACCSFileToLog(c_FileName);

            //if ((int)Common.c_SndRec == (int)Common.c_SndRecMode.RcvGatius || (int)Common.c_SndRec == (int)Common.c_SndRecMode.RcvFolder)

            //    // 受信ﾌｧｲﾙをﾊﾞｯｸｱｯﾌﾟﾌｫﾙﾀﾞにｺﾋﾟｰする
            //    Common.sgNACCSFileToBackup(Common.c_SendRecv.Recv, c_FileName);
        }
    }

    /// <summary>
    /// 受信処理
    /// </summary>
    /// <param name="strLineLists">ﾌｧｲﾙﾃﾞｰﾀ</param>
    /// <returns>True：正常　False：異常</returns>
    /// <remarks></remarks>
    public virtual bool ProcMain(string[] strLineLists)
    {
        string CmpFlg = "";

        try
        {
            // 初期処理
            if (Init() == false)
                return false;

            // ファイル読込処理(ファイル内の必要情報を配列に格納)
            if (SetRecInfo(strLineLists) == false)
                //add flase value becuase An object of a type convertible to 'bool' is required in c#
                return false;

            // ﾃﾞｰﾀﾁｪｯｸ
            if (DataCheck(strLineLists, ref CmpFlg) == false)
                //add flase value becuase An object of a type convertible to 'bool' is required in c#
                return false;

            // 取り込みｴﾗｰ（保留・エラー）の場合、処理を中断する。ただし正常終了
            //if ((CmpFlg ?? "") == Common.NNCRCVHIST_CMPFLG_ERROR || (CmpFlg ?? "") == Common.NNCRCVHIST_CMPFLG_HOLD)
            //    return true;

            // データ登録
            if (SaveYPCSDB() == false)
                //add flase value becuase An object of a type convertible to 'bool' is required in c#
                return false;

            // 正常終了
            return true;
        }
        catch (Exception ex)
        {
            Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[ProcMain(Catch)]受信処理に失敗しました。" + Constants.vbCrLf + ex.Message);
            //add flase value becuase An object of a type convertible to 'bool' is required in c#
            return false;
        }
    }

    /// <summary>
    /// 登録処理
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    protected virtual bool SaveYPCSDB()
    {
        bool SaveYPCSDBRet = default(bool);
        try
        {
            SaveYPCSDBRet = false;

            int SaveMode = default(int);

            // トランザクション開始
            Common.fgBiginTrans(Common.c_ConctSV.EDI);

            SaveMode = GetSaveMode();
            switch (SaveMode)
            {
                case var @case when @case == (int)Common.c_SaveMode.Insert:
                    {
                        if (!InsertYPCSDB())
                        {
                            Common.fgRoleBackTrans(Common.c_ConctSV.EDI);
                            return false;
                        }

                        break;
                    }

                case var case1 when case1 == (int)Common.c_SaveMode.Update:
                    {
                        if (!UpdateYPCSDB())
                        {
                            Common.fgRoleBackTrans(Common.c_ConctSV.EDI);
                            return false;
                        }

                        break;
                    }

                default:
                    {
                        Common.fgRoleBackTrans(Common.c_ConctSV.EDI);
                        return false;
                    }
            }

            // コミット
            Common.fgCommitTrans(Common.c_ConctSV.EDI);

            return true;

            return SaveYPCSDBRet;
        }
        catch (Exception ex)
        {
            SaveYPCSDBRet = false;
            Common.fgRoleBackTrans(Common.c_ConctSV.EDI);
            throw ex;
        }
    }

    /// <summary>
    /// ﾌｧｲﾙ再作成
    /// </summary>
    /// <param name="ReNakeFileName">再作成ﾌｧｲﾙ名s</param>
    /// <param name="strLineLists">ﾌｧｲﾙの内容</param>
    /// <returns></returns>
    protected bool ReMakeFile(string ReNakeFileName, string[] strLineLists)
    {
        string BkFileName = "";   // ﾊﾞｯｸｱｯﾌﾟﾌｧｲﾙ名

        try
        {

            // ﾊﾞｯｸｱｯﾌﾟﾌｧｲﾙ名を編集する
            BkFileName = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(ReNakeFileName), "bk_" + System.IO.Path.GetFileName(ReNakeFileName));

            // 既存ﾌｧｲﾙをﾊﾞｯｸｱｯﾌﾟしておく
            System.IO.File.Copy(ReNakeFileName, BkFileName);

            // 既存ﾌｧｲﾙを削除する
            if (System.IO.File.Exists(ReNakeFileName))
                System.IO.File.Delete(ReNakeFileName);

            // ﾌｧｲﾙを再作成する
            using (System.IO.StreamWriter Writer = new System.IO.StreamWriter(ReNakeFileName, false, Encoding.Default))
            {
                var loopTo = strLineLists.Length - 1;
                for (int i = 0; i <= loopTo; i++)
                    Writer.WriteLine(strLineLists[i]);

                Writer.Close();
            }

            return true;
        }
        catch (Exception ex)
        {
            Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[ReMakeFile(Catch)]ﾌｧｲﾙ再作成処理に失敗しました。" + Constants.vbCrLf + ex.Message);
            return false;
        }

        finally
        {

            // ﾊﾞｯｸｱｯﾌﾟﾌｧｲﾙを削除する
            if (System.IO.File.Exists(BkFileName))
                System.IO.File.Delete(BkFileName);
        }
    }
}

