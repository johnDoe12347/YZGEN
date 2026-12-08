using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.VisualBasic;


/// <summary>
/// ゲート搬出入実績_データ抽出処理(三井倉庫用)
/// </summary>
/// <remarks>2020/01/22 新規作成</remarks>

public class SendProcEYM3 : SendProcBaseDataMW
{
    /// <summary>手動抽出対象情報構造体</summary>
    protected ParamExt[] C_STR_ParamlExt;

    /// <summary>プログラム処理名</summary>
    protected override string GetPgName
    {
        get
        {
            return "[ゲート搬出入実績_データ抽出処理]";
        }
    }

    /// <summary>送信管理区分</summary>
    protected override string TrnsMngName
    {
        get
        {
            return "GTRD";
        }
    }

    /// <summary>プログラムID</summary>
    protected override string GetPgID
    {
        get
        {
            return "EYM3";
        }
    }
    /// <summary>SQL本文</summary>
    protected string C_ExeSql { get; set; } = string.Empty;
    /// <summary>搬出入区分ﾌﾟﾛﾊﾟﾃｨ</summary>
    protected string C_IoPorperty { get; set; } = string.Empty;
    /// <summary>出力判定(ﾍｯﾀﾞ)</summary>
    protected string C_PutHeader { get; set; } = string.Empty;
    /// <summary>出力判定(ﾌｯﾀ)</summary>
    protected string C_PutFooter { get; set; } = string.Empty;
    /// <summary>ﾃﾞｰﾀﾀｲﾌﾟ</summary>
    protected string C_EdiType { get; set; } = string.Empty;

    // 輸出入区分
    const string XIE_SYMBOL_I = "I";
    const string XIE_SYMBOL_X = "X";
    const string XIE_SYMBOL_S = "S";
    const string XIE_SYMBOL_E = "E";
    // 搬出入区分
    const string IO_SYMBOL_I = "I";
    const string IO_SYMBOL_O = "O";
    // 識別子
    const int C_SV_EDI = 0;
    // debug mode
    private bool _DEBUG_ = System.Convert.ToBoolean(Common.fgGetIni("EYM3", "DEBUG", ""));

    /// <summary>
    /// 初期処理
    /// 送信管理区分により実行対象機能であるか判定
    /// </summary>
    /// <param name="_SndAdmCls">送信管理区分</param>
    /// <returns></returns>
    /// <remarks></remarks>
    protected override bool SendProcessJudge(string _SndAdmCls)
    {
        bool ret = false;
        if (Equals(_SndAdmCls, this.TrnsMngName))
            ret = true;

        return ret;
    }

    /// <summary>
    /// 自動送信処理(抽出事前処理)
    /// </summary>
    /// <param name="_pe">送信要求情報</param>
    /// <param name="_EdiParam">EDI送信先情報(三井倉庫用)</param>
    /// 1.ｵﾍﾟﾚｰﾀ
    /// 2.送信ｽｹｼﾞｭｰﾙ区分
    /// 3.送信識別(R or D or A)
    /// 4.送信管理区分
    /// 5.船社ｺｰﾄﾞ
    /// <returns></returns>
    protected override bool SendAutoAdvancePrepare(ref ParamExt[] _pe, string[] _EdiParam)
    {
        
        DataSet dsData = null;
        bool SendAuto_Ret = default(bool);
        // EDI送信先情報(三井倉庫用)を保持
        C_STR_ParamlExt = new ParamExt[1];
        C_STR_ParamlExt[0].Operator = _EdiParam[0];
        C_STR_ParamlExt[0].SndSchdule = _EdiParam[1];
        C_STR_ParamlExt[0].ActiveTyp = _EdiParam[2];
        C_STR_ParamlExt[0].CntnrLine = _EdiParam[4];
        C_STR_ParamlExt[0].OutputSort = _EdiParam[5];
        _pe = C_STR_ParamlExt;

        // SQL生成(EDI送信要求情報を元にゲート搬出入データの該当有無を確認)
        C_ExeSql = string.Empty;
        C_ExeSql = GenerateMainSql(C_STR_ParamlExt[0], ExtPtnAdvance);
        // データ取得(正常処理チェック)
        Common.sgOutputLog(Common.LOGKBN_INFO, "[SendAutoAdvancePrepare] Start Exe");
        if ((int)Common.fgSelectSQL(ref dsData, C_ExeSql.ToString(), "chistory", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
        {
            // Failed to data acquisition
            Common.sgOutputLog(Common.LOGKBN_ERR, "[SendAutoAdvancePrepare] ｺﾝﾃﾅｱｸﾃｨﾋﾞﾃｨ取得に失敗。");
        }
        // データが存在する場合 When data exists
        if (dsData.Tables[0].Rows.Count != 0)
        {
            // 履歴ｴﾝﾃｨﾃｨ更新処理
            for (int ii = 0; ii < dsData.Tables[0].Rows.Count; ii++)
            {
                DataRow _dr = dsData.Tables[0].Rows[ii];
                // 対象となる履歴ｴﾝﾃｨﾃｨのｽﾃｰﾀｽを「処理中」に変更
                UpdateEDISendFlg(_dr, _pe[0], Common.C_PROCFLG_NOW);
            }
            SendAuto_Ret = true;
        }
        else
        {
            Common.sgOutputLog(Common.LOGKBN_INFO, "[SendAutoAdvancePrepare] 該当するｺﾝﾃﾅｱｸﾃｨﾋﾞﾃｨ存在なし。");
            SendAuto_Ret = false;
        }
        return SendAuto_Ret;
    }

    /// <summary>
    /// 手動送信処理(抽出事前処理)
    /// </summary>
    /// <param name="_pe">送信要求情報</param>
    /// <param name="_EdiParam">EDI送信先情報(三井倉庫用)</param>
    /// <returns></returns>
    protected override bool SendManualAdvancePrepare(ref ParamExt[] _pe, string[] _EdiParam)
    {
        string EdiFlg = string.Empty;
        bool SendManual_Ret = default(bool);
        DataSet dsData = null, dsDL = null;
        int Cnt = 0;

        // ゲート搬出入送信要求チェックし、要求有無を確認
        SendManual_Ret = GetDataGtRD(ref dsDL, _EdiParam);
        if (SendManual_Ret)
        {
            C_STR_ParamlExt = new ParamExt[dsDL.Tables[0].Rows.Count];
            foreach (DataRow GtRdDr in dsDL.Tables[0].Rows)
            {
                // ゲート搬出入送信要求を保持
                C_STR_ParamlExt[Cnt].SndSchdule = _EdiParam[1].ToString();
                C_STR_ParamlExt[Cnt].ActiveTyp = GtRdDr["RDTyp"].ToString();
                C_STR_ParamlExt[Cnt].CntnrLine = GtRdDr["CntnrLine"].ToString();
                C_STR_ParamlExt[Cnt].InsTime = ((DateTime)GtRdDr["InsertTime"]).ToString("yyyy/MM/dd HH:mm:ss.fff");
                C_STR_ParamlExt[Cnt].ActTimeFrom = ((DateTime)GtRdDr["ActTimeFrom"]).ToString("yyyy/MM/dd HH:mm:ss.fff");
                C_STR_ParamlExt[Cnt].ActTimeTo = ((DateTime)GtRdDr["ActTimeTo"]).ToString("yyyy/MM/dd HH:mm:ss.fff");
                C_STR_ParamlExt[Cnt].ResendFlg = GtRdDr["ResendFlg"].ToString();
                C_STR_ParamlExt[Cnt].Operator = GtRdDr["Operator"].ToString();
                C_STR_ParamlExt[Cnt].OutputSort = GtRdDr["OutputSort"].ToString();
                _pe = C_STR_ParamlExt;

                // SQL生成(ゲート搬出入EDI送信要求データを元に該当有無を確認)
                C_ExeSql = string.Empty;
                C_ExeSql = GenerateMainSql(C_STR_ParamlExt[Cnt], ExtPtnAdvance);
                // データ取得(正常処理チェック)
                Common.sgOutputLog(Common.LOGKBN_INFO, "[SendManualAdvancePrepare] Start Exe");
                if ((int)Common.fgSelectSQL(ref dsData, C_ExeSql.ToString(), "chistory", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
                {
                    // Failed to data acquisition
                    Common.sgOutputLog(Common.LOGKBN_ERR, "[SendManualAdvancePrepare] ｺﾝﾃﾅｱｸﾃｨﾋﾞﾃｨ取得に失敗。");
                }
                // データが存在する場合 When data exists
                if (dsData.Tables[0].Rows.Count != 0)
                {
                    // 対象となる履歴ｴﾝﾃｨﾃｨのｽﾃｰﾀｽを「処理中」に変更
                    for (int ii = 0; ii < dsData.Tables[0].Rows.Count; ii++)
                    {
                        DataRow _dr = dsData.Tables[0].Rows[ii];
                        // 履歴ｴﾝﾃｨﾃｨ更新処理(再送の場合、送信済ﾌﾗｸﾞを条件から外す)
                        if (string.IsNullOrEmpty(GtRdDr["ResendFlg"].ToString().Trim()))
                            EdiFlg = Common.C_PROCFLG_NOW;
                        else
                            EdiFlg = "R";

                        UpdateEDISendFlg(_dr, _pe[Cnt], EdiFlg);
                    }
                    SendManual_Ret = true;
                }
                else
                {
                    Common.sgOutputLog(Common.LOGKBN_INFO, "[SendManualAdvancePrepare] 該当するｺﾝﾃﾅｱｸﾃｨﾋﾞﾃｨ存在なし。");
                    //◇2020/05/14 Del 課題YPCS-19-026
                    //SendManual_Ret = UpdateDataGtRD(_pe, string.Empty);
                    //SendManual_Ret = false; // Del １件でも送信可能なレコードがあれば継続を指示するため
                }
                Cnt++;
            }
        }
        // 対象となるゲート搬出入送信要求ｴﾝﾃｨﾃｨのｽﾃｰﾀｽを「処理中」に変更
        if (SendManual_Ret) SendManual_Ret = UpdateDataGtRD(_pe, Common.C_PROCFLG_NOW);

        return SendManual_Ret;
    }

    /// <summary>
    /// ゲート搬出入送信要求抽出処理
    /// </summary>
    /// <param name="_ds">結果リスト</param>
    /// <param name="_param">EDI送信先情報(三井倉庫用)</param>
    /// <returns></returns>
    private bool GetDataGtRD(ref DataSet _ds, string[] _param)
    {
        bool GetData_Ret = default(bool);
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            GetData_Ret = false;
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append(" SELECT");
                withBlock.Append("  CG.InsertTime");
                withBlock.Append("  ,CG.CntnrLine");
                withBlock.Append("  ,CG.RDTyp");
                withBlock.Append("  ,CG.ResendFlg");
                withBlock.Append("  ,CG.ActTimeFrom");
                withBlock.Append("  ,CG.ActTimeTo");
                withBlock.Append("  ,EE.Operator");
                withBlock.Append("  ,EE.OutputSort");
                withBlock.Append(" FROM cGtRDEDISndReq AS CG");
                withBlock.Append(" LEFT JOIN eEdiSndMstMS AS EE");
                withBlock.Append(" ON CG.CntnrLine = EE.LineCode ");
                withBlock.Append("  AND EE.SndAdmCls = 'GTRD'");
                withBlock.Append("  AND EE.SndSchCls = 'M'");
                withBlock.Append(" WHERE Trim(CG.ProcStatus) = ''");
                withBlock.Append("  AND CG.CntnrLine = '"
                    + Common.fgReplaceSingleQuote(Common.fgNullToStr(_param[4]).Trim()) + "'");
                withBlock.Append(" ORDER BY CG.InsertTime");
            }

            // データ取得(正常処理チェック)
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "cGtRDEDISndReq", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetDataGtRD] cGtRDEDISndReqテーブルのデータ取得に失敗。");
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count != 0)
            {
                _ds = dsData;
                GetData_Ret = true;
            }
            else
            {
                Common.sgOutputLog(Common.LOGKBN_INFO, "[GetDataGtRD] 該当する送信要求なし。");
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetDataGtRDでエラーが発生しました] " + ex.Message);
        }
        return GetData_Ret;
    }

    /// <summary>
    /// データ抽出メイン
    /// 送信ファイル出力情報を取得します
    /// </summary>
    /// <param name="_PrmData">送信要求情報</param>
    /// <param name="_dataSet">結果レコード</param>
    /// <returns>
    /// E:エラー
    /// </returns>
    /// <remarks></remarks>
    protected override string GetMWSendData(ParamExt _PrmData, ref DataSet _dataSet)
    {
        string GetMWSend_Ret = default(string);
        DataSet dsData = new DataSet();
        string strReturn = "E";   // 戻り値格納用変数※初期値は"E"(エラー)

        try
        {
            GetMWSend_Ret = strReturn;

            // 抽出SQLの生成
            C_ExeSql = string.Empty;
            C_ExeSql = GenerateMainSql(_PrmData, ExtPtnMain);
            // データ取得(正常処理チェック)
            Common.sgOutputLog(Common.LOGKBN_INFO, "[GetMWSendData] Start Exe");
            if ((int)Common.fgSelectSQL(ref dsData, C_ExeSql, "MainExtraction", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetMWSendData] メインデータ取得に失敗。");
                // ｽﾃｰﾀｽ変更「エラー」
                StopProcess(_PrmData, Common.C_PROCFLG_ERR);
                return strReturn;
            }

            // データの存在確認
            if (dsData.Tables[0].Rows.Count == 0)
            {
                // データが存在しない場合、処理完了
                Common.sgOutputLog(Common.LOGKBN_INFO, Common.c_PgName + "[GetMWSendData]cHistoryに処理対象データが存在しません。"); //+ Constants.vbCrLf
                // 「処理済」として更新 ◇2020/05/08 Mod 課題YPCS-19-026
                C_STR_ParamlExt = new ParamExt[1];
                C_STR_ParamlExt[0].Operator = _PrmData.Operator;
                C_STR_ParamlExt[0].SndSchdule = _PrmData.SndSchdule;
                C_STR_ParamlExt[0].ActiveTyp = _PrmData.ActiveTyp;
                C_STR_ParamlExt[0].CntnrLine = _PrmData.CntnrLine;
                C_STR_ParamlExt[0].InsTime = _PrmData.InsTime;
                UpdateDataGtRD(C_STR_ParamlExt, Common.C_PROCFLG_SHORISUMI);
                return strReturn;
            }
            else
            {
                _dataSet = dsData;
                GetMWSend_Ret = string.Empty;
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetMWSendDataでエラーが発生しました] " + ex.Message);
            // ｽﾃｰﾀｽ変更「エラー」
            StopProcess(_PrmData, Common.C_PROCFLG_ERR);
            GetMWSend_Ret = strReturn;
        }
        return GetMWSend_Ret;
    }

    /// <summary>
    /// ゲート搬出入実績ファイル作成処理
    /// </summary>
    /// <param name="_pe">送信要求情報</param>
    /// <param name="_ds">抽出ﾃﾞｰﾀﾘｽﾄ</param>
    /// <param name="_SndSchCls">送信ｽｹｼﾞｭｰﾙ区分</param>
    /// <returns></returns>
    protected override bool FileCreateBase_MW(ParamExt _pe, DataSet _ds, string _SndSchCls)
    {
        bool FileCreateBaseRetMW = default(bool);
        StringBuilder sbSQL = new StringBuilder();
        System.IO.StreamWriter Writer = null;
        DataSet dsData = null;
        string SendFileName = string.Empty, TempFileName = string.Empty, SendFolder = string.Empty
            , DataPath = string.Empty, CtrlPath = string.Empty, ScacCd = string.Empty
            , FtpFileNm = string.Empty;
        string Hisory_Ret = Common.C_PROCFLG_ERR;
        try
        {
            // EDI送信先情報(三井倉庫用)テーブル
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append(" SELECT");
                withBlock.Append("  EDIDataType");
                withBlock.Append("  ,SCACCode");
                withBlock.Append("  ,SndFolder");
                withBlock.Append("  ,TerminalMS");
                withBlock.Append(" FROM eEdiSndMstMS ");
                withBlock.Append(" WHERE SndAdmCls = '"
                    + Common.fgReplaceSingleQuote(TrnsMngName) + "'");
                withBlock.Append(" AND SndSchCls = '"
                    + Common.fgReplaceSingleQuote(Common.fgNullToStr(_SndSchCls).Trim()) + "'");
                withBlock.Append(" AND Operator = '"
                    + Common.fgReplaceSingleQuote(Common.fgNullToStr(_pe.Operator).Trim()) + "'");
                withBlock.Append(" AND LineCode = '"
                    + Common.fgReplaceSingleQuote(Common.fgNullToStr(_pe.CntnrLine).Trim()) + "'");
            }

            // データ取得(正常処理チェック)
            Common.sgOutputLog(Common.LOGKBN_INFO, "[FileCreateBase_MW] Start Exe");
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "eEdiSndMstMS") == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[FileCreateBase_MW] eEdiSndMstMSテーブルのデータ取得に失敗。");
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count != 0)
            {
                for (int i = 0; i < dsData.Tables[0].Rows.Count; i++)
                {
                    Writer = default(System.IO.StreamWriter);
                    // ファイル名生成
                    {
                        DataRow _drFile = dsData.Tables[0].Rows[i];
                        ScacCd = _drFile["SCACCode"].ToString().Trim();
                        SendFolder = _drFile["SndFolder"].ToString().Trim();
                        C_EdiType = _drFile["EDIDataType"].ToString().Trim();
                        SendFileName = "S_"
                                + _drFile["TerminalMs"].ToString().Trim()
                                + "_"
                                + _drFile["SCACCode"].ToString().Trim()
                                + "_"
                                + _drFile["EDIDataType"].ToString().Trim()
                                + "_"
                                + DateTime.Now.ToString("yyyyMMddHHmmss")
                                ;
                    }
                    // ディレクトリチェック
                    Common.slMakeDir(SendFolder);

                    // tmpファイル名生成
                    TempFileName = string.Concat(SendFileName, ".tmp");

                    // データファイル名生成
                    SendFileName += ".snd";

                    CtrlPath = System.IO.Path.Combine(SendFolder, SendFileName);
                    Writer = new System.IO.StreamWriter(CtrlPath, false, Encoding.GetEncoding("Shift_JIS"));

                    // ----------------------------
                    // ゲート搬出入実績抽出
                    // ----------------------------
                    // ファイルへのデータ出力処理
                    if (FileWrite(_pe, _ds, ScacCd, ref Writer))
                        Hisory_Ret = Common.C_PROCFLG_SHORISUMI;

                    // FTP処理
                    string FtpPath = Common.fgGetIni("EYM3", "EYM3DIR", string.Empty);

                    //◇2023/04/07 暫定措置
                    // ファイルディレクトリ初期化 Outbound file cleaning ◇2022/10/31 Add
                    //FtpFileNm = SendFileName.Remove(SendFileName.Length - 4);
                    //base.FileCleanup(FtpFileNm, FtpPath, GetPgID);

                    // ファイルアップロード
                    bool FtpRet = default(bool);
                    if (base.SendFileFtp(CtrlPath, FtpPath, TempFileName))
                    {
                        //成功したなら拡張子を「tmp」から「snd」に変更する
                        FtpRet = base.RenameFileFtp(FtpPath, TempFileName, SendFileName);
                    }
                    else
                    {
                        FtpRet = false;
                    }

                    // FTP処理判定により更新方法変更
                    if (FtpRet)
                    {
                        // 履歴ｴﾝﾃｨﾃｨ更新
                        for (int ii = 0; ii < _ds.Tables[0].Rows.Count; ii++)
                        {
                            // 対象の履歴ｴﾝﾃｨﾃｨのｽﾃｰﾀｽをファイル出力処理結果にて設定
                            DataRow Line = _ds.Tables[0].Rows[ii];
                            FileCreateBaseRetMW = UpdateEDISendFlg(Line, _pe, Hisory_Ret);
                        }

                        // 手動送信の場合、ｹﾞｰﾄ搬出入EDI送信要求ｴﾝﾃｨﾃｨを更新
                        if (Equals(_SndSchCls, "M"))
                        {
                            C_STR_ParamlExt = new ParamExt[1];
                            C_STR_ParamlExt[0].Operator = _pe.Operator;
                            C_STR_ParamlExt[0].SndSchdule = _pe.SndSchdule;
                            C_STR_ParamlExt[0].ActiveTyp = _pe.ActiveTyp;
                            C_STR_ParamlExt[0].CntnrLine = _pe.CntnrLine;
                            C_STR_ParamlExt[0].InsTime = _pe.InsTime;
                            FileCreateBaseRetMW = UpdateDataGtRD(C_STR_ParamlExt, Hisory_Ret);
                        }
                    }
                    else
                    {
                        Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[SendFileFtp]ファイル転送が正常に終了しておりません。");
                        //◇2023/04/07 暫定措置
                        // FTP中エラーが発生した場合、実施前の状態に戻す ◇2022/10/31 Mod
                        // If an error occurs during FTP, return to the state before implementation
                        // ステータス設定「未処理
                        //StopProcess(_pe, string.Empty);
                        StopProcess(_pe, Common.C_PROCFLG_ERR);
                        // ファイルディレクトリ初期化 Outbound file cleaning
                        // base.FileCleanup(FtpFileNm, FtpPath, GetPgID);
                    }
                }
            }
            else
            {
                Common.sgOutputLog(Common.LOGKBN_ERR, "[FileCreateBase_MW] EDI送信先情報未登録のため中断しました。");
                // ｽﾃｰﾀｽ「エラー」
                StopProcess(_pe, Common.C_PROCFLG_ERR);
            }
        }
        catch (Exception ex)
        {
            if (Writer != null) Writer.Close();
            Common.sgOutputLog(Common.LOGKBN_ERR, "[FileCreateBase_MWでエラーが発生しました] " + ex.Message);
            // ｽﾃｰﾀｽ「エラー」
            StopProcess(_pe, Common.C_PROCFLG_ERR);
            // エラー時、ファイル削除
            if ((!string.IsNullOrEmpty(TempFileName)
                && !string.IsNullOrEmpty(SendFileName)))
            {
                File.Delete(TempFileName);
                File.Delete(SendFileName);
            }
        }
        return FileCreateBaseRetMW;
    }

    /// <summary>
    /// 履歴エンティティ更新処理（ステータス変更）
    /// </summary>
    /// <param name="_dr">対象レコード</param>
    /// <param name="_pe">送信要求情報</param>
    /// <param name="_EdiSndFlg">EDI送信ﾌﾗｸﾞ</param>
    /// <returns></returns>
    private bool UpdateEDISendFlg(DataRow _dr, ParamExt _pe,string _EdiSndFlg)
    {
        StringBuilder sql = new StringBuilder();
        StringBuilder sqlExe = new StringBuilder();
        bool UpdEDISendFlg_Ret = default(bool);
        try
        {
            // 履歴テーブル
            {
                var withBlock = sql;
                withBlock.Length = 0;
                withBlock.Append(" UPDATE cHistory SET ");
                withBlock.Append("      EDISendFlg = '").Append(_EdiSndFlg == "R" ? "0" : _EdiSndFlg).Append("' ");
                withBlock.Append("     ,UpdtTime = GETDATE() ");
                withBlock.Append("     ,UpdtPgCd = '").Append(Common.c_PgID).Append("' ");
                withBlock.Append("     ,UpdtTmnl = '").Append(Common.MachineName).Append("' ");
                withBlock.Append("     ,UpdtUsrId = '" + Common.C_UPDTUSERID + "' ");
                if (_dr != null)
                {
                    withBlock.Append(" WHERE Convert(varchar,ActTime,121) = '" + _dr["ACTTIME_D"].ToString() + "'");
                    withBlock.Append("  AND ActCode = '"
                        + Common.fgReplaceSingleQuote(_dr["ACTCODE"].ToString()).Trim() + "'");
                    withBlock.Append("  AND CntnrNo = '"
                        + Common.fgReplaceSingleQuote(_dr["CNTNRNO"].ToString()).Trim() + "'");
                    withBlock.Append("  AND CntnrLine = '"
                        + Common.fgReplaceSingleQuote(Common.fgNullToStr(_pe.CntnrLine)) + "'");

                    // 登録するﾌﾗｸﾞ値により条件変更
                    switch (_EdiSndFlg)
                    {
                        case "0":
                            withBlock.Append("  AND (trim(EDISendFlg) IS NULL OR trim(EDISendFlg) = '')");
                            break;
                        case "1":
                            withBlock.Append("  AND (EDISendFlg = '0')");
                            break;
                    }

                }
                else
                {
                    // エラー発生時
                    withBlock.Append("  WHERE (EDISendFlg = '0')");
                    withBlock.Append("  AND CntnrLine = '"
                        + Common.fgReplaceSingleQuote(Common.fgNullToStr(_pe.CntnrLine)) + "'");
                }

            }
            // データ更新(正常処理チェック)
            if (Common.fgExecSQLTrans(sql.ToString(), C_SV_EDI, _DEBUG_) == false)
            {
                // Error occurred while updating
                Common.sgOutputLog(Common.LOGKBN_ERR, "cHistoryテーブルの更新SQL生成失敗。ActTime[" + _dr["ACTTIME_D"] + "] and ActCode[" + _dr["ACTCODE"] + "] and CntnrNo[" + _dr["CNTNRNO"] + "]");
                UpdEDISendFlg_Ret = false;
            }
            UpdEDISendFlg_Ret = true;
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[UpdateEDISendFlgでエラーが発生しました] " + ex.Message);
            Common.fgRoleBackTrans(C_SV_EDI);
        }
        return UpdEDISendFlg_Ret;
    }

    /// <summary>
    /// ゲート搬出入送信要求エンティティ更新処理（ステータス変更）
    /// </summary>
    /// <param name="_pe">要求情報リスト</param>
    /// <param name="_StsKbn">ステータスコード</param>
    /// <returns></returns>
    private bool UpdateDataGtRD(ParamExt[] _pe, string _StsKbn)
    {
        bool UpdData_Ret = default(bool);
        StringBuilder sbSQL = new StringBuilder();
        try
        {
            // 抽出されたデータを元に更新処理
            for (int i = 0; i < _pe.Count(); i++)
            {
                // ゲート搬出入送信要求テーブル
                {
                    var withBlock = sbSQL;
                    withBlock.Length = 0;
                    withBlock.Append(" UPDATE cGtRDEDISndReq");
                    if (!string.IsNullOrEmpty(_StsKbn))
                        withBlock.Append(" SET ProcStatus = '" + Common.fgReplaceSingleQuote(_StsKbn) + "'");
                    else
                        withBlock.Append(" SET ProcStatus = ''");
                    withBlock.Append("    ,UpdtTime = GETDATE() ");
                    withBlock.Append("    ,UpdtPgCd = '").Append(GetPgID).Append("' ");
                    withBlock.Append("    ,UpdtTmnl = '").Append(Common.MachineName).Append("' ");
                    withBlock.Append("    ,UpdtUsrId = '").Append(GetPgID).Append("' ");
                    withBlock.Append(" WHERE CntnrLine = '"
                        + Common.fgReplaceSingleQuote(Common.fgNullToStr(_pe[i].CntnrLine).Trim()) + "'");
                    withBlock.Append(" AND RDTyp = '"
                        + Common.fgReplaceSingleQuote(Common.fgNullToStr(_pe[i].ActiveTyp).Trim()) + "'");
                    withBlock.Append(" AND InsertTime = '" + _pe[i].InsTime + "'");
                    // 渡される処理ｽﾃｰﾀｽにより、条件設定
                    switch (_StsKbn)
                    {
                        case "1":
                        case "":
                            withBlock.Append(" AND Trim(ProcStatus) = '0'");
                            break;
                        case "9":
                            break;
                        default:
                            withBlock.Append(" AND Trim(ProcStatus) Like ''");
                            break;
                    }
                }
                // データ更新(正常処理チェック)
                if (Common.fgExecSQLTrans(sbSQL.ToString(), C_SV_EDI, _DEBUG_) == false)
                {
                    // Error occurred while updating
                    Common.sgOutputLog(Common.LOGKBN_ERR, "cGtRDEDISndReqテーブルの更新SQL生成失敗。");
                    UpdData_Ret = false;
                    break;
                }
                UpdData_Ret = true;
            }

        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[UpdateDataGtRDでエラーが発生しました] " + ex.Message);
            Common.fgRoleBackTrans(C_SV_EDI);
        }
        return UpdData_Ret;
    }

    /// <summary>
    /// メインＳＱＬ生成
    /// SQLの組み立てを実施する
    /// </summary>
    /// <param name="_pe">EDI要求情報</param>
    /// <param name="ProcessCls">処理区分(1:事前抽出 2:ﾌｧｲﾙﾃﾞｰﾀ抽出)</param>
    /// <returns>生成したSQL</returns>
    private string GenerateMainSql(ParamExt _pe, string ProcessCls)
    {
        var strSQL = new StringBuilder();
        string SendFlg = string.Empty;
        {
            var withBlockMain = strSQL;
            withBlockMain.Length = 0;
            // 処理過程で取得項目を変更する
            if (Equals(ExtPtnAdvance, ProcessCls))
            {
                // 抽出事前処理
                {
                    withBlockMain.Append("  SELECT");
                    withBlockMain.Append("     Convert(varchar,CH.ActTime,121) AS ACTTIME_D");
                    withBlockMain.Append("   , ISNULL(CH.ActCode,'') AS ACTCODE");
                    withBlockMain.Append("   , ISNULL(CH.CntnrNo,'') AS CNTNRNO");
                }
            }
            else
            {
                // 本処理
                {
                    withBlockMain.Append("  SELECT");
                    withBlockMain.Append(SetColumnItem());
                }
            }

            withBlockMain.Append("  FROM cHistory AS CH");
            withBlockMain.Append("  LEFT JOIN cSchedule AS CS ON CH.VslCode = CS.VslCode");
            withBlockMain.Append("   AND CH.VoyCtrl = CS.VoyCtrl");
            withBlockMain.Append("  LEFT JOIN mVessel AS MV ON CS.VslCode = MV.VslCode");
            withBlockMain.Append("  LEFT JOIN mLine AS ML ON CH.CntnrLine = ML.LineCode");
            withBlockMain.Append("  LEFT JOIN cHistoryBL AS CHBL ON CH.ActTime = CHBL.ActTime");
            withBlockMain.Append("   AND CH.ActCode = CHBL.ActCode");
            withBlockMain.Append("   AND CH.BLNo = CHBL.BLNo");
            withBlockMain.Append("   AND CH.CntnrNo = CHBL.CntnrNo");
            withBlockMain.Append("   AND CH.Operator = CHBL.Operator");
            withBlockMain.Append("   AND CH.CntnrLine = CHBL.CntnrLine");
            withBlockMain.Append("  LEFT JOIN cBL AS CBL ON CH.VslCode = CBL.VslCode");
            withBlockMain.Append("   AND CH.VoyCtrl = CBL.VoyCtrl");
            withBlockMain.Append("   AND CH.BLNo = CBL.BLNo");
            withBlockMain.Append("   AND CH.Operator = CBL.Operator");
            withBlockMain.Append("   AND CH.CntnrLine = CBL.CntnrLine");
            withBlockMain.Append("  LEFT JOIN mRetPlace AS MRP ON CH.RetPlace = MRP.RetPlace");
            withBlockMain.Append("   AND MRP.Operator = CH.Operator");
            withBlockMain.Append("   AND MRP.LineCode = CH.CntnrLine");
            withBlockMain.Append("   AND MRP.CdDspOdr = ");
            withBlockMain.Append(" (SELECT MIN(MRP2.CdDspOdr) FROM mRetPlace AS MRP2");
            withBlockMain.Append("   WHERE MRP2.RetPlace = CH.RetPlace");
            withBlockMain.Append("   AND MRP2.LineCode = CH.CntnrLine");
            withBlockMain.Append("   AND MRP2.Operator = CH.Operator)");
            withBlockMain.Append("  LEFT JOIN cBLCntnr AS CBLC ON CH.CntnrNo = CBLC.CntnrNo");
            withBlockMain.Append("   AND CH.BLNo = CBLC.BLNo");
            withBlockMain.Append("   AND CH.VslCode = CBLC.VslCode");
            withBlockMain.Append("   AND CH.VoyCtrl = CBLC.VoyCtrl");
            withBlockMain.Append("  LEFT JOIN cInspection AS CIP ON CH.VslCode = CIP.VslCode");
            withBlockMain.Append("   AND CH.VoyCtrl = CIP.VoyCtrl");
            withBlockMain.Append("   AND CH.CntnrNo = CIP.CntnrNo");
            withBlockMain.Append("   AND CH.XIE = CIP.XIE");
            withBlockMain.Append("   AND CIP.DSeqNo = '1'");
            withBlockMain.Append("  LEFT JOIN mInspTyp AS MIP ON CIP.InspTyp = MIP.InspTyp");
            withBlockMain.Append("  LEFT JOIN cHistorySealNo AS CHS ON CH.ActTime = CHS.ActTime");
            withBlockMain.Append("   AND CH.ActCode = CHS.ActCode");
            withBlockMain.Append("   AND CH.CntnrNo = CHS.CntnrNo");
            withBlockMain.Append("   AND CHS.DSeqNo = '1'");
            withBlockMain.Append("  LEFT JOIN cHistoryBooking AS CHBK ON CHBK.VslCode = CH.VslCode");
            withBlockMain.Append("   AND CHBK.VoyCtrl = CH.VoyCtrl");
            withBlockMain.Append("   AND CHBK.BookNo = CH.BookNo");
            withBlockMain.Append("   AND CHBK.CntnrNo = CH.CntnrNo");
            withBlockMain.Append("   AND CHBK.ActCode = CH.ActCode");
            withBlockMain.Append("   AND CHBK.Operator = CH.Operator");
            withBlockMain.Append("   AND CHBK.CntnrLine = CH.CntnrLine");
            withBlockMain.Append("  LEFT JOIN cCntnrSpec AS CCSP ON CH.CntnrNo = CCSP.CntnrNo");
            withBlockMain.Append("  LEFT JOIN cCntnrStat AS CCST ON CH.CntnrNo = CCST.CntnrNo");
            withBlockMain.Append("   AND CH.AdminNo = CCST.AdminNo");
            withBlockMain.Append("  LEFT JOIN (SELECT VslCode,VoyCtrl,CntnrLine,EdiSendFlg FROM cCntnrLine");
            withBlockMain.Append("   GROUP BY VslCode,VoyCtrl,CntnrLine,EdiSendFlg) AS CCL");
            withBlockMain.Append("   ON CH.VslCode = CCL.VslCode");
            withBlockMain.Append("   AND CH.VoyCtrl = CCL.VoyCtrl");
            withBlockMain.Append("   AND CH.CntnrLine = CCL.CntnrLine");
            withBlockMain.Append("  LEFT JOIN mTerminal AS MT ON MT.Terminal = CH.Terminal");
            withBlockMain.Append("  LEFT JOIN eTerminalConvMS AS ETC");
            withBlockMain.Append("    ON ETC.LineCode = CH.CntnrLine");
            withBlockMain.Append("   AND ETC.Terminal = CH.Terminal");
            withBlockMain.Append("   AND ETC.EDITyp = 'G'");
            withBlockMain.Append("  LEFT JOIN ePortCode AS EP ON EP.LineCode = CH.CntnrLine");
            withBlockMain.Append("   AND EP.PortCode = MT.PortCode");
            withBlockMain.Append("  LEFT JOIN cLineVoyage AS CLV ON CLV.VslCode = CH.VslCode");
            withBlockMain.Append("   AND CLV.VoyCtrl = CH.VoyCtrl");
            withBlockMain.Append("   AND CLV.CoopLine = CH.CntnrLine");
            withBlockMain.Append("  LEFT JOIN eEdiVslCdMS AS EVC ON EVC.Terminal = CH.Terminal");
            withBlockMain.Append("   AND EVC.SCACCode = ML.SCACCode");
            withBlockMain.Append("   AND EVC.VslCode = CH.VslCode");
            withBlockMain.Append("  WHERE ML.Operator = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_pe.Operator).Trim()) + "'");
            withBlockMain.Append("   AND CH.CntnrLine = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_pe.CntnrLine).Trim()) + "'");
            withBlockMain.Append("   AND CH.CnclFlg <> '1'");
            withBlockMain.Append("   AND ((CCL.EDISendFlg = '1')");
            withBlockMain.Append("   OR (trim(CH.VslCode) IS NULL OR trim(CH.VslCode) = ''");
            withBlockMain.Append("   AND trim(CH.VoyCtrl) IS NULL OR trim(CH.VoyCtrl) = ''))");

            // 取扱船社"STM"について、ダミーフラグが設定されているものは除外対象とする ◇2022/09/07 Add 課題対応
            if (Equals(_pe.CntnrLine, "31VT")) {
                withBlockMain.Append("   AND (trim(CHBK.DmyFlg) IS NULL");
                withBlockMain.Append("   OR trim(CHBK.DmyFlg) = '')");
            }
            // 送信要求識別による抽出対象設定
            switch (_pe.ActiveTyp)
            {
                case "R":
                    withBlockMain.Append("   AND CH.ActCode IN('IFR','IRD','IRF','IRV','IRX','IRI')");
                    break;
                case "D":
                    withBlockMain.Append("   AND CH.ActCode IN('OFD','ORD','ORF','ORV','ORX','ORI','ORN')");
                    break;
                default:// 送信要求識別('A'(R and D))
                    withBlockMain.Append("   AND CH.ActCode IN('IFR','IRD','IRF','IRV','IRX','IRI','OFD','ORD','ORF','ORV','ORX','ORI','ORN')");
                    break;
            }

            // 抽出方法によりEDI送信済ﾌﾗｸﾞ条件設定を変更
            if (Equals("1", ProcessCls))
                // EDI未送信を対象とする
                SendFlg = "   AND (trim(CH.EDISendFlg) IS NULL OR trim(CH.EDISendFlg) = '')";

            else
                // 処理中を対象とする
                SendFlg = "   AND CH.EDISendFlg = '0'";

            // 送信ｽｹｼﾞｭｰﾙ区分及び再送ﾌﾗｸﾞで条件設定を変更
            switch (_pe.SndSchdule)
            {
                case "T":
                    withBlockMain.Append(SendFlg);
                    break;
                case "M":
                    if (!string.IsNullOrEmpty(_pe.ResendFlg.Trim()))
                    {
                        // ＜再送ﾌﾗｸﾞ設定時＞
                        // ｱｸﾃｨﾋﾞﾃｨ時間が設定されている場合
                        if (!string.IsNullOrEmpty(_pe.ActTimeFrom))
                            withBlockMain.Append("   AND CH.ActTime >= '" + _pe.ActTimeFrom + "'");
                        if (!string.IsNullOrEmpty(_pe.ActTimeTo))
                            withBlockMain.Append("   AND CH.ActTime < '" + _pe.ActTimeTo + "'");

                        // ｱｸﾃｨﾋﾞﾃｨ時間が未設定だった場合
                        if (string.IsNullOrEmpty(_pe.ActTimeFrom) && string.IsNullOrEmpty(_pe.ActTimeTo))
                            withBlockMain.Append("   AND CH.ActTime >= '"
                                + DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd 00:00:00.000") + "'");
                    }
                    else
                    {
                        // ＜再送ﾌﾗｸﾞ未設定時＞
                        // EDI送信済ﾌﾗｸﾞを条件に追加
                        withBlockMain.Append(SendFlg);
                        // ｱｸﾃｨﾋﾞﾃｨ時間が設定されている場合
                        if (!string.IsNullOrEmpty(_pe.ActTimeFrom))
                            withBlockMain.Append("   AND CH.ActTime >= '" + _pe.ActTimeFrom + "'");
                        if (!string.IsNullOrEmpty(_pe.ActTimeTo))
                            withBlockMain.Append("   AND CH.ActTime < '" + _pe.ActTimeTo + "'");
                    }
                    break;
            }

            // 出力順設定(ファイル作成時のみ)
            if (Equals("2", ProcessCls))
            {
                switch (_pe.OutputSort)
                {
                    case "1":
                        // 履歴.ｱｸﾃｨﾋﾞﾃｨ時間、履歴.ｺﾝﾃﾅ番号
                        withBlockMain.Append("  ORDER BY CH.ActTime, CH.CntnrNo");
                        break;
                    case "2":
                        // 履歴.ｱｸﾃｨﾋﾞﾃｨｺｰﾄﾞ（IO種別）、履歴.ｱｸﾃｨﾋﾞﾃｨ時間、履歴.ｺﾝﾃﾅ番号
                        withBlockMain.Append("  ORDER BY ISNULL(SUBSTRING(CH.ActCode,1,1), ''), CH.ActTime, CH.CntnrNo");
                        break;
                    case "3":
                        // 履歴.本船ｺｰﾄﾞ、履歴.ｱｸﾃｨﾋﾞﾃｨｺｰﾄﾞ（IO種別）、履歴.揚積識別、履歴.ｱｸﾃｨﾋﾞﾃｨ時間、履歴.ｺﾝﾃﾅ番号
                        withBlockMain.Append("  ORDER BY CH.VslCode, ISNULL(SUBSTRING(CH.ActCode,1,1), ''), CH.DLId, CH.ActTime, CH.CntnrNo");
                        break;
                    default:
                        // 履歴.ｱｸﾃｨﾋﾞﾃｨ時間、履歴.ｺﾝﾃﾅ番号
                        withBlockMain.Append("  ORDER BY CH.ActTime, CH.CntnrNo");
                        break;
                }
            }
        }
        return strSQL.ToString();
    }

    /// <summary>
    /// 危険品貨物情報取得
    /// 履歴危険品情報テーブルを参照しデータ取得
    /// </summary>
    /// <param name="dr">抽出レコード</param>
    /// <param name="_dataSet">返却結果レコード</param>
    /// <returns>
    /// E:エラー
    /// </returns>
    /// <remarks></remarks>
    private bool GetCHistoryDGInfo(DataRow dr, ref DataSet _dataSet)
    {
        bool GetDGInfo_Ret = default(bool);
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = new DataSet();
        try
        {
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append(" SELECT");
                withBlock.Append("   ISNULL(CH. ActCode,'') AS ACTCODE, ISNULL(CH.CntnrNo,'') AS CNTNRNO, ISNULL(CHDG.DSeqNo,'') AS SEQNO");
                withBlock.Append(" , ISNULL(CHDG.IMO,'') AS IMO, ISNULL(CHDG.UNNo,'') AS UNNO");
                withBlock.Append(" FROM cHistory AS CH");
                withBlock.Append(" LEFT JOIN CSCHEDULE AS CS ON CH.VslCode = CS.VslCode");
                withBlock.Append("  AND CH.VoyCtrl = CS.VoyCtrl");
                withBlock.Append(" LEFT JOIN CHISTORYDGINFO AS CHDG ON CH.ActCode = CHDG.ActCode");
                withBlock.Append("  AND CH.ActTime = CHDG.ActTime");
                withBlock.Append("  AND CH.CntnrNo = CHDG.CntnrNo");
                withBlock.Append(" LEFT JOIN MLINE AS ML ON CH.CntnrLine = ML.LineCode");
                withBlock.Append(" WHERE CH.Operator = '"
                    + Common.fgReplaceSingleQuote(dr["OPERATOR"].ToString()).Trim() + "'");
                withBlock.Append("  AND CH.ActCode = '"
                    + Common.fgReplaceSingleQuote(dr["ACTCODE"].ToString()).Trim() + "'");
                withBlock.Append("  AND CH.CntnrNo = '"
                    + Common.fgReplaceSingleQuote(dr["CNTNRNO"].ToString()).Trim() + "'");
                withBlock.Append("  AND CH.ActTime = '"
                    + Common.fgReplaceSingleQuote(dr["ACTTIME_D"].ToString()) + "'");
                withBlock.Append("  AND CH.EDISendFlg = '0'");
                withBlock.Append("  AND CH.RHO like '%H%'");
                withBlock.Append(" ORDER BY CHDG.DSeqNo");
            }

            // データ取得(正常処理チェック)
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "cHistoryDGInfo", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetCHistoryDGInfo] cHistoryDGInfoテーブルのデータ取得に失敗。");
                return GetDGInfo_Ret;
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count != 0)
            {
                _dataSet = dsData;
                GetDGInfo_Ret = true;
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetCHistoryDGInfoでエラーが発生しました] " + ex.Message);
        }
        return GetDGInfo_Ret;
    }

    /// <summary>
    /// 船社別取扱船社ｺｰﾄﾞ取得
    /// </summary>
    /// <param name="_CntnrOpe">ｺﾝﾃﾅｵﾍﾟﾚｰﾀ</param>
    /// <returns></returns>
    private string GetEline(string _CntnrOpe)
    {
        string GetEline_Ret = string.Empty;
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            if (String.IsNullOrEmpty(_CntnrOpe.Trim())) return GetEline_Ret;
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append(" SELECT");
                withBlock.Append("   ISNULL(BICSCAC,'') AS BICSCAC");
                withBlock.Append(" , MainCdFlg");
                withBlock.Append(" FROM eLine ");
                withBlock.Append(" WHERE LineCode = '"
                    + Common.fgReplaceSingleQuote(Common.fgNullToStr(_CntnrOpe).Trim()) + "'");
                withBlock.Append(" AND LineCodeS = 'S'");
                withBlock.Append(" ORDER BY MainCdFlg DESC, BICSCAC");
            }

            // データ取得(正常処理チェック)
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "eLine", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetEline] eLineテーブルのデータ取得に失敗。");
                return GetEline_Ret;
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count > 0)
            {
                // 単数件、複数件いずれも１レコード目
                DataRow row = dsData.Tables[0].Rows[0];
                GetEline_Ret = row["BICSCAC"].ToString();
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetElineでエラーが発生しました] " + ex.Message);
        }
        return GetEline_Ret;
    }

    /// <summary>
    /// ｻｲｽﾞﾀｲﾌﾟﾊｲﾄエンティティ取得
    /// </summary>
    /// <param name="_dr">レコード情報</param>
    /// <returns></returns>
    private string GetMSzTpHt(DataRow _dr)
    {
        string GetMSzTpHt_Ret = string.Empty;
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            // 船社ｺｰﾄﾞで該当がなければ共通ｺｰﾄﾞ（#####）で検索
            for (int i = 0; i < 2; i++)
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append(" SELECT");
                withBlock.Append("  ISNULL(ISOCode,'') AS ISOCode");
                withBlock.Append(" FROM mSzTpHt ");
                if (i == 0)
                    withBlock.Append(" WHERE LineCode = '"
                        + Common.fgReplaceSingleQuote(_dr["CNTNRLINE"].ToString().Trim()) + "'");
                else
                    withBlock.Append(" WHERE LineCode = '#####'");

                withBlock.Append(" AND CntnrSiz = '"
                    + Common.fgReplaceSingleQuote(_dr["CNTNRSIZ"].ToString()).Trim() + "'");
                withBlock.Append(" AND CntnrTyp = '"
                    + Common.fgReplaceSingleQuote(_dr["CNTNRTYP"].ToString()).Trim() + "'");
                withBlock.Append(" AND CntnrHgh = '"
                    + Common.fgReplaceSingleQuote(_dr["CNTNRHGH"].ToString()).Trim() + "'");

                // データ取得(正常処理チェック)
                if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "mSzTpHt", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
                {
                    // Failed to data acquisition
                    Common.sgOutputLog(Common.LOGKBN_ERR, "[GetMSzTpHt] mSzTpHtテーブルのデータ取得に失敗。");
                    break;
                }
                // データが存在する場合 When data exists
                if (dsData.Tables[0].Rows.Count != 0)
                {
                    GetMSzTpHt_Ret = dsData.Tables[0].Rows[0]["ISOCode"].ToString();
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetMSzTpHtでエラーが発生しました] " + ex.Message);
        }
        return GetMSzTpHt_Ret;
    }

    /// <summary>
    /// ｻｲｽﾞﾀｲﾌﾟﾊｲﾄ変換マスタ(三井倉庫用)エンティティ取得
    /// </summary>
    /// <param name="dr">レコード情報</param>
    /// <returns></returns>
    private string GetESzTpHtCodeMS(DataRow dr)
    {
        string GetESzTpHtCodeMS_Ret = string.Empty;
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            // 変換区分 = '5'、該当がなければ共通（ﾌﾞﾗﾝｸ）で検索
            for (int i = 0; i < 2; i++)
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append(" SELECT");
                withBlock.Append("  ISNULL(SzTpHtCd,'') AS SZTPHTCD");
                withBlock.Append(" FROM eSzTpHtCodeMS ");
                withBlock.Append(" WHERE LineCode = '"
                    + Common.fgReplaceSingleQuote(dr["CNTNRLINE"].ToString()).Trim() + "'");
                withBlock.Append("  AND CntnrSiz = '"
                    + Common.fgReplaceSingleQuote(dr["CNTNRSIZ"].ToString()).Trim() + "'");
                withBlock.Append("  AND CntnrTyp = '"
                    + Common.fgReplaceSingleQuote(dr["CNTNRTYP"].ToString()).Trim() + "'");
                withBlock.Append("  AND CntnrHgh = '"
                    + Common.fgReplaceSingleQuote(dr["CNTNRHGH"].ToString()).Trim() + "'");
                if (i == 0)
                    withBlock.Append("  AND EDICtKbn = '5'");
                else
                    withBlock.Append("  AND EDICtKbn = ''");

                withBlock.Append(" ORDER BY SzTpHtCd");

                // データ取得(正常処理チェック)
                if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "eSzTpHtCodeMS", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
                {
                    // Failed to data acquisition
                    Common.sgOutputLog(Common.LOGKBN_ERR, "[GetESzTpHtCodeMS] eSzTpHtCodeMSテーブルのデータ取得に失敗。");
                    break;
                }
                // データが存在する場合 When data exists
                if (dsData.Tables[0].Rows.Count != 0)
                {
                    GetESzTpHtCodeMS_Ret = dsData.Tables[0].Rows[0]["SZTPHTCD"].ToString();
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetESzTpHtCodeMSでエラーが発生しました] " + ex.Message);
        }
        return GetESzTpHtCodeMS_Ret;
    }

    /// <summary>
    /// 港ｺｰﾄﾞエンティティ取得
    /// 名称を取得する
    /// </summary>
    /// <param name="_StrCode">港ｺｰﾄﾞ</param>
    /// <returns>SCACｺｰﾄﾞ</returns>
    private string GetMPortCode(string _StrCode)
    {
        string GetMPortCode_Ret = string.Empty;
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            // ｺｰﾄﾞがなければ終了
            if (String.IsNullOrEmpty(_StrCode.Trim())) return GetMPortCode_Ret;
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append(" SELECT");
                withBlock.Append("  ISNULL(FullName,'') AS FULLNAME");
                withBlock.Append(" FROM mPortCode");
                withBlock.Append(" WHERE PortCode = '"
                    + Common.fgReplaceSingleQuote(_StrCode).Trim() + "'");
            }
            // データ取得(正常処理チェック)
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "mPortCode", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetMPortCode] mPortCodeテーブルのデータ取得に失敗。");
                return GetMPortCode_Ret;
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count != 0)
            {
                GetMPortCode_Ret = dsData.Tables[0].Rows[0]["FULLNAME"].ToString();
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetMPortCodeでエラーが発生しました] " + ex.Message);
        }
        return GetMPortCode_Ret;
    }

    /// <summary>
    /// 他ﾔｰﾄﾞ変換マスタ(三井倉庫用)エンティティ取得
    /// </summary>
    /// <param name="_dr">ﾃﾞｰﾀﾘｽﾄ</param>
    /// <param name="_Ocd">他ﾔｰﾄﾞ/ﾘｰｽ会社ｺｰﾄﾞ</param>
    /// <param name="_Len">指定桁</param>
    /// <returns>名称</returns>
    private string GetEOpeOtherCodeMS(DataRow _dr, string _Ocd, int _Len)
    {
        string GetEOpeOtherCodeMS_Ret = string.Empty;
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            // コードがなければ終了
            if (string.IsNullOrEmpty(_Ocd)) return GetEOpeOtherCodeMS_Ret;
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append(" SELECT");
                withBlock.Append("  ISNULL(OotherCd,'') AS OOTHERCD");
                withBlock.Append(" FROM eOpeOtherCodeMS");
                withBlock.Append(" WHERE Terminal = '"
                    + Common.fgReplaceSingleQuote(_dr["CHTERMINAL"].ToString()).Trim() + "'");
                withBlock.Append(" AND CntnrLine = '"
                    + Common.fgReplaceSingleQuote(_dr["CNTNRLINE"].ToString()).Trim() + "'");
                withBlock.Append(" AND OtherCd = '"
                    + Common.fgReplaceSingleQuote(_Ocd) + "'");
            }
            // データ取得(正常処理チェック)
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "eOpeOtherCodeMS", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetETerminalConvMS] eOpeOtherCodeMSテーブルのデータ取得に失敗。");
                return GetEOpeOtherCodeMS_Ret;
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count != 0)
            {
                // 指定桁数を超える場合は、切捨て
                if (dsData.Tables[0].Rows[0]["OOTHERCD"].ToString().Length > _Len)
                    GetEOpeOtherCodeMS_Ret = dsData.Tables[0].Rows[0]["OOTHERCD"].ToString().Substring(0, _Len);
                else
                    GetEOpeOtherCodeMS_Ret = dsData.Tables[0].Rows[0]["OOTHERCD"].ToString();
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetETerminalConvMSでエラーが発生しました] " + ex.Message);
        }
        return GetEOpeOtherCodeMS_Ret;
    }

    /// <summary>
    /// EDI用場所コード変換マスタ(三井倉庫用)エンティティ取得
    /// </summary>
    /// <param name="_dr">ﾃﾞｰﾀﾘｽﾄ</param>
    /// <param name="_PlaceCd">場所ｺｰﾄﾞ</param>
    /// <param name="_Len">指定桁</param>
    /// <returns>名称</returns>
    private string GetEPlaceCdConvMS(DataRow _dr, string _PlaceCd, int _Len)
    {
        string GetEPlaceCdConvMS_Ret = string.Empty;
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            // 場所ｺｰﾄﾞがなければ終了
            if (String.IsNullOrEmpty(_PlaceCd.Trim())) return GetEPlaceCdConvMS_Ret;
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append(" SELECT");
                withBlock.Append("  ISNULL(EPlaceCode,'') AS EPLACECODE");
                withBlock.Append(" FROM ePlaceCdConvMS");
                withBlock.Append(" WHERE LineCode = '"
                    + Common.fgReplaceSingleQuote(_dr["CNTNRLINE"].ToString()).Trim() + "'");
                withBlock.Append(" AND Terminal = '"
                    + Common.fgReplaceSingleQuote(_dr["CHTERMINAL"].ToString()).Trim() + "'");
                withBlock.Append(" AND PlaceCode = '"
                    + Common.fgReplaceSingleQuote(_PlaceCd.Trim()) + "'");
                withBlock.Append(" AND EDITyp = 'G'");
            }
            // データ取得(正常処理チェック)
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "ePlaceCdConvMS", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetEPlaceCdConvMS] ePlaceCdConvMSテーブルのデータ取得に失敗。");
                return GetEPlaceCdConvMS_Ret;
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count != 0)
            {
                // 指定桁数を超える場合、切捨て
                if (dsData.Tables[0].Rows[0]["EPLACECODE"].ToString().Length > _Len)
                    GetEPlaceCdConvMS_Ret = dsData.Tables[0].Rows[0]["EPLACECODE"].ToString().Substring(0, _Len);
                else
                    GetEPlaceCdConvMS_Ret = dsData.Tables[0].Rows[0]["EPLACECODE"].ToString();
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetEPlaceCdConvMSでエラーが発生しました] " + ex.Message);
        }
        return GetEPlaceCdConvMS_Ret;
    }

    /// <summary>
    /// ｺﾝﾃﾅｽﾃｰﾀｽ変換ﾏｽﾀエンティティ取得
    /// </summary>
    /// <param name="_Line">抽出レコード</param>
    /// <param name="_GtIO">搬出入区分</param>
    /// <param name="_MngStat">管理ｽﾃｰﾀｽ</param>
    /// <returns>bool</returns>
    private string GetMCntnrActStatusConv(DataRow _Line, string _GtIO, string _MngStat)
    {
        string GetStatusConv_Ret = string.Empty;
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            // 初めに船社コード、該当がなければ共通コードで検索
            for (int i = 0; i < 2; i++)
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append(" SELECT");
                withBlock.Append("  ISNULL(StatCd,'') AS STATCD");
                withBlock.Append(" FROM mCntnrActStatusConv");
                if (Equals(_GtIO, IO_SYMBOL_I))
                {
                    // 搬入の場合
                    withBlock.Append(" WHERE Xie = '"
                        + Common.fgReplaceSingleQuote(_Line["XIE"].ToString()).Trim() + "'");
                    withBlock.Append(" AND MngStat = '" + _MngStat + "'");
                    withBlock.Append(" AND RecDelTyp = '"
                        + Common.fgReplaceSingleQuote(_Line["RECDELTYP"].ToString()).Trim() + "'");
                    if (i == 0)
                        withBlock.Append(" AND CntnrLine = '"
                            + Common.fgReplaceSingleQuote(_Line["CNTNRLINE"].ToString()).Trim() + "'");
                    else
                        withBlock.Append(" AND CntnrLine = '###'");

                    withBlock.Append(" AND RecDelCls = 'R'");
                }
                else if (Equals(_GtIO, IO_SYMBOL_O))
                {
                    // 搬出の場合
                    withBlock.Append(" WHERE Xie = '"
                        + Common.fgReplaceSingleQuote(_Line["XIE"].ToString()).Trim() + "'");
                    withBlock.Append(" AND MngStat = '"
                        + Common.fgReplaceSingleQuote(_Line["MNGSTAT"].ToString()).Trim() + "'");
                    withBlock.Append(" AND RecDelTyp = '"
                        + Common.fgReplaceSingleQuote(_Line["RECDELTYP"].ToString()).Trim() + "'");
                    if (i == 0)
                        withBlock.Append(" AND CntnrLine = '"
                            + Common.fgReplaceSingleQuote(_Line["CNTNRLINE"].ToString()).Trim() + "'");
                    else
                        withBlock.Append(" AND CntnrLine = '###'");
                    withBlock.Append(" AND RecDelCls = 'D'");
                }
                // データ取得(正常処理チェック)
                if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "mCntnrActStatusConv", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
                {
                    // Failed to data acquisition
                    Common.sgOutputLog(Common.LOGKBN_ERR, "[GetMCntnrActStatusConv] mCntnrActStatusConvテーブルのデータ取得に失敗。");
                    break;
                }
                // データが存在する場合 When data exists
                if (dsData.Tables[0].Rows.Count != 0)
                {
                    GetStatusConv_Ret = dsData.Tables[0].Rows[0]["STATCD"].ToString().Trim();
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetMCntnrActStatusConvでエラーが発生しました] " + ex.Message);
        }
        return GetStatusConv_Ret;
    }

    /// <summary>
    /// ｻｰﾋﾞｽﾀｲﾌﾟ変換マスタ(三井倉庫用)エンティティ取得
    /// </summary>
    /// <param name="_Line">抽出レコード</param>
    /// <param name="_Srv">ｻｰﾋﾞｽﾀｲﾌﾟｺｰﾄﾞ</param>
    /// <returns>SCACｺｰﾄﾞ</returns>
    private string GetEOpeServiceMS(DataRow _Line, string _Srv)
    {
        string GetEOpeServiceMS_Ret = string.Empty;
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            // コードがなければ終了
            if(string.IsNullOrEmpty(_Srv)) return GetEOpeServiceMS_Ret;
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append(" SELECT");
                withBlock.Append("  ISNULL(OServiceCd,'') AS OSERVICECD");
                withBlock.Append(" FROM eOpeServiceMS");
                withBlock.Append(" WHERE CntnrLine = '"
                    + Common.fgReplaceSingleQuote(_Line["CNTNRLINE"].ToString()).Trim() + "'");
                withBlock.Append(" AND ServiceCd = '"
                    + Common.fgReplaceSingleQuote(_Srv) + "'");

            }
            // データ取得(正常処理チェック)
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "eOpeServiceMS", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetEOpeServiceMS] eOpeServiceMSテーブルのデータ取得に失敗。");
                return GetEOpeServiceMS_Ret;
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count != 0)
            {
                GetEOpeServiceMS_Ret = dsData.Tables[0].Rows[0]["OSERVICECD"].ToString();
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetEOpeServiceMSでエラーが発生しました] " + ex.Message);
        }
        return GetEOpeServiceMS_Ret;
    }

    /// <summary>
    /// ブレイクキー処理
    /// </summary>
    /// <param name="_dr">当該レコード</param>
    /// <param name="_vs">キー項目</param>
    /// <returns></returns>
    private void GetBreakKey(DataRow _dr, ref String[] _vs)
    {
        // ①ｺﾝﾃﾅｵﾍﾟﾚｰﾀ(船社別取扱船社ｺｰﾄﾞ参照)
        _vs[0] = GetEline(_dr["CNTNRLINE"].ToString());
        // ②搬入出区分
        _vs[1] = Strings.Space(1);
        if ((Strings.Left(_dr["ACTCODE"].ToString(), 1) ?? "") == IO_SYMBOL_I)
            // 「搬入」を設定
            _vs[1] = IO_SYMBOL_I;
        else if ((Strings.Left(_dr["ACTCODE"].ToString(), 1) ?? "") == IO_SYMBOL_O)
            // 「搬出」を設定
            _vs[1] = IO_SYMBOL_O;

        // ③ﾍﾞｰｽｽﾃｰﾀｽ
        _vs[2] = _dr["XIE"].ToString().Trim();
        if (Equals(_vs[1].ToString(), IO_SYMBOL_I))
        {
            // (搬入)CH.XIE「S」の場合は「X」をセット、それ以外はDB値をセット。
            if (Equals(_dr["XIE"].ToString().Trim(), XIE_SYMBOL_S))
                _vs[2] = XIE_SYMBOL_X;
        }
        else
        {
            // (搬出)CH.XIE「S」の場合は「I」をセット、それ以外はDB値をセット。
            if (Equals(_dr["XIE"].ToString().Trim(), XIE_SYMBOL_S))
                _vs[2] = XIE_SYMBOL_I;
        }
        // ④本船ｺｰﾄﾞ
        _vs[3] = _dr["VSLCODE"].ToString();
        // ⑤航海次数
        // CH.XIEが「X」の場合
        if (Equals(_vs[2].ToString(), XIE_SYMBOL_X))
            // 輸出Voyage短縮
            _vs[4] = _dr["EXVOYAGE"].ToString();
        else
            // 輸入Voyage短縮
            _vs[4] = _dr["IMVOYAGE"].ToString();
    }

    /// <summary>
    /// ヘッダ出力設定
    /// </summary>
    /// <param name="_Scac">SCAC</param>
    /// <param name="_IoCls">搬出入区分</param>
    /// <param name="_Prep">ﾌﾞﾚｲｸｷｰ</param>
    /// <param name="_Cnt">件数</param>
    /// <param name="bSet">ｺﾝﾃﾅ№設定有無</param>
    /// <returns></returns>
    private bool WriteHdrRec(string _Scac, string _IoCls, string _Prep, int _Cnt, ref bool bSet)
    {
        bool WriteHdrRec_Ret = default(bool);
        bSet = default(bool);
        // SCACｺｰﾄﾞにより出力方法を変更
        switch (_Scac)
        {
            case "CHNJ":
                // 前回の搬出入区分を比較し同様であればヘッダ出力しない
                if (Equals(_IoCls, C_IoPorperty))
                    WriteHdrRec_Ret = false;
                else
                    WriteHdrRec_Ret = true;

                C_IoPorperty = _IoCls;
                break;
            case "HJSC":
            case "SENU":
            case "12PD":
                // １ヘッダのみ
                WriteHdrRec_Ret = false;
                break;
            case "OOLU":
            case "YMLU":
                // 明細毎に出力
                WriteHdrRec_Ret = true;
                bSet = true;
                break;
            default:
                // 前回とのブレイクキー比較、同一の場合出力しない
                if (Equals(_Prep, C_PutHeader))
                    WriteHdrRec_Ret = false;
                else
                    WriteHdrRec_Ret = true;

                C_PutHeader = _Prep;
                break;
        }
        // 出力開始時は判定せず出力
        if (_Cnt == 0)
        {
            C_IoPorperty = _IoCls;
            C_PutHeader = _Prep;
            WriteHdrRec_Ret = true;
        }
        return WriteHdrRec_Ret;
    }

    /// <summary>
    /// 出力データ編集処理
    /// </summary>
    /// <param name="_pe">送信要求情報</param>
    /// <param name="ds">抽出ﾃﾞｰﾀﾘｽﾄ</param>
    /// <param name="_Scac">SCAC</param>
    /// <param name="_Writer">書込みｵﾌﾞｼﾞｪｸﾄ</param>
    /// <returns></returns>
    /// <remarks>IYV(ﾔｰﾄﾞ内ﾊﾞﾝﾆﾝｸﾞ),ODV(ﾔｰﾄﾞ内ﾃﾞﾊﾞﾝﾆﾝｸﾞ)
    /// ,MCN(コンテナ番号訂正)ﾃﾞｰﾀは取得対象外（処理対象外）</remarks>
    private bool FileWrite(ParamExt _pe, DataSet ds, string _Scac, ref System.IO.StreamWriter _Writer)
    {
        StringBuilder sbRecord = new StringBuilder();
        StringBuilder StrBuf = null;
        DataSet dsDgInfo = null;
        DataRow DrNext = null;
        bool FileWrite_Ret = default(bool);
        bool RunRet = default(bool), WriteRet = default(bool), SetNoRet = default(bool);
        string[] strHeader = null, strDetail = null, strHeadBrk = null, strDetailBrk = null;
        string XIECls = string.Empty, ActCd = string.Empty, ServiceCd = string.Empty
            ,TmpService = string.Empty;
        int RepCount = 0, FinalCnt = 0;

        string[] ArrXie = null, ArrAct = new string[] { "IYV", "ODV" };
        var lstXie = new List<string>();
        var lstAct = new List<string>();
        DateTime ActDate;
        lstAct.AddRange(ArrAct);
        try
        {
            // ファイルへの文字列出力処理
            FinalCnt = (ds.Tables[0].Rows.Count -1);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                DataRow DrWrite = ds.Tables[0].Rows[i];
                // ﾊﾞﾝﾆﾝｸﾞ・ﾃﾞﾊﾞﾝﾆﾝｸﾞ時の出力方針を設定
                // ※"IYV", "ODV"の場合は1データで2レコード作成
                if (lstAct.Contains(DrWrite["ACTCODE"].ToString()))
                    RepCount = 2;
                else
                    RepCount = 1;

                DateTime dt = DateTime.Now;
                for (int iStep = 0; iStep < RepCount; iStep++)
                {
                    var withBlock = _Writer;
                    strHeader = new string[15];
                    strDetail = new string[114];

                    // ----------------------
                    // ヘッダレコード部
                    // ----------------------

                    // 輸出入区分を取得（判定値として使用）
                    XIECls = DrWrite["XIE"].ToString().Trim();
                    // ｱｸﾃｨﾋﾞﾃｨｺｰﾄﾞを取得（判定値として使用）
                    ActCd = DrWrite["ACTCODE"].ToString().Trim();

                    // ﾊﾞﾝ・ﾃﾞﾊﾞﾝ抽出時、出力設定制限
                    RunRet = false;
                    if (Equals(ActCd, "ODV"))
                    {
                        // 搬入の場合、１回目の時に設定
                        if (iStep == 0) RunRet = true;
                    }
                    else if (Equals(ActCd, "IYV"))
                    {
                        // 搬出の場合、２回目の時に設定
                        if (iStep == 1) RunRet = true;
                    }
                    else
                        // ﾊﾞﾝ・ﾃﾞﾊﾞﾝ以外は全て出力対象
                        RunRet = true;

                    // ﾚｺｰﾄﾞID
                    strHeader[0] = "HDR";
                    // ﾃﾞｰﾀ種別
                    strHeader[1] = C_EdiType;
                    // ﾀｰﾐﾅﾙｺｰﾄﾞ
                    strHeader[2] = SpacePad("ROKKO", 5);
                    // ﾎﾟｰﾄｺｰﾄﾞ(自港)
                    strHeader[3] = SpacePad("JPUKB", 7);

                    // 搬入出区分
                    strHeader[4] = Strings.Space(1);
                    if ((Strings.Left(DrWrite["ACTCODE"].ToString(), 1) ?? "") == IO_SYMBOL_I)
                        // 「搬入」を設定
                        strHeader[4] = IO_SYMBOL_I;
                    else if ((Strings.Left(DrWrite["ACTCODE"].ToString(), 1) ?? "") == IO_SYMBOL_O)
                        // 「搬出」を設定
                        strHeader[4] = IO_SYMBOL_O;

                    // ｱｸﾃｨﾋﾞﾃｨｺｰﾄﾞで処理分岐(ﾊﾞﾝﾆﾝｸﾞ・ﾃﾞﾊﾞﾝﾆﾝｸﾞ作業との比較)
                    if (!lstAct.Contains(ActCd))
                    {
                        // ﾍﾞｰｽｽﾃｰﾀｽ
                        strHeader[5] = XIECls;
                        if (Equals(strHeader[4], IO_SYMBOL_I))
                        {
                            // (搬入)CH.XIE「S」の場合は「X」をセット、それ以外はDB値をセット。
                            if (Equals(XIECls.ToString(), XIE_SYMBOL_S))
                                strHeader[5] = XIE_SYMBOL_X;
                        }
                        else
                        {
                            // (搬出)CH.XIE「S」の場合は「I」をセット、それ以外はDB値をセット。
                            if (Equals(XIECls.ToString(), XIE_SYMBOL_S))
                                strHeader[5] = XIE_SYMBOL_I;
                        }
                    }
                    else
                        // ﾊﾞﾝ・ﾃﾞﾊﾞﾝ作業出力時
                        strHeader[5] = XIECls;

                    // ﾃﾞｰﾀ取消区分(赤黒区分)
                    strHeader[6] = Strings.Space(1);
                    // 本船ｺｰﾄﾞ
                    strHeader[7] = SpacePad(DrWrite["VSLCODE"].ToString(), 9);
                    // 本船名
                    strHeader[8] = SpacePad(DrWrite["FULLNAME"].ToString(), 35);
                    // 航海次数
                    ArrXie = new string[] { XIE_SYMBOL_I, XIE_SYMBOL_S, XIE_SYMBOL_E };
                    lstXie.Clear();
                    lstXie.AddRange(ArrXie);
                    // CH.XIEが「I」、「S」、「E」の場合
                    if (lstXie.Contains(XIECls))
                        // 輸入Voyage短縮
                        strHeader[9] = SpacePad(DrWrite["IMVOYAGE"].ToString(), 10);
                    else
                        // 輸出Voyage短縮
                        strHeader[9] = SpacePad(DrWrite["EXVOYAGE"].ToString(), 10);

                    // ｺｰﾘﾝｸﾞｼｰｹﾝｽ
                    strHeader[10] = "0";
                    // ｺｰﾙｻｲﾝ
                    strHeader[11] = SpacePad(DrWrite["CALLSIGN"].ToString(), 9);
                    // ｺﾝﾃﾅｵﾍﾟﾚｰﾀ(船社別取扱船社ｺｰﾄﾞ参照)
                    strHeader[12] = SpacePad(GetEline(DrWrite["CNTNRLINE"].ToString()), 10);

                    // -----------------
                    // ヘッダ出力判定
                    // -----------------
                    StrBuf = new StringBuilder();
                    strHeadBrk = new string[5];
                    GetBreakKey(DrWrite, ref strHeadBrk);
                    foreach (string strBrk in strHeadBrk) StrBuf.Append(strBrk);
                    // １レコードの場合、判定しない
                    if (ds.Tables[0].Rows.Count == 1)
                    {
                        // ヘッダ設定
                        SetNoRet = true;
                        WriteRet = true;
                    }
                    else
                    {
                        WriteRet = WriteHdrRec(_Scac, strHeader[4], StrBuf.ToString(), i, ref SetNoRet);
                    }

                    // ｺﾝﾃﾅNo.
                    if (SetNoRet)
                        strHeader[13] = SpacePad(DrWrite["CNTNRNO"].ToString(), 12);
                    else
                        strHeader[13] = Strings.Space(12);
                    // ﾃﾞｰﾀ作成日時
                    strHeader[14] = dt.ToString("yyyyMMddHHmmss");

                    // ヘッダ情報書込み(ヘッダ出力が必要な場合のみ)
                    int iCnt = 0;
                    if (WriteRet)
                    {
                        sbRecord.Length = 0;
                        foreach (string strVal in strHeader)
                        {
                            sbRecord.Append(strVal);
                            // Common.sgOutputLog(Common.LOGKBN_INFO, "[" + iCnt + "] [" + strVal + "]");
                            iCnt++;
                        }
                        withBlock.WriteLine(sbRecord.ToString());
                        strHeader = null;
                    }                    

                    // ----------------------
                    // 明細レコード部
                    // ----------------------

                    // ﾚｺｰﾄﾞID
                    strDetail[0] = "FL1";
                    // ﾀｰﾐﾅﾙｺｰﾄﾞ
                    strDetail[1] = SpacePad("ROKKO", 5);
                    // ｺﾝﾃﾅ№
                    strDetail[2] = SpacePad(DrWrite["CNTNRNO"].ToString(), 17);
                    // 搬入出日時
                    if (lstAct.Contains(ActCd))
                    {
                        // ﾊﾞﾝ・ﾃﾞﾊﾞﾝ作業出力時
                        if (RunRet)
                        {
                            ActDate = DateTime.Parse(DrWrite["ACTTIME_D"].ToString());
                            strDetail[3] = SpacePad(ActDate.AddMinutes(1).ToString("yyyyMMddHHmmss"), 35);
                        }
                        else
                            strDetail[3] = SpacePad(DrWrite["ACTTIME"].ToString(), 35);
                    }
                    else
                        strDetail[3] = SpacePad(DrWrite["ACTTIME"].ToString(), 35);

                    // 船社ﾀｰﾐﾅﾙｺｰﾄﾞ
                    strDetail[4] = SpacePad(DrWrite["ETERMINALCD"].ToString(), 25);
                    // ﾎﾟｰﾄｺｰﾄﾞ(自港)
                    strDetail[5] = SpacePad("JPUKB", 25);

                    // 搬入出区分
                    if ((Strings.Left(DrWrite["ACTCODE"].ToString(), 1) ?? "") == IO_SYMBOL_I
                        || (DrWrite["ACTCODE"].ToString() == "MCN"))
                        // 「搬入」を設定
                        strDetail[6] = IO_SYMBOL_I;

                    else if ((Strings.Left(DrWrite["ACTCODE"].ToString(), 1) ?? "") == IO_SYMBOL_O)
                        // 「搬出」を設定
                        strDetail[6] = IO_SYMBOL_O;

                    // ﾍﾞｰｽｽﾃｰﾀｽ
                    // ｱｸﾃｨﾋﾞﾃｨｺｰﾄﾞで処理分岐(ﾊﾞﾝﾆﾝｸﾞ・ﾃﾞﾊﾞﾝﾆﾝｸﾞ作業との比較)
                    if (!lstAct.Contains(ActCd))
                    {
                        // ﾍﾞｰｽｽﾃｰﾀｽ
                        strDetail[7] = XIECls;
                        if (Equals(strDetail[6], IO_SYMBOL_I))
                        {
                            // (搬入)CH.XIE「S」の場合は「X」をセット、それ以外はDB値をセット。
                            if (Equals(XIECls.ToString(), XIE_SYMBOL_S))
                                strDetail[7] = XIE_SYMBOL_X;
                        }
                        else
                        {
                            // (搬出)CH.XIE「S」の場合は「I」をセット、それ以外はDB値をセット。
                            if (Equals(XIECls.ToString(), XIE_SYMBOL_S))
                                strDetail[7] = XIE_SYMBOL_I;
                        }
                    }
                    else
                        // ﾊﾞﾝ・ﾃﾞﾊﾞﾝ作業出力時
                        strDetail[7] = XIECls;

                    // ｺﾝﾃﾅｽﾃｰﾀｽ(ｺﾝﾃﾅｽﾃｰﾀｽ変換マスタ参照)
                    string strMngStat = string.Empty;
                    if (Equals(strDetail[6], IO_SYMBOL_I))
                    {
                        // (搬入時)
                        // １．履歴.ｱｸﾃｨﾋﾞﾃｨ時間(CH.ACTTIME) <> 履歴.ｱｸﾃｨﾋﾞﾃｨ時間(CH.ADMINSTTIME) の場合は「1」
                        // ２．履歴.ｱｸﾃｨﾋﾞﾃｨ時間(CH.ACTTIME) = 履歴.ｱｸﾃｨﾋﾞﾃｨ時間(CH.ADMINSTTIME) の場合は「0」
                        if (DrWrite["ACTTIME_D"] == DrWrite["ADMINSTTIME_D"])
                            strMngStat = "0";
                        else
                            strMngStat = "1";
                    }
                    // ｺﾝﾃﾅｽﾃｰﾀｽ(ｺﾝﾃﾅｽﾃｰﾀｽ変換マスタ参照)
                    // 船社コードで該当がなければ共通ｺｰﾄﾞにて参照を実施
                    strDetail[8] = SpacePad(GetMCntnrActStatusConv(DrWrite, strDetail[6], strMngStat), 6);
                    // 所有者
                    strDetail[9] = Strings.Space(7);
                    // ｺﾝﾃﾅｵﾍﾟﾚｰﾀ(船社別取扱船社ｺｰﾄﾞ参照)
                    strDetail[10] = SpacePad(GetEline(DrWrite["CNTNRLINE"].ToString()), 10);
                    // 船社SZ/TP/HT(ｻｲｽﾞﾀｲﾌﾟﾊｲﾄ変換マスタ(三井倉庫用) 参照)
                    strDetail[11] = SpacePad(GetESzTpHtCodeMS(DrWrite), 8);
                    // ｻｲｽﾞ
                    strDetail[12] = SpacePad(DrWrite["CNTNRSIZ"].ToString(), 2);
                    // ﾀｲﾌﾟ
                    strDetail[13] = SpacePad(DrWrite["CNTNRTYP"].ToString(), 6);
                    // 高さ
                    strDetail[14] = SpacePad(DrWrite["CNTNRHGH"].ToString(), 5);
                    // ｺﾝﾃﾅISOｺｰﾄﾞ(ｻｲｽﾞﾀｲﾌﾟﾊｲﾄ参照)
                    strDetail[15] = SpacePad(GetMSzTpHt(DrWrite), 4);

                    // 船社ﾔｰﾄﾞｺｰﾄﾞ(EDI用場所ｺｰﾄﾞ変換マスタ(三井倉庫用)参照)
                    string strYard = string.Empty;
                    if (Equals(strDetail[6], IO_SYMBOL_I))
                        if (!string.IsNullOrEmpty(DrWrite["CHRCVPLACE"].ToString()))
                            strYard = DrWrite["CHRCVPLACE"].ToString();
                        else
                            strYard = DrWrite["CHTERMINAL"].ToString();
                    else
                        if (!string.IsNullOrEmpty(DrWrite["CHDLVPLACE"].ToString()))
                            strYard = DrWrite["CHDLVPLACE"].ToString();
                        else
                            strYard = DrWrite["CHTERMINAL"].ToString();
                    strDetail[16] = SpacePad(GetEPlaceCdConvMS(DrWrite, strYard, 6), 6);
                    // 本船ｵﾍﾟﾚｰﾀ
                    strDetail[17] = SpacePad(DrWrite["CALLSIGN"].ToString(), 5);
                    // 本船ｺｰﾄﾞ
                    if(!string.IsNullOrEmpty(DrWrite["EVSLCODE"].ToString()))
                        strDetail[18] = SpacePad(DrWrite["EVSLCODE"].ToString(), 9);
                    else
                        strDetail[18] = SpacePad(DrWrite["VSLCODE"].ToString(), 9);
                    // 本船名
                    strDetail[19] = SpacePad(DrWrite["FULLNAME"].ToString(), 35);
                    // 航海次数
                    if (Equals(strDetail[6], IO_SYMBOL_I))
                    {
                        // (搬入時)
                        switch (XIECls)
                        {
                            case "I":
                            case "S":
                                // 輸入Voyage短縮
                                strDetail[20] = SpacePad(DrWrite["IMVOYAGE"].ToString(), 17);
                                break;
                            case "X":
                                // 輸出Voyage短縮
                                strDetail[20] = SpacePad(DrWrite["EXVOYAGE"].ToString(), 17);
                                break;
                            default:
                                strDetail[20] = Strings.Space(17);
                                break;
                        }
                    }
                    else if (Equals(strDetail[6], IO_SYMBOL_O))
                    {
                        // (搬出時)
                        switch (XIECls)
                        {
                            // 輸入Voyage短縮
                            case "I":
                                strDetail[20] = SpacePad(DrWrite["IMVOYAGE"].ToString(), 17);
                                break;
                            // 輸出Voyage短縮
                            case "X":
                            case "S":
                                strDetail[20] = SpacePad(DrWrite["EXVOYAGE"].ToString(), 17);
                                break;
                            default:
                                strDetail[20] = Strings.Space(17);
                                break;
                        }
                    }
                    // ｺｰﾘﾝｸﾞｼｰｹﾝｽ
                    strDetail[21] = "0";
                    // ｺｰﾙｻｲﾝ
                    strDetail[22] = SpacePad(DrWrite["CALLSIGN"].ToString(), 9);
                    // ﾄﾗﾝｼｯﾌﾟ港
                    strDetail[23] = Strings.Space(7);
                    // ﾄﾗﾝｼｯﾌﾟ第2本船ｺｰﾄﾞ
                    strDetail[24] = Strings.Space(5);
                    // ﾄﾗﾝｼｯﾌﾟ第2本船名
                    strDetail[25] = Strings.Space(35);
                    // ﾄﾗﾝｼｯﾌﾟ第2航海次数
                    strDetail[26] = Strings.Space(7);
                    // ﾄﾗﾝｼｯﾌﾟ第2ｺｰﾘﾝｸﾞｼｰｹﾝｽ
                    strDetail[27] = "0";
                    // ﾄﾗﾝｼｯﾌﾟ第2ｺｰﾙｻｲﾝ
                    strDetail[28] = Strings.Space(9);
                    // ﾄﾗﾝｼｯﾌﾟ区分
                    strDetail[29] = Strings.Space(2);
                    // 荷受地コード、荷受地
                    // 積港コード、積港
                    // 揚港コード、揚港
                    // 荷渡地コード、荷渡地
                    // ※港コードマスタ参照
                    if (Equals(strDetail[6], IO_SYMBOL_I))
                    {
                        // (搬入時)
                        switch (XIECls)
                        {
                            case "I":
                                strDetail[30] = SpacePad(DrWrite["CHBLPOR"].ToString(), 7);
                                strDetail[31] = Strings.Space(70);
                                strDetail[32] = SpacePad(DrWrite["CHBLLPORTCD"].ToString(), 7);
                                strDetail[33] = Strings.Space(35);
                                strDetail[34] = SpacePad(DrWrite["CHBLPOD"].ToString(), 7);
                                strDetail[35] = Strings.Space(35);
                                strDetail[36] = SpacePad(DrWrite["CHBLFDEST"].ToString(), 7);
                                strDetail[37] = Strings.Space(70);
                                break;
                            case "X":
                            case "S":
                                strDetail[30] = SpacePad(DrWrite["CHBKPOR"].ToString(), 7);
                                strDetail[31] = Strings.Space(70);
                                strDetail[32] = SpacePad(DrWrite["CHBKLPORTCD"].ToString(), 7);
                                strDetail[33] = Strings.Space(35);
                                strDetail[34] = SpacePad(DrWrite["CHBKPOD"].ToString(), 7);
                                strDetail[35] = Strings.Space(35);
                                strDetail[36] = SpacePad(DrWrite["CHBKFDEST"].ToString(), 7);
                                strDetail[37] = Strings.Space(70);
                                break;
                            case "E":
                                strDetail[30] = SpacePad(DrWrite["CHBLPOR"].ToString(), 7);
                                strDetail[31] = Strings.Space(70);
                                strDetail[32] = SpacePad(DrWrite["CHBLLPORTCD"].ToString(), 7);
                                strDetail[33] = Strings.Space(35);
                                strDetail[34] = SpacePad(DrWrite["CHBLPOD"].ToString(), 7);
                                strDetail[35] = Strings.Space(35);
                                strDetail[36] = SpacePad(DrWrite["CHBLFDEST"].ToString(), 7);
                                strDetail[37] = Strings.Space(70);
                                break;
                        }
                    }
                    else if (Equals(strDetail[6], IO_SYMBOL_O))
                    {
                        // (搬出時)
                        switch (XIECls)
                        {
                            case "I":
                            case "S":
                                strDetail[30] = SpacePad(DrWrite["CHBLPOR"].ToString(), 7);
                                strDetail[31] = Strings.Space(70);
                                strDetail[32] = SpacePad(DrWrite["CHBLLPORTCD"].ToString(), 7);
                                strDetail[33] = Strings.Space(35);
                                strDetail[34] = SpacePad(DrWrite["CHBLPOD"].ToString(), 7);
                                strDetail[35] = Strings.Space(35);
                                strDetail[36] = SpacePad(DrWrite["CHBLFDEST"].ToString(), 7);
                                strDetail[37] = Strings.Space(70);
                                break;
                            case "X":
                                strDetail[30] = SpacePad(DrWrite["CHBKPOR"].ToString(), 7);
                                strDetail[31] = Strings.Space(70);
                                strDetail[32] = SpacePad(DrWrite["CHBKLPORTCD"].ToString(), 7);
                                strDetail[33] = Strings.Space(35);
                                strDetail[34] = SpacePad(DrWrite["CHBKPOD"].ToString(), 7);
                                strDetail[35] = Strings.Space(35);
                                strDetail[36] = SpacePad(DrWrite["CHBKFDEST"].ToString(), 7);
                                strDetail[37] = Strings.Space(70);
                                break;
                            case "E":
                                strDetail[30] = SpacePad(DrWrite["CHBKPOR"].ToString(), 7);
                                strDetail[31] = Strings.Space(70);
                                strDetail[32] = SpacePad(DrWrite["CHBKLPORTCD"].ToString(), 7);
                                strDetail[33] = Strings.Space(35);
                                strDetail[34] = SpacePad(DrWrite["CHBKPOD"].ToString(), 7);
                                strDetail[35] = Strings.Space(35);
                                strDetail[36] = SpacePad(DrWrite["CHBKFDEST"].ToString(), 7);
                                strDetail[37] = Strings.Space(70);
                                break;
                        }
                    }
                    // 搬入ﾔｰﾄﾞ（固定値？）
                    //string strUnload = "";
                    //if (Equals(strDetail[6], IO_SYMBOL_I))
                    //    strUnload = DrWrite["RECPLACE"].ToString();
                    //else
                    //    strUnload = DrWrite["RCVPLACE"].ToString();
                    //strDetail[38] = SpacePad(GetEPlaceCdConvMS(DrWrite, strUnload, 5), 5);
                    strDetail[38] = SpacePad(Common.fgGetIni("EYM", "PlaceCode", string.Empty), 5);

                    // 他ﾔｰﾄﾞ(他ﾔｰﾄﾞ変換マスタ(三井倉庫用)参照)
                    // CH.XIEが「I」の場合はCH.RETPLACE「E」の場合はCHBK.RCVPLACEをセット
                    // その他はブランク
                    strDetail[39] = Strings.Space(6);
                    // (搬出時)
                    if (Equals(strDetail[6], IO_SYMBOL_O))
                    {
                        string strOther = string.Empty;
                        switch (XIECls)
                        {
                            case "I":
                                strOther = SpacePad(DrWrite["RETPLACE"].ToString(), 6);
                                break;
                            case "E":
                                strOther = SpacePad(DrWrite["RCVPLACE"].ToString(), 6);
                                break;
                        }
                        strDetail[39] = SpacePad(GetEOpeOtherCodeMS(DrWrite, strOther, 6), 6);
                    }

                    // 返却ステータス
                    strDetail[40] = Strings.Space(1);
                    // 返却予定地(CH.XIEが「I」の場合。搬出時のみ、搬入時はブランク)
                    // 他ﾔｰﾄﾞ変換マスタを参照、該当がなければEDI用場所コード変換マスタ(三井倉庫用)
                    // を参照、その他はブランク
                    strDetail[41] = Strings.Space(6);
                    // (搬出時)
                    if (Equals(strDetail[6], IO_SYMBOL_O))
                    {
                        string tmpRtn = string.Empty;
                        if (Equals(XIECls, XIE_SYMBOL_I))
                            tmpRtn = GetEOpeOtherCodeMS(DrWrite, DrWrite["RCVPLACE"].ToString(), 6);
                            if (string.IsNullOrEmpty(tmpRtn))
                            tmpRtn = GetEPlaceCdConvMS(DrWrite, DrWrite["RCVPLACE"].ToString(), 6);

                        strDetail[41] = SpacePad(tmpRtn, 6);
                    }

                    // 航路
                    strDetail[42] = SpacePad(DrWrite["DROUTECODE"].ToString(), 13);
                    // 積み込み位置
                    strDetail[43] = Strings.Space(7);
                    // ﾀﾞﾒｰｼﾞ･ｻｳﾝﾄﾞ区分
                    strDetail[44] = SpacePad(DrWrite["SNDDMGFLG"].ToString(), 1);
                    // ﾀﾞﾒｰｼﾞ･ｻｳﾝﾄﾞﾘﾏｰｸ
                    strDetail[45] = Strings.Space(70);
                    // ﾀﾞﾒｰｼﾞ発生日(Max.3)
                    strDetail[46] = Strings.Space(8);
                    // ﾀﾞｲﾚｸﾄﾘｰｽIN/OUT区分
                    strDetail[47] = Strings.Space(1);
                    // 実空区分
                    strDetail[48] = SpacePad(DrWrite["FULLEMPTY"].ToString(), 1);
                    // 揚港側ｻｰﾋﾞｽﾀｲﾌﾟ
                    // 輸出入区分が「I」の場合はCHBL.PODCONDを使用。
                    // PODCONDが「51」の場合は「F」、「52」の場合は「L」、「53」の場合は「D」とする。その他はブランク
                    TmpService = string.Empty;
                    if (Equals(XIECls, XIE_SYMBOL_I))
                    {
                        ServiceCd = string.Empty;
                        switch (DrWrite["PODCOND"].ToString())
                        {
                            case "51":
                                ServiceCd = "F";
                                break;
                            case "52":
                                ServiceCd = "L";
                                break;
                            case "53":
                                ServiceCd = "D";
                                break;
                        }
                        // ｻｰﾋﾞｽﾀｲﾌﾟ変換マスタ参照
                        if (!string.IsNullOrEmpty(ServiceCd))
                        {
                            TmpService = GetEOpeServiceMS(DrWrite, ServiceCd);
                            if (!string.IsNullOrEmpty(TmpService))
                                strDetail[49] = SpacePad(TmpService, 10);
                            else
                                strDetail[49] = SpacePad(ServiceCd, 10);
                        }
                        else
                            strDetail[49] = Strings.Space(10);
                    }
                    else
                        strDetail[49] = Strings.Space(10);

                    // 積港側ｻｰﾋﾞｽﾀｲﾌﾟ
                    // 輸出入区分が「X」「E」の場合はCHBK.PORCONDを使用。
                    // PORCONDが「51」の場合は「F」、「52」の場合は「L」、「53」の場合は「D」とする。その他はブランク
                    ArrXie = new string[] { XIE_SYMBOL_X, XIE_SYMBOL_E };
                    lstXie.Clear();
                    lstXie.AddRange(ArrXie);
                    if (lstXie.Contains(XIECls))
                    {
                         ServiceCd = string.Empty;
                         switch (DrWrite["PORCOND"].ToString())
                         {
                            case "51":
                                ServiceCd = "F";
                                break;
                            case "52":
                                ServiceCd = "L";
                                break;
                            case "53":
                                ServiceCd = "D";
                                break;
                         }
                        // ｻｰﾋﾞｽﾀｲﾌﾟ変換マスタ参照
                        if (!string.IsNullOrEmpty(ServiceCd))
                        {
                            TmpService = GetEOpeServiceMS(DrWrite, ServiceCd);
                            if (!string.IsNullOrEmpty(TmpService))
                                strDetail[50] = SpacePad(TmpService, 10);
                            else
                                strDetail[50] = SpacePad(ServiceCd, 10);
                        }
                        else
                            strDetail[50] = Strings.Space(10);
                    }
                    else
                        strDetail[50] = Strings.Space(10);

                    // SOCﾌﾗｸﾞ
                    strDetail[51] = SpacePad(DrWrite["SOC"].ToString(), 1);

                    // 植検区分
                    if (Equals(DrWrite["YPINSPTYP"].ToString().Trim(), "PQ"))
                        strDetail[52] = "1";
                    else
                        strDetail[52] = Strings.Space(1);

                    // マル関
                    strDetail[53] = SpacePad(DrWrite["MARUKAN"].ToString(), 1);
                    // B/L番号
                    strDetail[54] = Strings.Space(35);
                    bool bBlSetFlg = false;
                    if (Equals(strDetail[6], IO_SYMBOL_I))
                    {
                        // (搬入時) CH.XIEが「I」、「E」の時
                        switch (XIECls)
                        {
                            case "I":
                            case "E":
                                bBlSetFlg = true;
                                break;
                        }
                    }
                    else if (Equals(strDetail[6], IO_SYMBOL_O))
                    {
                        // (搬出時) CH.XIEが「I」、「S」の時
                        switch (XIECls)
                        {
                            case "I":
                            case "S":
                                bBlSetFlg = true;
                                break;
                        }
                    }
                    // 上記条件に合致した場合、以下の処理を実施
                    if (bBlSetFlg)
                    {
                        // CHBL.ORGBLNOが存在⇒設定。存在しない⇒ブランクの場合はCH.BLNO。
                        if (!string.IsNullOrEmpty(DrWrite["CHBLORGBLNO"].ToString().Trim()))
                            strDetail[54] = SpacePad(DrWrite["CHBLORGBLNO"].ToString(), 35);
                        else
                            strDetail[54] = SpacePad(DrWrite["CHBLNO"].ToString(), 35);
                        // ML.BLSCACCUTFLG='1'で、かつセットしようとするBL番号の頭４桁がSCACCODEに一致する場合は、
                        // 頭４桁を取った値
                        if (Equals(DrWrite["BLSCACCUTFLG"].ToString(), "1")
                            && Equals(strDetail[54].Substring(0, 4), DrWrite["MLSCAC"].ToString().Trim()))

                            strDetail[54] = SpacePad(strDetail[54].Substring(4), 35);
                    }

                    // Booking番号
                    strDetail[55] = Strings.Space(20);
                    if (Equals(strDetail[6], IO_SYMBOL_I))
                    {
                        // (搬入時) CH.XIEが「X」、「S」の時、CH.BOOKNO。ブランクの場合はCH.BLNO。
                        // 但し、CH.BOOKNOについてはダミーBookingフラグにチェックが入っている場合、BookingNoをセットしない。
                        switch (XIECls)
                        {
                            case "X":
                            case "S":
                                if (!string.IsNullOrEmpty(DrWrite["CHBOOKNO"].ToString().Trim()))
                                    if (!String.IsNullOrEmpty(DrWrite["CHBKDMYFLG"].ToString().Trim()))
                                        strDetail[55] = Strings.Space(20);
                                    else
                                        strDetail[55] = SpacePad(DrWrite["CHBOOKNO"].ToString(), 20);
                                else
                                    strDetail[55] = SpacePad(DrWrite["CHBLNO"].ToString(), 20);

                                break;
                        }
                    }
                    else if (Equals(strDetail[6], IO_SYMBOL_O))
                    {
                        // (搬出時) CH.XIEが「X」、「E」の時、CH.BOOKNO。ブランクの場合はCH.BLNO。
                        // 但し、CH.BOOKNOについてはダミーBookingフラグにチェックが入っている場合、BookingNoをセットしない。
                        switch (XIECls)
                        {
                            case "X":
                            case "E":
                                if (!string.IsNullOrEmpty(DrWrite["CHBOOKNO"].ToString().Trim()))
                                    if (!String.IsNullOrEmpty(DrWrite["CHBKDMYFLG"].ToString().Trim()))
                                        strDetail[55] = Strings.Space(20);
                                    else
                                        strDetail[55] = SpacePad(DrWrite["CHBOOKNO"].ToString(), 20);
                                else
                                    strDetail[55] = SpacePad(DrWrite["CHBLNO"].ToString(), 20);

                                break;
                        }
                    }
                    // Booking Allocation No
                    strDetail[56] = Strings.Space(5);
                    // 海貨業者ｺｰﾄﾞ
                    strDetail[57] = Strings.Space(13);
                    // 海貨業者
                    strDetail[58] = Strings.Space(36);
                    // 荷主ｺｰﾄﾞ
                    strDetail[59] = Strings.Space(13);
                    // 荷主
                    strDetail[60] = Strings.Space(36);
                    // 荷受人ｺｰﾄﾞ
                    strDetail[61] = Strings.Space(13);
                    // 荷受人
                    strDetail[62] = Strings.Space(36);
                    // 品名
                    strDetail[63] = Strings.Space(35);
                    // 運送業者ｺｰﾄﾞ
                    strDetail[64] = Strings.Space(4);
                    // 運送業者名称
                    strDetail[65] = Strings.Space(20);
                    // Shipment No. (LEM No.)
                    if (Equals(XIECls, XIE_SYMBOL_E) && !string.IsNullOrEmpty(DrWrite["EDONO"].ToString().Trim()))
                        strDetail[66] = SpacePad(DrWrite["EDONO"].ToString(), 20);
                    else if (Equals(XIECls, XIE_SYMBOL_X) && Equals(DrWrite["DMYFLG"].ToString(), "1"))
                        strDetail[66] = SpacePad(DrWrite["CHBKBOOKNO"].ToString(), 20);
                    else
                        strDetail[66] = Strings.Space(20);

                    // ｼｰﾙ番号
                    if (RunRet)
                        strDetail[67] = SpacePad(DrWrite["SEALNO"].ToString(), 16);
                    else
                        strDetail[67] = Strings.Space(16);

                    // 貨物個数
                    strDetail[68] = SpaceNumPad("0", 8);
                    // 個数荷姿
                    strDetail[69] = Strings.Space(35);
                    // 重量(Gross)
                    if (RunRet)
                        strDetail[70] = string.Concat(SpaceNumPad(DrWrite["CNTNRGW"].ToString(), 6), ".000");
                    else
                        strDetail[70] = SpacePad(DrWrite["CNTNRTARE"].ToString(), 10);

                    // 重量(Gross)単位
                    if (!string.IsNullOrEmpty(strDetail[70].ToString().Trim()))
                        strDetail[71] = SpacePad("KG", 3);
                    else
                        strDetail[71] = Strings.Space(3);

                    // 重量(Tare)
                    if (Equals(XIECls, XIE_SYMBOL_E))
                    {
                        strDetail[72] = string.Concat(SpaceNumPad(DrWrite["CNTNRTARE"].ToString(), 5), ".00");
                        // 重量(Tare)単位
                        strDetail[73] = SpacePad("KG", 3);
                    }
                    else
                    {
                        strDetail[72] = SpacePad("00000.00", 8);
                        // 重量(Tare)単位
                        strDetail[73] = Strings.Space(3);
                    }
                    // 貨物容積
                    strDetail[74] = SpacePad("00000000000000.000", 18);
                    // 容積単位
                    strDetail[75] = Strings.Space(3);
                    // IMDG(1～6) UNDG(1～6) 
                    strDetail[76] = Strings.Space(5);
                    strDetail[77] = Strings.Space(5);
                    strDetail[78] = Strings.Space(5);
                    strDetail[79] = Strings.Space(5);
                    strDetail[80] = Strings.Space(5);
                    strDetail[81] = Strings.Space(5);
                    strDetail[82] = Strings.Space(4);
                    strDetail[83] = Strings.Space(4);
                    strDetail[84] = Strings.Space(4);
                    strDetail[85] = Strings.Space(4);
                    strDetail[86] = Strings.Space(4);
                    strDetail[87] = Strings.Space(4);
                    if (RunRet)
                    {
                        // IMDG(1～6) UNDG(1～6) 履歴危険品情報ｴﾝﾃｨﾃｨより取得。
                        if (GetCHistoryDGInfo(DrWrite, ref dsDgInfo))
                        {
                            foreach (DataRow _drDgInfo in dsDgInfo.Tables[0].Rows)
                            {
                                // ﾃﾞｰﾀ順次番号にて設定箇所を指定
                                switch (int.Parse(_drDgInfo["SEQNO"].ToString()))
                                {
                                    case 1:
                                        // IMDG(1)
                                        strDetail[76] = SpacePad(_drDgInfo["IMO"].ToString(), 5);
                                        // UNDG(1)
                                        strDetail[82] = SpacePad(_drDgInfo["UNNO"].ToString(), 4);
                                        break;
                                    case 2:
                                        // IMDG(2)
                                        strDetail[77] = SpacePad(_drDgInfo["IMO"].ToString(), 5);
                                        // UNDG(2)
                                        strDetail[83] = SpacePad(_drDgInfo["UNNO"].ToString(), 4);
                                        break;
                                    case 3:
                                        // IMDG(3)
                                        strDetail[78] = SpacePad(_drDgInfo["IMO"].ToString(), 5);
                                        // UNDG(3)
                                        strDetail[84] = SpacePad(_drDgInfo["UNNO"].ToString(), 4);
                                        break;
                                    case 4:
                                        // IMDG(4)
                                        strDetail[79] = SpacePad(_drDgInfo["IMO"].ToString(), 5);
                                        // UNDG(4)
                                        strDetail[85] = SpacePad(_drDgInfo["UNNO"].ToString(), 4);
                                        break;
                                    case 5:
                                        // IMDG(5)
                                        strDetail[80] = SpacePad(_drDgInfo["IMO"].ToString(), 5);
                                        // UNDG(5)
                                        strDetail[86] = SpacePad(_drDgInfo["UNNO"].ToString(), 4);
                                        break;
                                    case 6:
                                        // IMDG(6)
                                        strDetail[81] = SpacePad(_drDgInfo["IMO"].ToString(), 5);
                                        // UNDG(6)
                                        strDetail[87] = SpacePad(_drDgInfo["UNNO"].ToString(), 4);
                                        break;
                                }
                            }
                        }
                    }
                    if (RunRet)
                        // 換気開閉度
                        strDetail[88] = SpacePad(DrWrite["VENTMODE"].ToString(), 3);
                    else
                        strDetail[88] = Strings.Space(3);
                    // Over(F)
                    strDetail[89] = SpaceNumPad(DrWrite["OVLENGF"].ToString(), 4);
                    // Over(B)
                    strDetail[90] = SpaceNumPad(DrWrite["OVLENGA"].ToString(), 4);
                    // Over(R)
                    strDetail[91] = SpaceNumPad(DrWrite["OVWIDTHR"].ToString(), 4);
                    // Over(L)
                    strDetail[92] = SpaceNumPad(DrWrite["OVWIDTHL"].ToString(), 4);
                    // Over(H)
                    strDetail[93] = SpaceNumPad(DrWrite["OVHEIGHT"].ToString(), 4);
                    // Over単位
                    strDetail[94] = SpacePad("CM", 3);
                    // 温度
                    strDetail[95] = SpacePad(DrWrite["SETTEMP"].ToString(), 7);

                    // 発火点
                    strDetail[96] = Strings.Space(6);
                    // ﾘﾏｰｸ
                    strDetail[97] = Strings.Space(33);
                    // 予備1
                    strDetail[98] = Strings.Space(70);
                    // 予備2
                    strDetail[99] = Strings.Space(70);
                    // 卸ﾘｽﾄ番号
                    strDetail[100] = SpacePad(DrWrite["DSLISTNO"].ToString(), 10);
                    // 卸ﾘｽﾄ許可日
                    strDetail[101] = SpacePad(DrWrite["DSLISTPRMDATE"].ToString(), 8);
                    // 航路ｺｰﾄﾞ
                    strDetail[102] = SpacePad(DrWrite["DROUTECODE"].ToString(), 10);
                    // ﾌﾘｰﾀｲﾑ
                    if (Equals(XIECls, XIE_SYMBOL_I))
                    {
                        var ArrDt = new List<DateTime> { };
                        if (!String.IsNullOrEmpty(DrWrite["DMFREETIME"].ToString().Trim()))
                            ArrDt.Add(DateTime.Parse(DrWrite["DMFREETIME_D"].ToString()));
                        if (!String.IsNullOrEmpty(DrWrite["EXTDMFREETIME"].ToString()))
                            ArrDt.Add(DateTime.Parse(DrWrite["EXTDMFREETIME_D"].ToString().Trim()));
                        if (!String.IsNullOrEmpty(DrWrite["STAYLIMITDATE"].ToString()))
                            ArrDt.Add(DateTime.Parse(DrWrite["STAYLIMITDATE_D"].ToString().Trim()));
                        // 日付が存在した場合、一番遅い日付をセット
                        if (ArrDt.Count() > 0)
                        {
                            ArrDt.Reverse();
                            strDetail[103] = SpacePad(ArrDt[0].ToString("yyyyMMdd"), 8);
                        }
                        else
                            strDetail[103] = Strings.Space(8);
                    }
                    else
                        strDetail[103] = Strings.Space(8);

                    // 内陸ｻｰﾋﾞｽ
                    strDetail[104] = Strings.Space(3);
                    // 積みﾘｽﾄ番号
                    strDetail[105] = Strings.Space(10);
                    // 積みﾘｽﾄ許可日
                    strDetail[106] = Strings.Space(8);
                    // 貸出船社
                    strDetail[107] = Strings.Space(5);
                    // CBC
                    strDetail[108] = Strings.Space(2);
                    // Stowage Instruction
                    if (Equals(strDetail[6], IO_SYMBOL_I))
                    {
                        // (搬入時)
                        switch (XIECls)
                        {
                            case "X":
                            case "S":
                                strDetail[109] = SpacePad(DrWrite["HNDLINST1"].ToString(), 2);
                                break;
                            default:
                                strDetail[109] = Strings.Space(2);
                                break;
                        }
                    }
                    else if (Equals(strDetail[6], IO_SYMBOL_O))
                    {
                        // (搬出時)
                        switch (XIECls)
                        {
                            case "X":
                                strDetail[109] = SpacePad(DrWrite["HNDLINST1"].ToString(), 2);
                                break;
                            default:
                                strDetail[109] = Strings.Space(2);
                                break;
                        }
                    }
                    // 出発地
                    strDetail[110] = Strings.Space(20);
                    // 仕向指定
                    // Pickup Instruction
                    if (Equals(XIECls, XIE_SYMBOL_E))
                    {
                        strDetail[111] = SpacePad(DrWrite["DESTSPEC1"].ToString(), 7);
                        strDetail[112] = SpacePad(DrWrite["CNTNRINDCTR"].ToString(), 2);
                    }
                    else
                    {
                        strDetail[111] = Strings.Space(7);
                        strDetail[112] = Strings.Space(2);
                    }
                    // 使用禁止区分
                    strDetail[113] = Strings.Space(2);

                    // 明細情報書込み
                    sbRecord.Length = 0;
                    iCnt = 0;
                    foreach (string strVal in strDetail)
                    {
                        sbRecord.Append(strVal);                       
                        {
                            //Common.sgOutputLog(Common.LOGKBN_INFO, "[" + iCnt + "] [" + strVal + "]");
                            iCnt++;
                        }
                    }
                    withBlock.WriteLine(sbRecord.ToString());
                    strDetail = null;
                }
            }
            FileWrite_Ret = true;
        }
        catch (Exception ex)
        {
            Common.sgOutputLog(Common.LOGKBN_ERR, "[FileWriteでエラーが発生しました] " + ex.Message);
        }
        finally
        {
            _Writer.Close();
        }
        return FileWrite_Ret;
    }

    /// <summary>DB項目</summary>
    /// <remarks>マッピングに必要なDB項目を追加する</remarks>
    private string SetColumnItem()
    {
        StringBuilder StrBuf = new StringBuilder();
        StrBuf.Append(" ISNULL(CH.CntnrNo, '') AS CNTNRNO");
        StrBuf.Append(", ISNULL(CH.ActCode, '') AS ACTCODE");
        StrBuf.Append(", CASE WHEN CH.ActTime IS NULL THEN '' ELSE Format(CH.ActTime,'yyyyMMddHHmmss') END AS ACTTIME");
        StrBuf.Append(", Convert(varchar,CH.ActTime,121) AS ACTTIME_D");
        StrBuf.Append(", CASE WHEN CH.AdminStTime IS NULL THEN '' ELSE Format(CH.AdminStTime,'yyyyMMddHHmmss') END AS ADMINSTTIME");
        StrBuf.Append(", Convert(varchar,CH.AdminStTime,121) AS ADMINSTTIME_D");
        StrBuf.Append(", ISNULL(CH.Xie,'') AS XIE, ISNULL(CH.Mngstat,'') AS MNGSTAT");
        StrBuf.Append(", ISNULL(CH.RecdelTyp,'') AS RECDELTYP");
        StrBuf.Append(", ISNULL(CH.CntnrTyp,'') AS CNTNRTYP");
        StrBuf.Append(", ISNULL(CH.CntnrSiz,'') AS CNTNRSIZ");
        StrBuf.Append(", ISNULL(CH.CntnrHgh,'') AS CNTNRHGH");
        StrBuf.Append(", ISNULL(CH.VslCode,'') AS VSLCODE");
        StrBuf.Append(", ISNULL(CH.RetPlace,'') AS RETPLACE");
        StrBuf.Append(", ISNULL(CH.SndDmgFlg,'') AS SNDDMGFLG");
        StrBuf.Append(", ISNULL(CH.FullEmpty,'') AS FULLEMPTY");
        StrBuf.Append(", ISNULL(CH.Soc,'') AS SOC");
        StrBuf.Append(", ISNULL(CH.Marukan,'') AS MARUKAN");
        StrBuf.Append(", ISNULL(CH.BlNo,'') AS CHBLNO");
        StrBuf.Append(", ISNULL(CH.BookNo,'') AS CHBOOKNO");
        StrBuf.Append(", ISNULL(CH.CntnrGw,'') AS CNTNRGW");
        StrBuf.Append(", ISNULL(CH.EdoNo,'') AS EDONO");
        StrBuf.Append(", ISNULL(CH.Rho,'') AS RHO");
        StrBuf.Append(", ISNULL(CH.HndlInst1,'') AS HNDLINST1");
        StrBuf.Append(", ISNULL(CH.HndlInst2,'') AS HNDLINST2");
        StrBuf.Append(", ISNULL(CH.HndlInst3,'') AS HNDLINST3");
        StrBuf.Append(", ISNULL(CH.SetTemp,'') AS SETTEMP");
        StrBuf.Append(", ISNULL(CH.VentMode,'') AS VENTMODE");
        StrBuf.Append(", ISNULL(CH.OvlengF,'') AS OVLENGF");
        StrBuf.Append(", ISNULL(CH.OvlengA,'') AS OVLENGA");
        StrBuf.Append(", ISNULL(CH.OvWidthr,'') AS OVWIDTHR");
        StrBuf.Append(", ISNULL(CH.OvWidthL,'') AS OVWIDTHL");
        StrBuf.Append(", ISNULL(CH.OvHeight,'') AS OVHEIGHT");
        StrBuf.Append(", ISNULL(CH.Operator,'') AS OPERATOR");
        StrBuf.Append(", ISNULL(CH.CntnrLine, '') AS CNTNRLINE");
        StrBuf.Append(", ISNULL(CH.Terminal,'') AS CHTERMINAL");
        StrBuf.Append(", ISNULL(CH.RcvPlace,'') AS CHRCVPLACE");
        StrBuf.Append(", ISNULL(CH.DlvPlace,'') AS CHDLVPLACE");
        StrBuf.Append(", ISNULL(CS.VslLine,'') AS VSLLINE");
        //StrBuf.Append(", ISNULL(CS.ImpVoyShort,'') AS IMPVOYSHORT");
        //StrBuf.Append(", ISNULL(CS.ExpVoyShort,'') AS EXPVOYSHORT");
        StrBuf.Append(", ISNULL(CLV.ImVoyage,'') AS IMVOYAGE");
        StrBuf.Append(", ISNULL(CLV.ExVoyage,'') AS EXVOYAGE");
        StrBuf.Append(", ISNULL(CS.CallSign,'') AS CALLSIGN");
        StrBuf.Append(", ISNULL(CS.DRouteCode,'') AS DROUTECODE");
        StrBuf.Append(", ISNULL(CS.LRouteCode,'') AS LROUTECODE");
        StrBuf.Append(", ISNULL(MRP.ShortName,'') AS SHORTNAME");
        StrBuf.Append(", ISNULL(CHBL.POR,'') AS CHBLPOR");
        StrBuf.Append(", ISNULL(CHBL.LPortCd,'') AS CHBLLPORTCD");
        StrBuf.Append(", ISNULL(CHBL.Pod,'') AS CHBLPOD");
        StrBuf.Append(", ISNULL(CHBL.DPortCd,'') AS CHBLDPORTCD");
        StrBuf.Append(", ISNULL(CHBL.FDest,'') AS CHBLFDEST");
        StrBuf.Append(", ISNULL(CHBL.RecPlace,'') AS RECPLACE");
        StrBuf.Append(", ISNULL(CHBL.PodCond,'') AS PODCOND");
        StrBuf.Append(", ISNULL(CHBL.OrgBLNo,'') AS CHBLORGBLNO");
        StrBuf.Append(", ISNULL(CHBL.Shipper,'') AS CHBLSHIPPER");
        StrBuf.Append(", ISNULL(CHBL.Consignee,'') AS CONSIGNEE");
        StrBuf.Append(", ISNULL(CHBL.Commodity,'') AS CHBLCOMMODITY");
        StrBuf.Append(", ISNULL(CHBK.Por,'') AS CHBKPOR");
        StrBuf.Append(", ISNULL(CHBK.LPortCd,'') AS CHBKLPORTCD");
        StrBuf.Append(", ISNULL(CHBK.DPortCd1,'') AS DPORTCD1");
        StrBuf.Append(", ISNULL(CHBK.Pod,'') AS CHBKPOD");
        StrBuf.Append(", ISNULL(CHBK.FDest,'') AS CHBKFDEST");
        StrBuf.Append(", ISNULL(CHBK.RcvPlace,'') AS RCVPLACE");
        StrBuf.Append(", ISNULL(CHBK.PorCond,'') AS PORCOND");
        StrBuf.Append(", ISNULL(CHBK.ForwarderName,'') AS FORWARDERNAME");
        StrBuf.Append(", ISNULL(CHBK.Shipper,'') AS CHBKSHIPPER");
        StrBuf.Append(", ISNULL(CHBK.Commodity,'') AS CHBKCOMMODITY");
        StrBuf.Append(", ISNULL(CHBK.DmyFlg,'') AS DMYFLG");
        StrBuf.Append(", ISNULL(CHBK.BookNo,'') AS CHBKBOOKNO");
        StrBuf.Append(", ISNULL(CBL.Por,'') AS CBLPOR");
        StrBuf.Append(", ISNULL(CBL.LPortCd,'') AS CBLLPORTCD");
        StrBuf.Append(", ISNULL(CBL.DPortCd,'') AS CBLDPORTCD");
        StrBuf.Append(", ISNULL(CBL.Pod,'') AS CBLPOD");
        StrBuf.Append(", ISNULL(CBL.FDest,'') AS CBLFDEST");
        StrBuf.Append(", ISNULL(MIP.YpInspTyp,'') AS YPINSPTYP");
        StrBuf.Append(", ISNULL(MV.FullName,'') AS FULLNAME");
        StrBuf.Append(", ISNULL(CHS.SealNo,'') AS SEALNO");
        StrBuf.Append(", ISNULL(CCSP.CntnrTare,'') AS CNTNRTARE");
        StrBuf.Append(", ISNULL(CCSP.CntnrMaxWt,'') AS CNTNRMAXWT");
        StrBuf.Append(", ISNULL(CCST.DsListNo,'') AS DSLISTNO");
        StrBuf.Append(", CASE WHEN CCST.DsListPrmDate IS NULL THEN '' ELSE Format(CCST.DsListPrmDate,'yyyyMMddHHmmss') END AS DSLISTPRMDATE");
        StrBuf.Append(", Convert(VARCHAR,CCST.DsListPrmDate,120) AS DSLISTPRMDATE_D");
        StrBuf.Append(", CASE WHEN CBLC.DmFreeTime IS NULL THEN '' ELSE Format(CBLC.DmFreeTime,'yyyyMMddHHmmss') END AS DMFREETIME");
        StrBuf.Append(", Convert(VARCHAR,CBLC.DmFreeTime,120) AS DMFREETIME_D");
        StrBuf.Append(", CASE WHEN CBLC.ExtDmFreeTime IS NULL THEN '' ELSE Format(CBLC.ExtDmFreeTime,'yyyyMMddHHmmss') END AS EXTDMFREETIME");
        StrBuf.Append(", Convert(VARCHAR,CBLC.ExtDmFreeTime,120) AS EXTDMFREETIME_D");
        StrBuf.Append(", CASE WHEN CBLC.StayLimitDate IS NULL THEN '' ELSE Format(CBLC.StayLimitDate,'yyyyMMddHHmmss') END AS STAYLIMITDATE");
        StrBuf.Append(", Convert(VARCHAR,CBLC.StayLimitDate,120) AS STAYLIMITDATE_D");
        StrBuf.Append(", CASE WHEN CCST.LdlistPrmDate IS NULL THEN '' ELSE Format(CCST.LdlistPrmDate, 'yyyyMMddHHmmss') END AS LDLISTPRMDATE");
        StrBuf.Append(", Convert(VARCHAR,CCST.LdlistPrmDate,120) AS LDLISTPRMDATE_D");
        StrBuf.Append(", ISNULL(ETC.ETerminalCd,'') AS ETERMINALCD");
        StrBuf.Append(", ISNULL(CCST.DestSpec1,'') AS DESTSPEC1");
        StrBuf.Append(", ISNULL(CCST.CntnrIndctr,'') AS CNTNRINDCTR");
        StrBuf.Append(", ISNULL(ML.SCACCode,'') AS MLSCAC");
        StrBuf.Append(", ISNULL(ML.BLSCACCutFlg,'') AS BLSCACCUTFLG");
        StrBuf.Append(", ISNULL(EP.APortCode,'') AS APORTCODE");
        StrBuf.Append(", ISNULL(MT.PortCode,'') AS MTPORTCODE");
        StrBuf.Append(", ISNULL(EVC.EVslCode,'') AS EVSLCODE");
        StrBuf.Append(", ISNULL(CHBK.DmyFlg,'') AS CHBKDMYFLG");
        StrBuf.Append("");
        return StrBuf.ToString();
    }

    /// <summary>
    /// 中断処理
    /// </summary>
    /// <returns></returns>
    private void StopProcess(ParamExt _pe, string FlgStatus)
    {
        // 履歴の処理中ｽﾃｰﾀｽをパラメータステータスに変更
        DataRow _dr = null;
        UpdateEDISendFlg(_dr, _pe, FlgStatus);

        // ｹﾞｰﾄ搬出入EDI送信要求の処理中ｽﾃｰﾀｽをパラメータステータスに変更
        if (Equals(_pe.SndSchdule, "M"))
        {
            C_STR_ParamlExt = new ParamExt[1];
            C_STR_ParamlExt[0].CntnrLine = _pe.CntnrLine;
            C_STR_ParamlExt[0].ActiveTyp = _pe.ActiveTyp;
            C_STR_ParamlExt[0].InsTime = _pe.InsTime;
            UpdateDataGtRD(C_STR_ParamlExt, FlgStatus);
        }
    }

    /// <summary>
    /// 補完処理
    /// </summary>
    /// <returns></returns>
    private string SpacePad(string _Word, int _Len)
    {
        string StrWrd = string.Empty;
        if (_Word.Trim().Length > _Len)
            StrWrd = _Word.Substring(0, _Len);
        else
            StrWrd = _Word;
        return String.Format($"{{0, -{_Len}}}", StrWrd);
    }

    private string SpaceNumPad(string _Word, int _Len)
    {
        int numVal = 0;
        if (int.TryParse(_Word, out numVal))
            return String.Format($"{{0:D{_Len}}}", numVal);
        else
            return String.Format($"{{0, -{_Len}}}", _Word);
    }
}


