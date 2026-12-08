using Microsoft.VisualBasic;
using System.Text;
using System;
using System.Data;

/// <summary>

/// 送信処理基本ｸﾗｽ

/// </summary>

/// <remarks></remarks>
public abstract class SendProcBase
{
    protected string strTextLength = "";    // 電文長を計算して格納する為の変数

    protected abstract string GetPgName { get; }
    protected abstract string GetPgID { get; }

    protected abstract void SendProc(ref string SendFileName, ref string NCTokuteiNum, ref string CmpFlg);

    protected abstract bool EditInputCommonItem(string NcWkCd, string ImpTokuteiNo, ref string InputCommonItem);

    /// <summary>
    /// 送信処理ﾒｲﾝ
    /// </summary>
    /// <param name="CmdArgs"></param>
    /// <remarks></remarks>
    public void Main(string[] CmdArgs)
    {
        string strRet = string.Empty;
        string CmpFlg = Common.C_PROCFLG_ERR;
        string c_FileName = "";
        string sendFile = "";         // 送信ﾌｧｲﾙ名
        string NCTokuteiNum = "";     // 入力情報特定番号
        
        try
        {
            //Common.c_PgName = GetPgName;
            //Common.c_PgID = GetPgID;
            //Common.MachineName = Strings.Left(Environment.MachineName, 12);

            //// 引数チェック
            ////if (Common.CmdLineChkSnd(CmdArgs, Common.c_PgName) == false)
            ////    return;
            //if (Common.GetIniSet() == false)
            //{
            //    Common.C_NcRecvHist.strMessage = "EDICOMMON.INI ファイルの読込みに失敗しました。[GetIniSet]";
            //    Common.sgOutputLog(Common.LOGKBN_ERR, Common.C_NcRecvHist.strMessage);
            //    return;
            //}
            //if (Common.fgConnectDB(Common.c_ConctSV.YPCS) == false)
            //{
            //    Common.C_NcRecvHist.strMessage = "DBオープンに失敗しました。[fgConnectDB]";
            //    Common.sgOutputLog(Common.LOGKBN_ERR, Common.C_NcRecvHist.strMessage);
            //    return;
            //}

            //if (Common.CmdLineChkRcvFolder(CmdArgs, ref c_FileName, Common.c_PgName) == false)
            //    return;


            //// 【共通処理】共通INIファイルよりデータを取得
            ////if (Common.GetIniSet() == false)
            ////{
            ////    Common.sgOutputLog(Common.LOGKBN_ERR, "[Main(GetIniSet)]EDICOMMON.INI ファイルの読込みに失敗しました。");
            ////    return;
            ////}

            //// DBオープン
            ////Common.fgConnectDB(Common.c_ConctSV.YPCS);

            //#region "Old"
            ////string opeCode = "";          // ｵﾍﾟﾚｰﾀ
            ////string reSndFileName = "";    // 再送信ﾌｧｲﾙ名

            ////// 送信ﾌｧｲﾙ名を取得する
            ////if (Common.ReadNcInstruct(ref opeCode, ref reSndFileName) == false)
            ////{
            ////    Common.sgOutputLog(Common.LOGKBN_ERR, "[Main(ReadNcInstruct)]指示情報テーブルの取得に失敗しました。" + Constants.vbCrLf);
            ////    return;
            ////}

            ////// 2012/09/05 Add ※処理開始前に指示情報テーブルの対象レコードを処理中に更新
            ////if (Common.UpdateInstructNow() == false)
            ////{
            ////    Common.sgOutputLog(Common.LOGKBN_ERR, "[Main(UpdateInstructNow)]指示情報テーブルの更新に失敗しました。" + Constants.vbCrLf);
            ////    return;
            ////}

            ////if (string.IsNullOrEmpty(reSndFileName.Trim()))
            ////{

            ////    // 送信ﾌｧｲﾙ名がない場合は新規送信とする。
            ////    Common.c_SndRec = Common.c_SndRecMode.Snd;

            ////    // 送信処理
            ////    SendProc(ref sendFile, ref NCTokuteiNum, ref CmpFlg);
            ////}
            ////else
            ////{

            ////    // 送信ﾌｧｲﾙ名がある場合は再送信とする。
            ////    Common.c_SndRec = Common.c_SndRecMode.ReSnd;

            ////    if (ReSendProc(opeCode, reSndFileName, ref sendFile, ref NCTokuteiNum))
            ////        CmpFlg = Common.C_PROCFLG_SHORISUMI;
            ////    else
            ////        CmpFlg = Common.C_PROCFLG_ERR;
            ////}
            //#endregion

            //SendProc(ref sendFile, ref NCTokuteiNum, ref CmpFlg);
        }
        catch (Exception ex)
        {

            // 処理結果をErrで更新する。
            CmpFlg = Common.C_PROCFLG_ERR;
            Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[Main(Catch)]送信処理に失敗しました。" + Constants.vbCrLf + ex.Message);
        }

        finally
        {

            // ④処理結果を更新する。nNcInstructのCmpFlgを更新
            //if (Common.UpdatenNcInstruct(CmpFlg, Common.gfGetFileName(sendFile), NCTokuteiNum) == false)
            //{
            //    CmpFlg = Common.C_PROCFLG_ERR;
            //    Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[Main(UpdateData)]処理結果の更新に失敗しました。" + Constants.vbCrLf);
            //}

            if ((CmpFlg ?? "") == Common.C_PROCFLG_SHORISUMI)
                Common.sgOutputLog(Common.LOGKBN_NRM, Common.c_PgName + "[Main]正常終了しました。" + Constants.vbCrLf);

            Common.fgCloseDB(0);
        }
    }

    /// <summary>
    /// 再送信処理
    /// </summary>
    /// <param name="OpeCode">ｵﾍﾟﾚｰﾀ</param>
    /// <param name="ReSendFileName">再送信元ﾌｧｲﾙ名</param>
    /// <param name="SendFileName">再送信ﾌｧｲﾙ名</param>
    /// <param name="NCTokuteiNum">入力情報特定番号</param>
    /// <returns></returns>
    private bool ReSendProc(string OpeCode, string ReSendFileName, ref string SendFileName, ref string NCTokuteiNum)
    {
        bool ReSendProcRet = default(bool);
        string sndFlg = "";   // 送信要否ﾌﾗｸﾞ
        string NaccsFileNameFullPath = "";    // NACCS送信用ﾌｧｲﾙﾌﾙﾊﾟｽ

        try
        {
            ReSendProcRet = false;

            // 初期化
            NCTokuteiNum = "";

            //// 使用者コード・識別番号・パスワードを取得する
            //// ☆☆☆ Modify 2018/10/29 Start M.Hayashi NACCS利用者ｺｰﾄﾞの切替対応
            //// If Not GetNacRiyouData(OpeCode, c_PgName, True) Then
            //if (!Common.GetNacRiyouData(OpeCode, Common.c_PgName, Common.GetCyFlg(Common.c_MngKey2.Trim())))
            //{
            //    // ☆☆☆ Modify 2018/10/29 End   M.Hayashi NACCS利用者ｺｰﾄﾞの切替対応
            //    Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[使用者コードの取得に失敗しました。");
            //    return ReSendProcRet;
            //}

            //string NCSndRcvBupFolder = "";    // 送受信ﾊﾞｯｸｱｯﾌﾟﾌｫﾙﾀﾞ

            //// NACCS送受信バックアップフォルダ名を取得する
            //if (!Common.GetNCRcvBupFolder(Common.c_SendRecv.Send, ref NCSndRcvBupFolder))
            //{
            //    Common.sgOutputLog(Common.LOGKBN_ERR, "NACCS送受信バックアップフォルダ名の取得に失敗しました。");
            //    return ReSendProcRet;
            //}

            //string readFileName = System.IO.Path.Combine(NCSndRcvBupFolder, ReSendFileName);

            //string[] strLineLists = null;

            //// 再送信ﾃﾞｰﾀを取得する
            //if (Common.ReadRcvFileRcvFolder(readFileName, ref strLineLists) == false)
            //{
            //    Common.sgOutputLog(Common.LOGKBN_ERR, "[再送信ﾌｧｲﾙの読み込みに失敗しました。");
            //    return ReSendProcRet;
            //}

            //string ncWkCd = "";       // 業務ｺｰﾄﾞ

            //// 業務ｺｰﾄﾞを取得する
            //Common.GetInputCommonItemFromLine(strLineLists[0], ref ncWkCd, ref strTextLength);

            //// NACCS送信要否を検索する
            //if (Common.SeaSndSwitch(OpeCode, ncWkCd, ref sndFlg, Common.c_PgName) == false)
            //    return ReSendProcRet;

            //// NACCS送受信管理を検索する
            //if (Common.SetSendFolder(OpeCode, sndFlg, Common.c_PgName) == false)
            //    return ReSendProcRet;

            //// 入力情報特定番号を発番する
            //NCTokuteiNum = Common.fgGetNCTokuteiNum(Common.c_PgID, Common.MachineName);
            //if (string.IsNullOrEmpty(NCTokuteiNum))
            //{
            //    Common.sgOutputLog(Common.LOGKBN_ERR, "入力情報特定番号の発番に失敗しました。");
            //    return ReSendProcRet;
            //}

            //string InputCommonItem = "";      // 入力共通項目
            //string IdxContinueInfo = string.Empty;
            //string PNCTokuteiNum = Strings.Mid(strLineLists[0], 254, 10);
            //if (ncWkCd =="IMI")
            //{
            //    NCTokuteiNum = PNCTokuteiNum;
            //    DataTable _dtData = null;
            //    DataSet dsData = null;
            //    StringBuilder sbSql = new StringBuilder();
            //    {
            //        var withBlock = sbSql;
            //        withBlock.Length = 0;
            //        withBlock.Append("SELECT IdxContinueInfo FROM nNcInstruct ");
            //        withBlock.Append(" WHERE SendFile = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(ReSendFileName)).Trim() + "'");
            //        withBlock.Append(" AND NCTokuteiNum = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(PNCTokuteiNum)).Trim() + "'");
            //    }
            //    // データ取得
            //    if ((int)Common.fgSelectSQL(ref dsData, sbSql.ToString(), "nNcInstruct") == (int)Common.c_DBRslt.Err)
            //    {
            //        // SQLエラーもしくはデータ存在しない場合はエラー
            //        Common.sgOutputLog(Common.LOGKBN_ERR, "nNcInstructにレコードが存在しない");
            //        Common.C_NcRecvHist.strCmpFlg = Common.NNCRCVHIST_CMPFLG_ERROR;
            //        Common.C_NcRecvHist.strMessage = "nNcInstructにレコードが存在しない";
            //        return false;
            //    }

            //    _dtData = dsData.Tables[0].Copy();
            //    IdxContinueInfo = Common.fgNullToStr(_dtData.Rows[0]["IdxContinueInfo"]).Trim();
            //    if (IdxContinueInfo != string.Empty)
            //    {
            //        InputCommonItem = IdxContinueInfo;
            //    }
            //    else
            //    {
            //        {
            //            var withBlock = sbSql;
            //            withBlock.Length = 0;
            //            withBlock.Append("select t.IdxContinueInfo as IdxContinueInfo from nNcInstruct n ");
            //            withBlock.Append("inner join TomIMIBL t on n.VslCode=t.VslCode and n.VoyCtrl=t.VoyCtrl and n.BLNo=t.BLNo ");
            //            withBlock.Append(" WHERE n.SendFile = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(ReSendFileName)).Trim() + "'");
            //            withBlock.Append(" AND n.NCTokuteiNum = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(PNCTokuteiNum)).Trim() + "'");
            //        }
            //        // データ取得
            //        if ((int)Common.fgSelectSQL(ref dsData, sbSql.ToString(), "nNcInstruct") == (int)Common.c_DBRslt.Err)
            //        {
            //            // SQLエラーもしくはデータ存在しない場合はエラー
            //            Common.sgOutputLog(Common.LOGKBN_ERR, "nNcInstructにレコードが存在しない");
            //            Common.C_NcRecvHist.strCmpFlg = Common.NNCRCVHIST_CMPFLG_ERROR;
            //            Common.C_NcRecvHist.strMessage = "nNcInstructにレコードが存在しない";
            //            return false;
            //        }

            //        _dtData = dsData.Tables[0].Copy();
            //        IdxContinueInfo = Common.fgNullToStr(_dtData.Rows[0]["IdxContinueInfo"]).Trim();
            //        InputCommonItem = IdxContinueInfo;
            //    }
            //}

            //// 入力共通項目を編集する
            //if (EditInputCommonItem(ncWkCd, NCTokuteiNum, ref InputCommonItem) == false)
            //{
            //    Common.sgOutputLog(Common.LOGKBN_ERR, "再送信ﾌｧｲﾙの読み込みに失敗しました。");
            //    return ReSendProcRet;
            //}

            //// 送信ﾌｧｲﾙ名を編集する
            //SendFileName = System.IO.Path.Combine(Common.C_PATH_SENDFOLDER, ReSendFileName);

            //using (System.IO.StreamWriter Writer = new System.IO.StreamWriter(SendFileName, false, Encoding.Default))
            //{

            //    // ファイルへの文字列出力処理
            //    {
            //        var withBlock = Writer;

            //        // 1)入力共通項目
            //        withBlock.WriteLine(InputCommonItem);
            //        var loopTo = strLineLists.Length - 1 - 1;

            //        // 2行目以降をすべて出力する(最終行は不要なので出力しない
            //        for (int i = 1; i <= loopTo; i++)
            //            withBlock.WriteLine(strLineLists[i]);

            //        Writer.Close();
            //    }
            //}

            //// 送信要否ﾌﾗｸﾞが送信のとき送信処理を行う
            //if ((sndFlg ?? "") == Common.C_NCSNDFLG_SOUSHIN)
            //{

            //    // GATIUSに送信する。
            //    if (Common.GatiusSendFile(ncWkCd, SendFileName, ref NaccsFileNameFullPath) == false)
            //        return ReSendProcRet;
            //}

            ReSendProcRet = true;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

            // 送信要否ﾌﾗｸﾞが送信のとき送信処理を行う
            //if ((sndFlg ?? "") == Common.C_NCSNDFLG_SOUSHIN)
            //{

            //    // ｼﾞｮﾌﾞの終了をNISMAILに通知する
            //    //using ToString() because Cannot Convert from object to string in c#
            //    Common.GatiusEndJob(Interaction.IIf(ReSendProcRet, Common.NMA_JOB_END_NORMAL, Common.NMA_JOB_END_ABNORMAL).ToString(), NaccsFileNameFullPath);

            //    // NACCS送信ﾌｧｲﾙを削除する
            //    if (System.IO.File.Exists(NaccsFileNameFullPath))
            //        System.IO.File.Delete(NaccsFileNameFullPath);
            //}

            //// 送信ﾌｧｲﾙを移動する
            //Common.sgNACCSFileToLog(SendFileName);

            //// 送信ﾌｧｲﾙをﾊﾞｯｸｱｯﾌﾟﾌｫﾙﾀﾞにｺﾋﾟｰする
            //Common.sgNACCSFileToBackup(Common.c_SendRecv.Send, SendFileName);
        }

        return ReSendProcRet;
    }
}

