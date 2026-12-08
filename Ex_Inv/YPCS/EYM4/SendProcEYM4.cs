using System.Data;
using Microsoft.VisualBasic;
using System.Text;
using System;
using Microsoft.VisualBasic.CompilerServices;
using System.Linq;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// 本船揚積実績
/// </summary>
public class SendProcEYM4 : SendProcBaseDataMW
{
    /// <summary>手動抽出対象情報構造体</summary>
    protected ParamExt[] C_STR_ParamlExt;
    
    private string PlaceCode;

    /// <summary>プログラム処理名</summary>
    protected override string GetPgName
    {
        get
        {
            return "[本船揚積実績抽出_データ抽出処理]";
        }
    }

    /// <summary>送信管理区分</summary>
    protected override string TrnsMngName
    {
        get
        {
            return "VSLDL"; // 本船揚積実績
        }
    }

    /// <summary>プログラムID</summary>
    protected override string GetPgID
    {
        get
        {
            return "EYM4";
        }
    }

    // 輸出入区分
    const string XIE_SYMBOL_I = "I";
    const string XIE_SYMBOL_X = "X";
    const string XIE_SYMBOL_S = "S";
    const string XIE_SYMBOL_E = "E";
    // 搬出入区分
    const string IO_SYMBOL_I = "I";
    const string IO_SYMBOL_O = "O";

    private bool _DEBUG_ = System.Convert.ToBoolean(Common.fgGetIni("EYM4", "DEBUG", ""));

    /// <summary>
    /// 初期処理
    /// 送信区分より抽出対象の絞込情報の取得方法を判断及び準備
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
    class PrepareData
    {
        public string ActTime { set; get; }
        public string ActCode { set; get; }
        public string CntnrNo { set; get; }
        public string CntnrLine { set; get; }
        public string Vslcode { set; get; }
        public string Voyctrl { set; get; }
    }
    class DGInfo
    {
        public string ActTime { set; get; }
        public string ActCode { set; get; }
        public string CntnrNo { set; get; }
        public string DSeqNo { set; get; }
        public string RHO { set; get; }
        public string IMO { set; get; }
        public string UNNo { set; get; }
    }

    class CompleteData
    {
        public string ActTime_D { set; get; }
        public string ActCode { set; get; }
        public string CntNo { set; get; }
        public string Status { set; get; }
    }


    /// <summary>
    /// [ACT02] 自動送信処理(抽出事前処理)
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
        // _EdiParam[0]Operator（ｵﾍﾟﾚｰﾀｺｰﾄﾞ）
        // _EdiParam[1]SndSchCls（送信ｽｹｼﾞｭｰﾙ区分）
        // _EdiParam[2]SndTypCls（送信要求識別）※揚積識別
        // _EdiParam[3]SndAdmCls（送信管理区分）
        // _EdiParam[4]LineCode（船社ｺｰﾄﾞ）
        //Common.sgOutputLog(Common.LOGKBN_INFO, "_EdiParam[0]Operator（ｵﾍﾟﾚｰﾀｺｰﾄﾞ）:"        +      _EdiParam[0] );
        //Common.sgOutputLog(Common.LOGKBN_INFO, "_EdiParam[1]SndSchCls（送信ｽｹｼﾞｭｰﾙ区分）:"  +      _EdiParam[1] );
        //Common.sgOutputLog(Common.LOGKBN_INFO, "_EdiParam[2]SndTypCls（送信要求識別）※揚積識別:"+ _EdiParam[2] );
        //Common.sgOutputLog(Common.LOGKBN_INFO, "_EdiParam[3]SndAdmCls（送信管理区分）"           + _EdiParam[3] );
        //Common.sgOutputLog(Common.LOGKBN_INFO, "_EdiParam[4]LineCode（船社ｺｰﾄﾞ）:"               + _EdiParam[4] );
        
        
        string ExeSql = "";
        DataSet dsData = null;
        bool SendAuto_Ret = default(bool);

        // ２－１．パラメータ「SndSchCls（送信ｽｹｼﾞｭｰﾙ区分）」が'T'(定時間隔送信)時に以下のデータ取得処理を実施
        Common.sgOutputLog(Common.LOGKBN_INFO, "[SendAutoAdvancePrepare] Start Exe");
        ExeSql = GeneratePreAutoSql(_EdiParam[0], _EdiParam[4], _EdiParam[2]);
        if ((int)Common.fgSelectSQL(ref dsData, ExeSql.ToString(), "chistory", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
        {
            // Failed to data acquisition
            Common.sgOutputLog(Common.LOGKBN_ERR, "[SendAutoAdvancePrepare] ｺﾝﾃﾅｱｸﾃｨﾋﾞﾃｨ取得に失敗。");
        }

        // ２－２．データサイズチェック
        if (dsData.Tables[0].Rows.Count != 0)
        {
            var _itemList = new List<PrepareData>();
            //２－２－１．取得項目を元に履歴エンティティを更新
            // 履歴ｴﾝﾃｨﾃｨ更新処理
            for (int ii = 0; ii < dsData.Tables[0].Rows.Count; ii++)
            {
                var _item = new PrepareData();
                DataRow _dr = dsData.Tables[0].Rows[ii];
                // 対象となる履歴ｴﾝﾃｨﾃｨのｽﾃｰﾀｽを「処理中」に変更
                UpdateEDISendFlg(((DateTime)_dr["ACTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff")
                    , _dr["ACTCODE"].ToString(), _dr["CNTNRNO"].ToString(), Common.C_PROCFLG_NOW);
                _item.ActTime = ((DateTime)_dr["ACTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff");
                _item.ActCode = _dr["ACTCODE"].ToString();
                _item.CntnrNo = _dr["CNTNRNO"].ToString();
                _item.CntnrLine = _dr["CNTNRLINE"].ToString();
                _item.Vslcode = _dr["VSLCODE"].ToString();
                _item.Voyctrl = _dr["VOYCTRL"].ToString();
                _itemList.Add(_item);
            }
            SendAuto_Ret = true;

            // ２－１－２．で取得したデータを船社ｺｰﾄﾞ、本船ｺｰﾄﾞ、Voy管理番号でグループ化して構造体のリストでパラメータにする。
            var _vslGroupList = _itemList.AsEnumerable().GroupBy(x => new { x.CntnrLine, x.Vslcode, x.Voyctrl }).ToArray();
            var _paramList = new List<ParamExt>();
            foreach (var _vslGroup in _vslGroupList)
            {
                var C_STR_ParamlExt = new ParamExt();
                C_STR_ParamlExt.Operator = _EdiParam[0];//ｵﾍﾟﾚｰﾀｺｰﾄﾞ
                C_STR_ParamlExt.SndSchdule = _EdiParam[1]; //送信ｽｹｼﾞｭｰﾙ区分
                C_STR_ParamlExt.ActiveTyp = _EdiParam[2]; //ｱｸﾃｨﾌﾞﾀｲﾌﾟ(搬出入 R, D, A 本船揚積 D, L, A)
                C_STR_ParamlExt.CntnrLine = _vslGroup.Key.CntnrLine;//船社ｺｰﾄﾞ
                C_STR_ParamlExt.VslCode = _vslGroup.Key.Vslcode;//本船ｺｰﾄﾞ
                C_STR_ParamlExt.VoyCtrl = _vslGroup.Key.Voyctrl; //Voy管理番号
                C_STR_ParamlExt.InsTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff");//作成日時
                
                //Common.sgOutputLog(Common.LOGKBN_INFO, "[_pe]送信要求情報ﾞ");
                //Common.sgOutputLog(Common.LOGKBN_INFO, "[Operator]ｵﾍﾟﾚｰﾀｺｰﾄﾞ" + C_STR_ParamlExt.Operator );
                //Common.sgOutputLog(Common.LOGKBN_INFO, "[SndSchdule]送信ｽｹｼﾞｭｰﾙ区分" + C_STR_ParamlExt.SndSchdule);
                //Common.sgOutputLog(Common.LOGKBN_INFO, "[ActiveTyp]ｱｸﾃｨﾌﾞﾀｲﾌﾟﾞ" + C_STR_ParamlExt.ActiveTyp );
                //Common.sgOutputLog(Common.LOGKBN_INFO, "[CntnrLine]船社ｺｰﾄﾞ" + C_STR_ParamlExt.CntnrLine );
                //Common.sgOutputLog(Common.LOGKBN_INFO, "[VslCode]本船ｺｰﾄﾞ" + C_STR_ParamlExt.VslCode );
                //Common.sgOutputLog(Common.LOGKBN_INFO, "[VslCode]Voy管理番号" + C_STR_ParamlExt.VoyCtrl );
                //Common.sgOutputLog(Common.LOGKBN_INFO, "[InsTime]作成日時" + C_STR_ParamlExt.InsTime );
                _paramList.Add(C_STR_ParamlExt);

            }
            _pe = _paramList.ToArray();
        }
        else // データが存在しない場合
        {
            Common.sgOutputLog(Common.LOGKBN_INFO, "[SendAutoAdvancePrepare] 該当する本船揚積データ存在なし。");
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
        // _EdiParam[0]Operator（ｵﾍﾟﾚｰﾀｺｰﾄﾞ）
        // _EdiParam[1]SndSchCls（送信ｽｹｼﾞｭｰﾙ区分）
        // _EdiParam[2]SndTypCls（送信要求識別）※揚積識別
        // _EdiParam[3]SndReqCls（送信管理区分）
        // _EdiParam[4]LineCode（船社ｺｰﾄﾞ）
        //Common.sgOutputLog(Common.LOGKBN_INFO, "_EdiParam[0]Operator（ｵﾍﾟﾚｰﾀｺｰﾄﾞ）:"        +      _EdiParam[0] );
        //Common.sgOutputLog(Common.LOGKBN_INFO, "_EdiParam[1]SndSchCls（送信ｽｹｼﾞｭｰﾙ区分）:"  +      _EdiParam[1] );
        //Common.sgOutputLog(Common.LOGKBN_INFO, "_EdiParam[2]SndTypCls（送信要求識別）※揚積識別:"+ _EdiParam[2] );
        //Common.sgOutputLog(Common.LOGKBN_INFO, "_EdiParam[3]SndAdmCls（送信管理区分）:"          + _EdiParam[3] );
        //Common.sgOutputLog(Common.LOGKBN_INFO, "_EdiParam[4]LineCode（船社ｺｰﾄﾞ）:"               + _EdiParam[4] );
        string ExeSql = "";
        bool SendManual_Ret = default(bool);
        DataSet dsData = null, dsDL = null;
        var _paramList = new List<ParamExt>();

        try
        {
            // ３－１．パラメータ「SndSchCls（送信ｽｹｼﾞｭｰﾙ区分）」が'M'(手動送信)時に以下のデータ取得処理を実施
            // ３－１－１．本船揚積実績送信要求エンティティの要求チェックは以下のとおり
            // ゲート搬出入送信要求チェックし、要求有無を確認
            SendManual_Ret = GetDataVslDL(ref dsDL, _EdiParam);
            // ３－１－２．該当データが存在した場合、取得内容を保持する（データサイズチェック）
            if (SendManual_Ret)
            {
                foreach (DataRow VslDLDr in dsDL.Tables[0].Rows)
                {
                    var _itemList = new List<PrepareData>();
                    //３－１－２－１．取得情報を元に送信対象のデータ抽出を実施
                    // SQL生成(ゲート搬出入EDI送信要求データを元に該当有無を確認)
                    // ２－１．パラメータ「SndSchCls（送信ｽｹｼﾞｭｰﾙ区分）」が'T'(定時間隔送信)時に以下のデータ取得処理を実施
                    ExeSql = GeneratePreManualSql(
                        VslDLDr["Operator"].ToString(),
                        VslDLDr["CNTNRLINE"].ToString(),
                        VslDLDr["SndReqCls"].ToString(),
                        VslDLDr["VSLCODE"].ToString(),
                        VslDLDr["VOYCTRL"].ToString(),
                        VslDLDr["ResendFlg"].ToString());
                    // データ取得(正常処理チェック)
                    //Common.sgOutputSQLLog(Common.c_ConctSV.EDI, "[SendManualAdvancePrepare]" + ExeSql);
                    Common.sgOutputLog(Common.LOGKBN_INFO, "[SendManualAdvancePrepare] Start Exe");
                    if ((int)Common.fgSelectSQL(ref dsData, ExeSql.ToString(), "chistory", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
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
                            var _item = new PrepareData();
                            DataRow _dr = dsData.Tables[0].Rows[ii];
                            // 履歴ｴﾝﾃｨﾃｨ更新処理
                            UpdateEDISendFlg(((DateTime)_dr["ACTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff")
                                , _dr["ACTCODE"].ToString(), _dr["CNTNRNO"].ToString(), Common.C_PROCFLG_NOW);
                            _item.ActTime = ((DateTime)_dr["ACTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff");
                            _item.ActCode = _dr["ACTCODE"].ToString();
                            _item.CntnrNo = _dr["CNTNRNO"].ToString();
                            _item.CntnrLine = _dr["CNTNRLINE"].ToString();
                            _item.Vslcode = _dr["VSLCODE"].ToString();
                            _item.Voyctrl = _dr["VOYCTRL"].ToString();
                            _itemList.Add(_item);
                        }
                        SendManual_Ret = true;
                        var _vslGroupList = _itemList.AsEnumerable().GroupBy(x => new { x.CntnrLine, x.Vslcode, x.Voyctrl }).ToArray();
                        foreach (var _vslGroup in _vslGroupList)
                        {
                            var C_STR_ParamlExt = new ParamExt();
                            C_STR_ParamlExt.Operator = _EdiParam[0];//ｵﾍﾟﾚｰﾀｺｰﾄﾞ
                            C_STR_ParamlExt.SndSchdule = _EdiParam[1]; //送信ｽｹｼﾞｭｰﾙ区分
                            C_STR_ParamlExt.ActiveTyp = _EdiParam[2]; //ｱｸﾃｨﾌﾞﾀｲﾌﾟ(搬出入 R, D, A 本船揚積 D, L, A)
                            C_STR_ParamlExt.CntnrLine = _vslGroup.Key.CntnrLine;//船社ｺｰﾄﾞ
                            C_STR_ParamlExt.VslCode = _vslGroup.Key.Vslcode;//本船ｺｰﾄﾞ
                            C_STR_ParamlExt.VoyCtrl = _vslGroup.Key.Voyctrl; //Voy管理番号
                            C_STR_ParamlExt.InsTime = ((DateTime)VslDLDr["INSERTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff");//作成日時       
                            
                            //Common.sgOutputLog(Common.LOGKBN_INFO, "[_pe]送信要求情報");
                            //Common.sgOutputLog(Common.LOGKBN_INFO, "[Operator]ｵﾍﾟﾚｰﾀｺｰﾄﾞ:" + C_STR_ParamlExt.Operator );
                            //Common.sgOutputLog(Common.LOGKBN_INFO, "[SndSchdule]送信ｽｹｼﾞｭｰﾙ区分:" + C_STR_ParamlExt.SndSchdule);
                            //Common.sgOutputLog(Common.LOGKBN_INFO, "[ActiveTyp]ｱｸﾃｨﾌﾞﾀｲﾌﾟ:" + C_STR_ParamlExt.ActiveTyp );
                            //Common.sgOutputLog(Common.LOGKBN_INFO, "[CntnrLine]船社ｺｰﾄﾞ:" + C_STR_ParamlExt.CntnrLine );
                            //Common.sgOutputLog(Common.LOGKBN_INFO, "[VslCode]本船ｺｰﾄﾞ:" + C_STR_ParamlExt.VslCode );
                            //Common.sgOutputLog(Common.LOGKBN_INFO, "[VslCode]Voy管理番号:" + C_STR_ParamlExt.VoyCtrl );
                            //Common.sgOutputLog(Common.LOGKBN_INFO, "[InsTime]作成日時:" + C_STR_ParamlExt.InsTime );
                            _paramList.Add(C_STR_ParamlExt);
                            SendManual_Ret = UpdateDataVslDL(C_STR_ParamlExt, Common.C_PROCFLG_NOW);
                        }
                    }
                    else
                    {
                        Common.sgOutputLog(Common.LOGKBN_INFO, "[SendManualAdvancePrepare] 該当するｺﾝﾃﾅｱｸﾃｨﾋﾞﾃｨ存在なし。");
                        var C_STR_ParamlExt = new ParamExt();
                        C_STR_ParamlExt.Operator = _EdiParam[0];//ｵﾍﾟﾚｰﾀｺｰﾄﾞ
                        C_STR_ParamlExt.SndSchdule = "M"; //送信ｽｹｼﾞｭｰﾙ区分
                        C_STR_ParamlExt.ActiveTyp = VslDLDr["SndReqCls"].ToString(); //ｱｸﾃｨﾌﾞﾀｲﾌﾟ(搬出入 R, D, A 本船揚積 D, L, A)
                        C_STR_ParamlExt.CntnrLine = VslDLDr["CNTNRLINE"].ToString();//船社ｺｰﾄﾞ
                        C_STR_ParamlExt.VslCode = VslDLDr["VSLCODE"].ToString();//本船ｺｰﾄﾞ
                        C_STR_ParamlExt.VoyCtrl =  VslDLDr["VOYCTRL"].ToString(); //Voy管理番号
                        C_STR_ParamlExt.InsTime = ((DateTime)VslDLDr["INSERTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff");//作成日時       
                        SendManual_Ret = UpdateDataVslDL(C_STR_ParamlExt, Common.C_PROCFLG_SHORISUMI);
                    }
                    _pe = _paramList.ToArray();
                }
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[手動送信処理(抽出事前処理)SendManualAdvancePrepareでエラーが発生しました] " + ex.Message);
            Common.sgOutputLog(Common.LOGKBN_ERR, ex.StackTrace);
        }
        
        return SendManual_Ret;
    }


    /// <summary>
    /// [ACT04] データ抽出処理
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
        string ExeSql = "";
        DataSet dsData = new DataSet();
        string strReturn = "E";   // 戻り値格納用変数※初期値は"E"(エラー)

        try
        {
            GetMWSend_Ret = strReturn;
            // ４－１．パラメータリストを元に以下の送信データ取得処理を実施
            // 抽出SQLの生成
            ExeSql = GenerateMainSql(_PrmData);

            // データ取得(正常処理チェック)
            //Common.sgOutputSQLLog(0, "[GetMWSendData]" + ExeSql);
            Common.sgOutputLog(Common.LOGKBN_INFO, "[GetMWSendData] Start Exe");
            if ((int)Common.fgSelectSQL(ref dsData, ExeSql, "MainExtraction", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetMWSendData] メインデータ取得に失敗。");
                // ｽﾃｰﾀｽ変更「エラー」
                StopProcess(_PrmData, _dataSet);
                return strReturn;
            }

            // データの存在確認
            if (dsData.Tables[0].Rows.Count == 0)
            {   
                // 完了ステータスにエラー終了
                var C_STR_ParamlExt = new ParamExt();
                C_STR_ParamlExt.Operator = _PrmData.Operator;
                C_STR_ParamlExt.SndSchdule = _PrmData.SndSchdule;
                C_STR_ParamlExt.ActiveTyp = _PrmData.ActiveTyp;
                C_STR_ParamlExt.CntnrLine = _PrmData.CntnrLine;
                C_STR_ParamlExt.InsTime = _PrmData.InsTime;
                C_STR_ParamlExt.VslCode = _PrmData.VslCode;//本船ｺｰﾄﾞ
                C_STR_ParamlExt.VoyCtrl = _PrmData.VoyCtrl; //Voy管理番号
                UpdateDataVslDL(C_STR_ParamlExt, Common.C_PROCFLG_ERR);
                
                // データが存在しない場合、処理完了
                Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[GetMWSendData]cHistoryに処理対象データが存在しません。"); //+ Constants.vbCrLf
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
            Common.sgOutputLog(Common.LOGKBN_ERR, ex.StackTrace);
            // ｽﾃｰﾀｽ変更「エラー」
            StopProcess(_PrmData, _dataSet);
            GetMWSend_Ret = strReturn;
        }
        return GetMWSend_Ret;
    }

    /// <summary>
    /// 実績ファイル作成処理
    /// </summary>
    /// <param name="_pe">送信要求情報</param>
    /// <param name="_ds">抽出ﾃﾞｰﾀﾘｽﾄ</param>
    /// <param name="_SndSchCls">送信ｽｹｼﾞｭｰﾙ区分</param>
    /// <returns></returns>
    protected override bool FileCreateBase_MW(ParamExt _pe, DataSet _ds, string _SndSchCls)
    {
        
        PlaceCode = Common.fgGetIni("EYM", "PlaceCode","");
        
        bool FileCreateBaseRetMW = default(bool);
        var sbSQL = "";
        DataSet dsData = null;
        string Hisory_Ret = Common.C_PROCFLG_ERR;
        var _completeList = new List<CompleteData>();
        string SendFileName="",SendFolder = "";
        try
        {   
            // ５－１－２．出力ファイル名を生成するためデータ抽出
            // ５－１－２－１．ファイル名作成のため、EDI送信先情報(三井倉庫用)より情報取得を実施
            // EDI送信先情報(三井倉庫用)テーブル
            sbSQL = GenerateMstMSSql(_pe, _SndSchCls);

            // データ取得(正常処理チェック)
            Common.sgOutputLog(Common.LOGKBN_INFO, "[FileCreateBase_MW] Start Exe");
            //Common.sgOutputSQLLog(0, "[FileCreateBase_MW]" + sbSQL.ToString());
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL, "eEdiSndMstMS", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[FileCreateBase_MW] eEdiSndMstMSテーブルのデータ取得に失敗。");
                return FileCreateBaseRetMW;
            }
            // ５－１－２－２．該当データが取得できた場合、取得情報を元にファイル名生成
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count != 0)
            {
                // ファイル名生成
                {
                    DataRow _drFile = dsData.Tables[0].Rows[0];
                    SendFolder = _drFile["SndFolder"].ToString().Trim();
                    SendFileName = "S_"
                            + _drFile["TerminalMs"].ToString().Trim()
                            + "_"
                            + _drFile["SCACCode"].ToString().Trim()
                            + "_"
                            + _drFile["EDIDataType"].ToString().Trim()
                            + "_"
                            + DateTime.Now.ToString("yyyyMMddHHmmssfff")
                            ;
                }
            }
            else
            {
                Common.sgOutputLog(Common.LOGKBN_ERR, "[FileCreateBase_MW] データファイル生成に失敗。");
                return FileCreateBaseRetMW;
            }
            
            
            // 危険品データの取得
            //List<DGInfo> _dgInfoList = GetCHistoryDGInfoList(_pe);
            
            // ファイルへのデータ出力処理
            if (FileWrite(_pe, _ds, dsData.Tables[0].Rows[0], SendFolder,  SendFileName, _completeList))
            {
                Hisory_Ret = Common.C_PROCFLG_SHORISUMI;
            }
            else
            {
                //◇2023/04/07 暫定措置
                //// FTPエラー発生時、ステータス「未処理」
                //Hisory_Ret = string.Empty;
            }

            // 履歴ｴﾝﾃｨﾃｨ更新
            foreach (CompleteData _compData in _completeList)
            {
                // 対象の履歴ｴﾝﾃｨﾃｨのｽﾃｰﾀｽをファイル出力処理結果にて設定
                FileCreateBaseRetMW = UpdateEDISendFlg(_compData.ActTime_D
                    , _compData.ActCode, _compData.CntNo, _compData.Status);
            }
            // 手動送信の場合、ｹﾞｰﾄ搬出入EDI送信要求ｴﾝﾃｨﾃｨを更新
            if (Equals(_pe.SndSchdule, "M"))
            {
                var C_STR_ParamlExt = new ParamExt();
                C_STR_ParamlExt.Operator = _pe.Operator;
                C_STR_ParamlExt.SndSchdule = _pe.SndSchdule;
                C_STR_ParamlExt.ActiveTyp = _pe.ActiveTyp;
                C_STR_ParamlExt.CntnrLine = _pe.CntnrLine;
                C_STR_ParamlExt.InsTime = _pe.InsTime;
                C_STR_ParamlExt.VslCode = _pe.VslCode;//本船ｺｰﾄﾞ
                C_STR_ParamlExt.VoyCtrl = _pe.VoyCtrl; //Voy管理番号
                FileCreateBaseRetMW = UpdateDataVslDL(C_STR_ParamlExt, Hisory_Ret);
            }
        }
        catch (Exception ex)
        {
            Common.sgOutputLog(Common.LOGKBN_ERR, "[FileCreateBase_MWでエラーが発生しました] " + ex.Message);
            // ｽﾃｰﾀｽ「エラー」
            StopProcess(_pe, _ds);
        }
        return FileCreateBaseRetMW;
    }

    /// <summary>
    /// ゲート搬出入送信要求抽出処理
    /// </summary>
    /// <param name="_ds"></param>
    /// <param name="_EdiParam"></param>
    /// <returns></returns>
    private bool GetDataVslDL(ref DataSet _ds, string[] _EdiParam)
    {
        bool GetData_Ret = default(bool);
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            GetData_Ret = false;
            {
                var sb = sbSQL;
                sb.Append("SELECT ");
                sb.Append("  cvr.INSERTTIME ");
                sb.Append("  , ess.Operator ");
                sb.Append("  , cvr.VSLCODE ");
                sb.Append("  , cvr.VOYCTRL ");
                sb.Append("  , ess.SndReqCls ");
                sb.Append("  , cvr.CNTNRLINE ");
                sb.Append("  , cvr.ResendFlg ");
                sb.Append("FROM ");
                sb.Append("  CVSLDLEDISNDREQ AS cvr ");
                sb.Append("  , EEDISNDMSTMS AS ess ");
                sb.Append("WHERE 0 = 0 ");
                sb.Append("  AND cvr.CntnrLine = ess.LineCode ");
                sb.Append("  AND cvr.PROCSTATUS LIKE '' ");
                sb.Append("  AND cvr.CntnrLine = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_EdiParam[4])).Trim() + "'");
                sb.Append("  AND cvr.DLTyp = ess.SndReqCls ");
                sb.Append("  AND ess.Operator = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_EdiParam[0])).Trim() + "'");
                sb.Append("  AND ess.SndReqCls = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_EdiParam[2])).Trim() + "'");
                sb.Append("  AND ess.SndSchCls = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_EdiParam[1])).Trim() + "'");
                sb.Append("  AND ess.SndAdmCls = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_EdiParam[3])).Trim() + "'");
            }　
            // データ取得(正常処理チェック)
            //Common.sgOutputSQLLog(Common.c_ConctSV.EDI, "[GetDataVslDL]" + sbSQL.ToString());
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "cVslDLEDISndReq", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetDataVslDL] cVslDLEDISndReqテーブルのデータ取得に失敗。");
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count != 0)
            {
                _ds = dsData;
                GetData_Ret = true;
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetDataVslDLでエラーが発生しました] " + ex.Message);
        }
        return GetData_Ret;
    }


    /// <summary>
    /// 履歴エンティティ更新処理（ステータス変更）
    /// </summary>
    /// <param name="_ActTime">ｱｸﾃｨﾋﾞｨﾃｨ時間</param>
    /// <param name="_ActCode">ｱｸﾃｨﾋﾞｨﾃｨｺｰﾄﾞ</param>
    /// <param name="_CntnrNo">ｺﾝﾃﾅ№</param>
    /// <param name="_EdiSndFlg">EDI送信ﾌﾗｸﾞ</param>
    /// <returns></returns>
    private bool UpdateEDISendFlg(string _ActTime, string _ActCode, string _CntnrNo, string _EdiSndFlg)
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
                withBlock.Append("UPDATE cHistory SET ");
                withBlock.Append("      EDISendFlg = '").Append(_EdiSndFlg).Append("' ");
                withBlock.Append("     ,UpdtTime = GETDATE() ");
                withBlock.Append("     ,UpdtPgCd = '").Append(Common.c_PgID).Append("' ");
                withBlock.Append("     ,UpdtTmnl = '").Append(Common.MachineName).Append("' ");
                withBlock.Append("     ,UpdtUsrId = '" + Common.C_UPDTUSERID + "' ");
                withBlock.Append(" WHERE ActTime = '" + _ActTime + "'");
                withBlock.Append("  AND ActCode = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_ActCode)).Trim() + "'");
                withBlock.Append("  AND CntnrNo = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_CntnrNo)).Trim() + "'");
                    
            }
            // データ更新(正常処理チェック)
            //Common.sgOutputSQLLog(Common.c_ConctSV.EDI, "[UpdateEDISendFlg]" + sql.ToString());
            if (Common.fgExecSQLTrans(sql.ToString(), Common.c_ConctSV.EDI, _DEBUG_) == false)
            {
                // Error occurred while updating
                Common.sgOutputLog(Common.LOGKBN_ERR, "cHistoryテーブルの更新SQL生成失敗。ActTime[" + _ActTime + "] and ActCode[" + _ActCode + "] and CntnrNo[" + _CntnrNo + "]");
                UpdEDISendFlg_Ret = false;
            }
            UpdEDISendFlg_Ret = true;
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[UpdateEDISendFlgでエラーが発生しました] " + ex.Message);
            Common.sgOutputLog(Common.LOGKBN_ERR, ex.StackTrace);
            Common.fgRoleBackTrans(Common.c_ConctSV.EDI);
        }
        return UpdEDISendFlg_Ret;
    }

    /// <summary>
    /// 送信要求エンティティを更新（ステータス変更）
    /// </summary>
    /// <param name="_pe">要求情報リスト</param>
    /// <param name="_StsKbn">ステータスコード</param>
    /// <returns></returns>
    private bool UpdateDataVslDL(ParamExt _pe, string _StsKbn)
    {
        bool UpdData_Ret = default(bool);
        StringBuilder sbSQL = new StringBuilder();
        try
        {
            // 抽出されたデータを元に更新処理
            //for (int i = 0; i < _pe.Count(); i++)
            //{
                // ゲート搬出入送信要求テーブル
                {
                    var withBlock = sbSQL;
                    withBlock.Length = 0;
                    withBlock.Append("UPDATE cVslDLEDISndReq ");
                    withBlock.Append("SET ");
                    withBlock.Append("  ProcStatus = '" + Common.fgReplaceSingleQuote(_StsKbn) + "'");
                    withBlock.Append("  , UpdtTime = GETDATE() ");
                    withBlock.Append("  , UpdtPgCd = '").Append(GetPgID).Append("' ");
                    withBlock.Append("  , UpdtTmnl = '").Append(Common.MachineName).Append("' ");
                    withBlock.Append("  , UpdtUsrId = '").Append(GetPgID).Append("' ");
                    withBlock.Append("WHERE 0 = 0");
                    withBlock.Append("  AND CntnrLine = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_pe.CntnrLine)).Trim() + "'");
                    withBlock.Append("  AND VslCode = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_pe.VslCode)).Trim() + "'");
                    withBlock.Append("  AND VoyCtrl = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_pe.VoyCtrl)).Trim() + "'");
                    withBlock.Append("  AND DLTyp = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_pe.ActiveTyp)).Trim() + "'");
                    withBlock.Append("  AND InsertTime = '" + _pe.InsTime + "'");

                }
                // データ更新(正常処理チェック)
                //Common.sgOutputSQLLog(0, "[UpdateDataVslDL]" + sbSQL.ToString());
                if (Common.fgExecSQLTrans(sbSQL.ToString(), Common.c_ConctSV.EDI, _DEBUG_) == false)
                {
                    // Error occurred while updating
                    Common.sgOutputLog(Common.LOGKBN_ERR, "cVslDLEDISndReqテーブルの更新SQL生成失敗。");
                    UpdData_Ret = false;
                //break;
            }
            else { 
                UpdData_Ret = true;
            }

        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[UpdateDataVslDLでエラーが発生しました] " + ex.Message);
            Common.sgOutputLog(Common.LOGKBN_ERR, ex.StackTrace);
            Common.fgRoleBackTrans(Common.c_ConctSV.EDI);
        }
        return UpdData_Ret;
    }
    /// <summary>
    /// 抽出事前処理SelectSqlの生成
    /// SQLの組み立てを実施する
    /// </summary>
    /// <returns>生成したSQL</returns>
    private string GenerateSqlMainSelect()
    {
        var strSQL = new StringBuilder();
        {
            StringBuilder sb = strSQL;
            sb.Length = 0;
            sb.Append("SELECT ");
            sb.Append("  CH.ACTCODE ");
            sb.Append("  , CH.CNTNRNO ");
            sb.Append("  , CH.CNTNRSIZ ");
            sb.Append("  , CH.CNTNRTYP ");
            sb.Append("  , CH.CNTNRHGH ");
            sb.Append("  , MS.ISOCODE ");
            sb.Append("  , CS.VSLLINE ");
            sb.Append("  , CH.VSLCODE ");
            sb.Append("  , CH.VOYCTRL ");
            sb.Append("  , CS.IMPVOYSHORT ");
            sb.Append("  , CS.EXPVOYSHORT ");
            sb.Append("  , CS.CALLSIGN ");
            sb.Append("  , CS.ATD ");
            sb.Append("  , CS.ETD ");
            sb.Append("  , CH.CNTNRLINE ");
            sb.Append("  , ML.FULLNAME ");
            sb.Append("  , CH.DLID ");
            sb.Append("  , CH.XIE ");
            sb.Append("  , CH.BUNDLFLG ");
            sb.Append("  , CH.BUNDLMAIN ");
            sb.Append("  , CH.YLOCEXT ");
            sb.Append("  , YCY.OYLOCEXT ");
            sb.Append("  , CH.DVSLCLEX ");
            sb.Append("  , CH.LVSLCLEX ");
            sb.Append("  , CHBL.LPORTCD AS BLLPORTCD");
            sb.Append("  , CHBK.LPORTCD AS BKLPORTCD");
            sb.Append("  , CHBL.DPORTCD AS BLDPORTCD");
            sb.Append("  , CHBK.DPORTCD1 AS BKDPORTCD1");
            sb.Append("  , CHBL.POD AS BLPOD");
            sb.Append("  , CHBK.POD AS BKPOD");
            sb.Append("  , CHBL.FDEST AS BLFDEST");
            sb.Append("  , CHBK.FDEST AS BKFDEST");
            sb.Append("  , CHBL.POR AS BLPOR");
            sb.Append("  , CHBK.POR AS BKPOR");
            sb.Append("  , CH.BST ");
            sb.Append("  , CH.BYD ");
            sb.Append("  , CHBL.PODCOND AS BLPODCOND");
            sb.Append("  , CHBK.PORCOND AS BKPORCON");
            sb.Append("  , CVC.CNTNRSTAT ");
            sb.Append("  , CH.FULLEMPTY ");
            sb.Append("  , CH.CNTNRGW ");
            sb.Append("  , CCSP.CNTNRMAXWT ");
            sb.Append("  , CH.HNDLINST1 ");
            sb.Append("  , CH.HNDLINST2 ");
            sb.Append("  , CH.HNDLINST3 ");
            sb.Append("  , CH.RHO ");
            sb.Append("  , CH.SETTEMP ");
            sb.Append("  , CH.VENTMODE ");
            sb.Append("  , CH.OVLENGF ");
            sb.Append("  , CH.OVLENGA ");
            sb.Append("  , CH.OVWIDTHR ");
            sb.Append("  , CH.OVWIDTHL ");
            sb.Append("  , CH.OVHEIGHT ");
            sb.Append("  , MIP.YPINSPTYP ");
            sb.Append("  , CIP.INSPESTDTS ");
            sb.Append("  , CH.BLNO ");
            sb.Append("  , CHBL.ORGBLNO ");
            sb.Append("  , ML.BLSCACCUTFLG ");
            sb.Append("  , CH.BOOKNO ");
            sb.Append("  , CHS.SEALNO ");
            sb.Append("  , CH.ACTTIME ");
            sb.Append("  , MV.FULLNAME AS MVFULLNAME ");
            sb.Append("  , ML.NameShort AS MLNameShort ");
            sb.Append("  , CLV.EXVOYAGE ");
            sb.Append("  , CLV.IMVOYAGE ");
            sb.Append("  , STH.SZTPHTCD ");
            sb.Append("  , MCS.StatCd as MCSStatCd ");
            sb.Append("  , EVC.EVslCode as EVSLCODE ");
            sb.Append("  , CH.Terminal ");
            sb.Append("  , CHBK.DmyFlg  AS BKDMYFLG ");
        }
        return strSQL.ToString();
    }
    /// <summary>
    /// 抽出事前処理SelectSqlの生成
    /// SQLの組み立てを実施する
    /// </summary>
    /// <returns>生成したSQL</returns>
    private string GenerateSqlPreSelect()
    {
        var strSQL = new StringBuilder();
        {
            StringBuilder sb = strSQL;
            sb.Length = 0;
            sb.Append("SELECT ");
            sb.Append(" CH.ACTTIME  ");
            sb.Append(" ,CH.ACTCODE ");
            sb.Append(" ,CH.CNTNRNO ");
            sb.Append(" ,CH.CNTNRLINE ");
            sb.Append(" ,CH.VSLCODE ");
            sb.Append(" ,CH.VOYCTRL ");
        }
        return strSQL.ToString();
    }

    /// <summary>
    /// 抽出事前処理From区Sqlの生成
    /// SQLの組み立てを実施する
    /// </summary>
    /// <returns>生成したSQL</returns>
    private string GenerateSqlMainFrom()
    {
        var strSQL = new StringBuilder();
        {
            StringBuilder sb = strSQL;
            sb.Length = 0;
            sb.Append("FROM CHISTORY AS CH ");
            sb.Append("LEFT JOIN CSCHEDULE AS CS ON CH.VSLCODE = CS.VSLCODE ");
            sb.Append(" AND CH.VOYCTRL = CS.VOYCTRL ");
            sb.Append("LEFT JOIN MSZTPHT AS MS ON CH.CNTNRSIZ = MS.CNTNRSIZ ");
            sb.Append(" AND CH.CNTNRTYP = MS.CNTNRTYP ");
            sb.Append(" AND CH.CNTNRHGH = MS.CNTNRHGH ");
            sb.Append(" AND MS.LINECODE = CH.CNTNRLINE ");
            sb.Append("LEFT JOIN MLINE AS ML ON CH.CNTNRLINE = ML.LINECODE ");
            sb.Append("LEFT JOIN CHISTORYBL AS CHBL ON CH.ACTTIME = CHBL.ACTTIME ");
            sb.Append(" AND CH.ACTCODE = CHBL.ACTCODE ");
            sb.Append(" AND CH.BLNO = CHBL.BLNO ");
            sb.Append(" AND CH.CNTNRNO = CHBL.CNTNRNO  ");
            sb.Append(" AND CH.OPERATOR = CHBL.OPERATOR  ");
            sb.Append(" AND CH.CNTNRLINE = CHBL.CNTNRLINE ");
            sb.Append("LEFT JOIN CINSPECTION AS CIP ON CH.VSLCODE = CIP.VSLCODE ");
            sb.Append(" AND CH.VOYCTRL = CIP.VOYCTRL ");
            sb.Append(" AND CH.CNTNRNO = CIP.CNTNRNO ");
            sb.Append(" AND CH.XIE = CIP.XIE ");
            sb.Append(" AND CIP.DSEQNO = '1' ");
            sb.Append("LEFT JOIN MINSPTYP AS MIP ON CIP.INSPTYP = MIP.INSPTYP ");
            sb.Append("LEFT JOIN CHISTORYSEALNO AS CHS ON CH.ACTTIME = CHS.ACTTIME ");
            sb.Append(" AND CH.ACTCODE = CHS.ACTCODE ");
            sb.Append(" AND CH.CNTNRNO = CHS.CNTNRNO ");
            sb.Append(" AND CHS.DSEQNO = '1' ");
            sb.Append("LEFT JOIN CHISTORYBOOKING AS CHBK ON CHBK.VSLCODE = CH.VSLCODE ");
            sb.Append(" AND CHBK.VOYCTRL = CH.VOYCTRL ");
            sb.Append(" AND CHBK.BOOKNO = CH.BOOKNO ");
            sb.Append(" AND CHBK.ActCode = CH.ActCode");
            sb.Append(" AND CHBK.CNTNRNO = CH.CNTNRNO  ");
            sb.Append(" AND CHBK.OPERATOR = CH.OPERATOR  ");
            sb.Append(" AND CHBK.CNTNRLINE = CH.CNTNRLINE ");
            sb.Append("LEFT JOIN CCNTNRSPEC AS CCSP ON CH.CNTNRNO = CCSP.CNTNRNO ");
            sb.Append("INNER JOIN (SELECT VSLCODE,VOYCTRL,CNTNRLINE FROM CCNTNRLINE");
            sb.Append(" WHERE EDISENDFLG = '1' GROUP BY VSLCODE,VOYCTRL,CNTNRLINE) AS CCL");
            sb.Append(" ON CH.VSLCODE = CCL.VSLCODE");
            sb.Append(" AND CH.VOYCTRL = CCL.VOYCTRL");
            sb.Append(" AND CH.CNTNRLINE = CCL.CNTNRLINE ");
            sb.Append("LEFT JOIN CVSLCNTNR AS CVC ON CH.VSLCODE = CVC.VSLCODE ");
            sb.Append(" AND CH.VOYCTRL = CVC.VOYCTRL ");
            sb.Append(" AND CH.CNTNRNO = CVC.CNTNRNO ");
            sb.Append(" AND CH.DLID = CVC.DLID ");
            sb.Append("LEFT JOIN YCNTNRYDINFO AS YCY ");
            sb.Append(" ON YCY.VSLCODE = CH.VSLCODE ");
            sb.Append(" AND YCY.VOYCTRL = CH.VOYCTRL ");
            sb.Append(" AND YCY.XIE = CH.XIE ");
            sb.Append(" AND CH.CNTNRNO = YCY.CNTNRNO ");
            sb.Append("LEFT JOIN MVESSEL AS MV ON CS.VSLCODE = MV.VSLCODE ");
            sb.Append("LEFT JOIN CLINEVOYAGE CLV ");
            sb.Append(" ON CLV.VSLCODE = CH.VSLCODE ");
            sb.Append(" AND CLV.VOYCTRL = CH.VOYCTRL ");
            sb.Append(" AND CLV.COOPLINE = CH.CNTNRLINE ");
            sb.Append("LEFT JOIN eSzTpHtCodeMS AS STH ON STH.LineCode = CH.CntnrLine ");
            sb.Append(" AND STH.CntnrSiz = CH.CntnrSiz ");
            sb.Append(" AND STH.CntnrTyp = CH.CntnrTyp ");
            sb.Append(" AND STH.CntnrHgh = CH.CntnrHgh ");
            sb.Append(" AND STH.EDICtKbn = '5' ");
            sb.Append("LEFT JOIN mCntnrActStatusConv AS MCS ON MCS.RecDelTyp  = '' ");
            sb.Append(" AND ((CH.ACTCODE ='IDS' AND RecDelCls = 'U') OR (CH.ACTCODE ='OLD' AND RecDelCls = 'L')) ");
            sb.Append(" AND MCS.XIE = '' ");
            sb.Append(" AND MCS.MngStat = '' ");
            sb.Append(" AND MCS.CntnrLine = CH.CntnrLine ");
            sb.Append("LEFT JOIN eEdiVslCdMS AS EVC ON EVC.Terminal = CH.Terminal ");
            sb.Append(" AND EVC.SCACCode = ML.SCACCode ");
            sb.Append(" AND EVC.VslCode = CH.VslCode ");
        }
        return strSQL.ToString();
    }

    /// <summary>
    /// 抽出事前処理WhereSqlの生成
    /// SQLの組み立てを実施する
    /// </summary>
    /// <param name="OpeCd">ｵﾍﾟﾚｰﾀ</param>
    /// <param name="RDway">送信要求識別</param>
    /// <returns>生成したSQL</returns>
    private string GenerateSqlPreAutoWhere(string Operator, string OpeCd, string RDway)
    {
        var strSQL = new StringBuilder();
        {
            StringBuilder sb = strSQL;
            sb.Length = 0;
            sb.Append("WHERE 0 = 0 ");
            sb.Append(" AND ML.Operator = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(Operator)).Trim() + "'");
            sb.Append(" AND CH.CntnrLine = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(OpeCd)).Trim() + "'");
            switch (RDway)
            {
                case "D":
                    sb.Append("   AND CH.ActCode = 'IDS' ");
                    break;
                case "L":
                    sb.Append("   AND CH.ActCode = 'OLD' ");
                    break;
                case "A":
                    sb.Append("   AND CH.ActCode IN ('IDS','OLD') ");
                    break;
                default:
                    sb.Append("   AND CH.ActCode = 'OLD' ");
                    break;
            }
            sb.Append(" AND CH.XIE IN ('I','S','X') ");
            sb.Append(" AND CH.CNCLFLG <> '1' ");
            sb.Append(" AND Trim(CH.EDISENDFLG) like '' ");
        }
        return strSQL.ToString();
    }

    /// <summary>
    /// 抽出事前処理WhereSqlの生成
    /// SQLの組み立てを実施する
    /// </summary>
    /// <param name="OpeCd">ｵﾍﾟﾚｰﾀ</param>
    /// <param name="RDway">送信要求識別</param>
    /// <param name="VslCode">本船ｺｰﾄﾞ</param>
    /// <param name="VoyCtrl">Voy管理番号</param>
    /// <param name="ResendFlg">再送フラグ</param>
    /// <returns>生成したSQL</returns>
    private string GenerateSqlPreManualWhere(string Operator, string OpeCd, string RDway, string VslCode, string VoyCtrl, string ResendFlg)
    {
        var strSQL = new StringBuilder();
        {
            StringBuilder sb = strSQL;
            sb.Length = 0;
            sb.Append("WHERE 0 = 0 ");
            sb.Append(" AND ML.Operator = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(Operator)).Trim() + "'");
            sb.Append(" AND CH.CntnrLine = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(OpeCd)).Trim() + "'");
            sb.Append(" AND CH.VSLCODE = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(VslCode)).Trim() + "'");
            sb.Append(" AND CH.VOYCTRL = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(VoyCtrl)).Trim() + "'");
            switch (RDway)
            {
                case "D":
                    sb.Append("   AND CH.ActCode = 'IDS' ");
                    break;
                case "L":
                    sb.Append("   AND CH.ActCode = 'OLD' ");
                    break;
                case "A":
                    sb.Append("   AND CH.ActCode IN ('IDS','OLD') ");
                    break;
                default:
                    sb.Append("   AND CH.ActCode = 'OLD'  ");
                    break;
            }
            // 再送でない場合未送信のデータを抽出※再送の場合は未送信と送信済みデータを抽出
            if (ResendFlg != "1")
            {
                sb.Append("AND Trim(CH.EDISENDFLG) like ''");
            }
            sb.Append(" AND CH.XIE IN ('I','S','X') ");
            sb.Append(" AND CH.CNCLFLG <> '1' ");
        }
        return strSQL.ToString();
    }
    
    /// <summary>
    /// 抽出事前処理WhereSqlの生成
    /// SQLの組み立てを実施する
    /// </summary>
    /// <param name="OpeCd">ｵﾍﾟﾚｰﾀ</param>
    /// <param name="RDway">送信要求識別</param>
    /// <param name="VslCode">本船ｺｰﾄﾞ</param>
    /// <param name="VoyCtrl">Voy管理番号</param>
    /// <param name="ResendFlg">再送フラグ</param>
    /// <returns>生成したSQL</returns>
    private string GenerateSqlMainWhere(string Operator, string OpeCd, string RDway, string VslCode, string VoyCtrl, string ResendFlg)
    {
        var strSQL = new StringBuilder();
        {
            StringBuilder sb = strSQL;
            sb.Length = 0;
            sb.Append("WHERE 0 = 0 ");
            sb.Append(" AND ML.Operator = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(Operator)).Trim() + "'");
            sb.Append(" AND CH.CntnrLine = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(OpeCd)).Trim() + "'");
            sb.Append(" AND CH.VSLCODE = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(VslCode)).Trim() + "'");
            sb.Append(" AND CH.VOYCTRL = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(VoyCtrl)).Trim() + "'");
            switch (RDway)
            {
                case "D":
                    sb.Append("   AND CH.ActCode = 'IDS' ");
                    break;
                case "L":
                    sb.Append("   AND CH.ActCode = 'OLD' ");
                    break;
                case "A":
                    sb.Append("   AND CH.ActCode IN ('IDS','OLD') ");
                    break;
                default:
                    sb.Append("   AND CH.ActCode = 'OLD'  ");
                    break;
            }
            // 再送でない場合未送信のデータを抽出※再送の場合は未送信と送信済みデータを抽出
            sb.Append(" AND CH.XIE IN ('I','S','X') ");
            sb.Append(" AND CH.CNCLFLG <> '1' ");
            sb.Append(" AND CH.EDISENDFLG = 0 ");
        }
        return strSQL.ToString();
    }

    /// <summary>
    /// 抽出事前処理WhereSqlの生成
    /// SQLの組み立てを実施する
    /// </summary>
    /// <returns>生成したSQL</returns>
    private string GenerateSqlOrderBy()
    {
        var strSQL = new StringBuilder();
        {
            StringBuilder sb = strSQL;
            sb.Length = 0;
            sb.Append(" ORDER BY CH.CNTNRLINE,CH.VSLCODE,CH.VOYCTRL,CH.ACTCODE,CH.ACTTIME");
        }
        return strSQL.ToString();
    }

    /// <summary>
    /// SQLの組み立てを実施する
    /// </summary>
    /// <param name="_PrmData"></param>
    /// <param name="_SndSchCls"></param>
    /// <returns></returns>
    private string GenerateMstMSSql(ParamExt _PrmData, string _SndSchCls)
    {
        var strSQL = new StringBuilder();
        {
            var withBlock = strSQL;
            withBlock.Length = 0;
            withBlock.Append(" SELECT");
            withBlock.Append("  EDIDataType");
            withBlock.Append("  ,SCACCode");
            withBlock.Append("  ,SndFolder");
            withBlock.Append("  ,TerminalMs");
            withBlock.Append("  ,Operator");
            withBlock.Append("  ,LineCode");
            withBlock.Append(" FROM eEdiSndMstMS ");
            withBlock.Append(" WHERE SndAdmCls = '" + Common.fgReplaceSingleQuote(TrnsMngName) + "'");
            withBlock.Append(" AND SndSchCls = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_SndSchCls)).Trim() + "'");
            withBlock.Append(" AND Operator = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_PrmData.Operator)).Trim() + "'");
            withBlock.Append(" AND LineCode = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_PrmData.CntnrLine)).Trim() + "'");
            withBlock.Append(" AND SndReqCls = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_PrmData.ActiveTyp)).Trim() + "'");
        }
        return strSQL.ToString();
    }

    /// <summary>
    /// メインＳＱＬ生成
    /// SQLの組み立てを実施する
    /// </summary>
    /// <param name="_PrmData"></param>
    /// <returns></returns>
    private string GenerateMainSql(ParamExt _PrmData)
    {
        string select = GenerateSqlMainSelect();
        string from = GenerateSqlMainFrom();
        string where = GenerateSqlMainWhere(_PrmData.Operator, _PrmData.CntnrLine, _PrmData.ActiveTyp, _PrmData.VslCode, _PrmData.VoyCtrl, _PrmData.ResendFlg);
        string order = GenerateSqlOrderBy();

        return GenerateSql(select, from, where, order);
    }

    /// <summary>
    /// メインＳＱＬ生成
    /// SQLの組み立てを実施する
    /// </summary>
    /// <param name="OpeCd">ｵﾍﾟﾚｰﾀ</param>
    /// <param name="RDway">送信要求識別</param>
    /// <returns>生成したSQL</returns>
    private string GeneratePreAutoSql(string Operator, string OpeCd, string RDway)
    {
        string select = GenerateSqlPreSelect();
        string from = GenerateSqlMainFrom();
        string where = GenerateSqlPreAutoWhere(Operator, OpeCd, RDway);
        string order = GenerateSqlOrderBy();

        return GenerateSql(select, from, where, order);
    }


    /// <summary>
    /// メインＳＱＬ生成
    /// SQLの組み立てを実施する
    /// </summary>
    /// <param name="OpeCd">ｵﾍﾟﾚｰﾀ</param>
    /// <param name="RDway">送信要求識別</param>
    /// <param name="VslCode">本船ｺｰﾄﾞ</param>
    /// <param name="VoyCtrl">Voy管理番号</param>
    /// <param name="ResendFlg">再送フラグ</param>
    /// <returns>生成したSQL</returns>
    private string GeneratePreManualSql(string Operator, string OpeCd, string RDway, string VslCode, string VoyCtrl, string ResendFlg)
    {

        string select = GenerateSqlPreSelect();
        string from = GenerateSqlMainFrom();
        string where = GenerateSqlPreManualWhere(Operator, OpeCd, RDway, VslCode, VoyCtrl, ResendFlg);
        string order = GenerateSqlOrderBy();

        return GenerateSql(select, from, where, order);
    }

    /// <summary>
    /// メインＳＱＬ生成
    /// SQLの組み立てを実施する
    /// </summary>
    /// <param name="select">ｵﾍﾟﾚｰﾀ</param>
    /// <param name="from"></param>
    /// <param name="where"></param>
    /// <param name="order"></param>
    /// <returns>生成したSQL</returns>
    private string GenerateSql(string select, string from, string where, string order)
    {
        var strSQL = new StringBuilder();
        {
            StringBuilder sb = strSQL;
            sb.Length = 0;
            sb.Append(select);
            sb.Append(from);
            sb.Append(where);
            sb.Append(order);
        }
        return strSQL.ToString();
    }


    /// <summary>
    /// 補完処理
    /// </summary>
    /// <returns></returns>
    private string SpacePad(string _Word, int _Len)
    {
        string StrWrd = "";
        if (_Word.Trim().Length > _Len)
            StrWrd = _Word.Substring(0, _Len);
        else
            StrWrd = _Word;
        return String.Format($"{{0, -{_Len}}}", StrWrd);
    }

    /// <summary>
    /// 補完処理
    /// </summary>
    /// <returns></returns>
    private void AddTxtFixLen(StringBuilder sb, int _Len, string _Word)
    {
        sb.Append(SpacePad(_Word, _Len));

    }
    /// <summary>
    /// ヘッダ作成処理
    /// </summary>
    /// <param name="_pe">送信処理引数</param>
    /// <param name="itemRow">送信データ</param>
    /// <param name="_drMstms">送信処理マスタ</param>
    /// <returns>ヘッダ文字列</returns>
    private string CreateFileHeader(ParamExt _pe, DataRow itemRow, DataRow _drMstms)
    {
        // ----------------------
        // ヘッダレコード部
        // ----------------------
        var strHedder = new StringBuilder();
        StringBuilder sb = strHedder;
        sb.Length = 0;
        string _tmpStr = "";
        
        //1.RecType
        AddTxtFixLen(sb, 3, "HDR");
        //2.DataType
        AddTxtFixLen(sb, 6, _drMstms["EDIDataType"].ToString());
        //3.DataFlg
        if (itemRow["ACTCODE"].ToString() == "IDS")
        {
            _tmpStr = "A";
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = "D";
        }
        else
        {
            _tmpStr = "";
        }
        
        AddTxtFixLen(sb, 1, _tmpStr);
        //4.Data Entry Terminal Code
        AddTxtFixLen(sb, 5, "ROKKO");
        //5.VslCode
         if (String.IsNullOrEmpty(itemRow["EVSLCODE"].ToString().Trim()))
        {
            AddTxtFixLen(sb, 10, itemRow["VSLCODE"].ToString()); 
        }   
        else
        {
            AddTxtFixLen(sb, 10, itemRow["EVSLCODE"].ToString()); 
        }
        //6.VesselName
        AddTxtFixLen(sb, 17, itemRow["MVFULLNAME"].ToString());
        //7.Callsign
        AddTxtFixLen(sb, 9, itemRow["CALLSIGN"].ToString());
        //8.Carrier Code
        _tmpStr = GetEline(itemRow["VSLLINE"].ToString(), itemRow["VSLLINE"].ToString());
        AddTxtFixLen(sb, 4, _tmpStr);
        //9.Port Code
        AddTxtFixLen(sb, 7, "JPUKB");
        //10.Next Port Code
        AddTxtFixLen(sb, 7, "");
        //11.VoyCtrl
        AddTxtFixLen(sb, 7, itemRow["IMVOYAGE"].ToString());
        AddTxtFixLen(sb, 1, "0");
        AddTxtFixLen(sb, 2, "");
        AddTxtFixLen(sb, 25, "");
        //12.ImpVoyage 
        AddTxtFixLen(sb, 35, itemRow["IMVOYAGE"].ToString());
        //13.ExpVoyage 
        AddTxtFixLen(sb, 16, itemRow["EXVOYAGE"].ToString());
        //14.OpeCode
        _tmpStr = GetEline(_drMstms["LineCode"].ToString(), itemRow["CNTNRLINE"].ToString());
        AddTxtFixLen(sb, 13, _tmpStr);
        //15.OpeName
        AddTxtFixLen(sb, 35, itemRow["MLNameShort"].ToString());
        //16.SndSys
        if (itemRow["ACTCODE"].ToString() == "IDS" )
        {
            _tmpStr = "VP";
        }
        else
        {
            _tmpStr = "";
        }
        AddTxtFixLen(sb, 8, _tmpStr);
        //17.RecSys
        if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = "VP";
        }
        else
        {
            _tmpStr = "";
        }
        AddTxtFixLen(sb, 8, _tmpStr);
        //18.Arrival Date
        AddTxtFixLen(sb, 12, "");
        //strStowageHdr = strStowageHdr & GFncMakeTxtFixLen(.strArrivalDate, 12)
        //19.Estimate Arrival Date
        AddTxtFixLen(sb, 12, "");
        //strStowageHdr = strStowageHdr & GFncMakeTxtFixLen(.strEstimateArrivalDate, 12)
        //20.Depature Date
        _tmpStr = itemRow["ATD"].ToString();
        if(_tmpStr == null)
        {
            _tmpStr = itemRow["ETD"].ToString();
        }
        AddTxtFixLen(sb, 12, _tmpStr);
        //strStowageHdr = strStowageHdr & GFncMakeTxtFixLen(.strDepatureDate, 12)
        //21.GenTime
        AddTxtFixLen(sb, 12, DateTime.Now.ToString("yyyyMMddHHmm"));
        
        return strHedder.ToString();
    }
    
    /// <summary>
    /// F1作成処理
    /// </summary>
    /// <param name="_pe">送信処理引数</param>
    /// <param name="itemRow">送信データ</param>
    /// <param name="_drMstms">送信処理マスタ</param>
    /// <returns>F1文字列</returns>
    private string CreateFL1(ParamExt _pe, DataRow itemRow, DataRow _drMstms)
    {
        DateTime dt = DateTime.Now;
        var strDetail = new StringBuilder();
        var sb = strDetail;
        sb.Length = 0;
        string _tmpStr = "";

        //1.RecType
        AddTxtFixLen(sb, 3, "FL1");
        //2.CntnrNo
        AddTxtFixLen(sb, 12, itemRow["CNTNRNO"].ToString());
        //3.CntnrSiz
        AddTxtFixLen(sb, 2, itemRow["CNTNRSIZ"].ToString());
        //4.CntnrHgh
        AddTxtFixLen(sb, 2, itemRow["CNTNRHGH"].ToString());
        //5.CntnrTyp
        if (String.IsNullOrEmpty(itemRow["SZTPHTCD"].ToString().Trim()))
        {
            AddTxtFixLen(sb, 5, GetESzTpHtCodeMS(itemRow));
        }   
        else
        {
            AddTxtFixLen(sb, 5, itemRow["SZTPHTCD"].ToString());
        }
        
        //6.CntnrTare
        AddTxtFixLen(sb, 7, "");
        //7.Material
        AddTxtFixLen(sb, 1, "");
        //8.ISOCode
        // ｺﾝﾃﾅISOｺｰﾄﾞ
        if (String.IsNullOrEmpty(itemRow["ISOCODE"].ToString().Trim()))
        {
            AddTxtFixLen(sb, 4, GetMSzTpHt(itemRow, "#####"));
        }   
        else
        {
            AddTxtFixLen(sb, 4, itemRow["ISOCODE"].ToString());
        }
        //9.OpeCode
        _tmpStr = GetEline(_drMstms["LineCode"].ToString(), itemRow["CNTNRLINE"].ToString());
        AddTxtFixLen(sb, 13, _tmpStr);
        //10.opeName
        AddTxtFixLen(sb, 35, itemRow["MLNameShort"].ToString());
        //11.FlatFoldFlg
        AddTxtFixLen(sb, 1, "");
        //12.BoeType
        AddTxtFixLen(sb, 2, "");
        //13.ntrAttrFlg
        //if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        //{
        //    _tmpStr = "D";
        //}
        //else if (itemRow["ACTCODE"].ToString() == "OLD" )
        //{
        //    _tmpStr = "L";
        //}
        //else
        //{
        //    _tmpStr = "";
        //}
        //AddTxtFixLen(sb, 1, _tmpStr);
        AddTxtFixLen(sb, 1, "");
        //14.RehandFlg
        AddTxtFixLen(sb, 1, "");
        //15.XIE
        //if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        //{
        //    _tmpStr = "I";
        //}
        //else if (itemRow["ACTCODE"].ToString() == "OLD" )
        //{
        //    _tmpStr = "X";
        //}
        //else
        //{
        //    _tmpStr = "";
        //}
        //AddTxtFixLen(sb, 1, _tmpStr);
        AddTxtFixLen(sb, 1, "");
        //16.BundlFlg
        AddTxtFixLen(sb, 1, itemRow["BUNDLFLG"].ToString());
        //17.BundlMain
        AddTxtFixLen(sb, 12, itemRow["BUNDLMAIN"].ToString());
        //18.Terminal
        //AddTxtFixLen(sb, 5, _drMstms["Terminal"].ToString());
        AddTxtFixLen(sb, 5, "");
        //19.OpeYardCd
        // 船社ﾔｰﾄﾞｺｰﾄﾞ(EDI用場所コード変換マスタ(三井倉庫用)参照)
        AddTxtFixLen(sb, 6, GetEPlaceCdConvMS(_drMstms, PlaceCode, itemRow, 6)); 
        
        //20.ExtYrdCd
        //if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        //{
        //    _tmpStr = itemRow["YLOCEXT"].ToString();
        //}
        //else if (itemRow["ACTCODE"].ToString() == "OLD" )
        //{
        //    _tmpStr = itemRow["OYLOCEXT"].ToString();
        //}
        //else
        //{
        //    _tmpStr = "";
        //}
        //AddTxtFixLen(sb, 8, _tmpStr);
        AddTxtFixLen(sb, 8, "");
        //21.VslClEx
        if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        {
            _tmpStr = itemRow["DVSLCLEX"].ToString();
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = itemRow["LVSLCLEX"].ToString();
        }
        else
        {
            _tmpStr = "";
        }
        AddTxtFixLen(sb, 7, _tmpStr);
        //22.VslClEx_viod
        AddTxtFixLen(sb, 7, "");
        //23.Void_Flg
        AddTxtFixLen(sb, 1, "");
        //24.LPortCd
        if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        {
            _tmpStr = GetEPortCode(itemRow["CNTNRLINE"].ToString(),itemRow["BLLPORTCD"].ToString());
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = GetEPortCode(itemRow["CNTNRLINE"].ToString(),itemRow["BKLPORTCD"].ToString());
        }
        else
        {
            _tmpStr = "";
        }
        AddTxtFixLen(sb, 7, _tmpStr);
        //25.DPortCd1
        if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        {
            _tmpStr = GetEPortCode(itemRow["CNTNRLINE"].ToString(),itemRow["BLDPORTCD"].ToString());
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = GetEPortCode(itemRow["CNTNRLINE"].ToString(),itemRow["BKDPORTCD1"].ToString());
        }
        else
        {
            _tmpStr = "";
        }
        AddTxtFixLen(sb, 7, _tmpStr);
        //26.DPortCd2
        AddTxtFixLen(sb, 7, "");
        //27.DPortCd3
        AddTxtFixLen(sb, 7, "");
        //28.FPortCd
        //if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        //{
        //    _tmpStr = itemRow["BLPOD"].ToString();
        //}
        //else if (itemRow["ACTCODE"].ToString() == "OLD" )
        //{
        //    _tmpStr = itemRow["BKPOD"].ToString();
        //}
        //else
        //{
        //    _tmpStr = "";
        //}
        //AddTxtFixLen(sb, 7, _tmpStr);
        AddTxtFixLen(sb, 7, "");
        //29.POR
        if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        {
            _tmpStr = GetEPortCode(itemRow["CNTNRLINE"].ToString(),itemRow["BLPOR"].ToString());
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = GetEPortCode(itemRow["CNTNRLINE"].ToString(),itemRow["BKPOR"].ToString());
        }
        else
        {
            _tmpStr = "";
        }
        AddTxtFixLen(sb, 7, _tmpStr);
        //30.DEL
        if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        {
            _tmpStr = GetEPortCode(itemRow["CNTNRLINE"].ToString(),itemRow["BLFDEST"].ToString());
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = GetEPortCode(itemRow["CNTNRLINE"].ToString(),itemRow["BKFDEST"].ToString());
        }
        else
        {
            _tmpStr = "";
        }
        AddTxtFixLen(sb, 7, _tmpStr);
        
        //31.POD Name
        AddTxtFixLen(sb, 35, "");
        //32.FDest
        AddTxtFixLen(sb, 7, "");
        //33.POL Name
        AddTxtFixLen(sb, 35, "");
        //34.DEL Name
        AddTxtFixLen(sb, 70, "");
        //35.BST
        //if (itemRow["ACTCODE"].ToString() == "IDS" )
        //{
        //    _tmpStr = "";
        //}
        //else if (itemRow["ACTCODE"].ToString() == "OLD" )
        //{
        //    _tmpStr = itemRow["BST"].ToString();
        //}
        //else
        //{
        //    _tmpStr = "";
        //}
        //AddTxtFixLen(sb, 4, _tmpStr);
        AddTxtFixLen(sb, 4, "");
        //36.BYD
        //if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        //{
        //    _tmpStr = itemRow["BYD"].ToString();
        //}
        //else if (itemRow["ACTCODE"].ToString() == "OLD" )
        //{
        //    _tmpStr = "";
        //}
        //else
        //{
        //    _tmpStr = "";
        //}
        //AddTxtFixLen(sb, 4, _tmpStr);
        AddTxtFixLen(sb, 4, "");
        //36.DSvcTyp
        if (itemRow["ACTCODE"].ToString() == "IDS" )
        {
            _tmpStr = itemRow["BLPODCOND"].ToString();
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = "";
        }
        else
        {
            _tmpStr = "";
        }
        
        if (!String.IsNullOrEmpty(_tmpStr.Trim()))
        {
            _tmpStr = _tmpStr.Substring(_tmpStr.Length - 1, 1); // 下一桁を設定
        }
        
        AddTxtFixLen(sb, 1, _tmpStr);
        //37.Lsvctyp
        if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        {
            _tmpStr = "";
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = itemRow["BKPORCON"].ToString();
        }
        else
        {
            _tmpStr = "";
        }
        if (!String.IsNullOrEmpty(_tmpStr.Trim()))
        {
            _tmpStr = _tmpStr.Substring(_tmpStr.Length - 1, 1); // 下一桁を設定
        }
        AddTxtFixLen(sb, 1, _tmpStr); // 下一桁を設定
        //38.SVslCode
        AddTxtFixLen(sb, 5, "");
        //39.SExpVoy
        AddTxtFixLen(sb, 12, "");
        //40.SVslDPort1
        AddTxtFixLen(sb, 7, "");
        //41.SVslDPort2
        AddTxtFixLen(sb, 7, "");
        //42.SVslBst
        AddTxtFixLen(sb, 4, "");
        //43.TrnspFlg
        //if (itemRow["XIE"].ToString() == "S" ) 
        //{
        //    _tmpStr = "1";
        //}
        //else
        //{
        //    _tmpStr = "";
        //}
        //AddTxtFixLen(sb, 1, _tmpStr);
        AddTxtFixLen(sb, 1, "");
        //44.Transhipment Port
        AddTxtFixLen(sb, 5, "");
        //45.Transhipment Port Name
        AddTxtFixLen(sb, 35, "");
        //46.LateRcvFlg
        AddTxtFixLen(sb, 1, "");
        //47.HotFlg
        AddTxtFixLen(sb, 1, "");
        //48.CoastFlg
        AddTxtFixLen(sb, 1, "");
        //49.CntnrStat
        if (String.IsNullOrEmpty(itemRow["MCSStatCd"].ToString().Trim()))
        {
            _tmpStr = GetEStatus(itemRow, "###");
        }   
        else
        {
            _tmpStr = itemRow["MCSStatCd"].ToString();
        }
        AddTxtFixLen(sb, 6, _tmpStr);
        
        //50.FullEmpty
        AddTxtFixLen(sb, 1, itemRow["FULLEMPTY"].ToString());
        //51.CntnrGW
        AddTxtFixLen(sb, 18, itemRow["CNTNRGW"].ToString().PadLeft(18, '0'));
        //52.CntnrWCls
        AddTxtFixLen(sb, 1, "");
        //53.CntnrMaxWt
        //if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        //{
        //    _tmpStr = "0";
        //}
        //else if (itemRow["ACTCODE"].ToString() == "OLD" )
        //{
        //    _tmpStr = itemRow["CNTNRMAXWT"].ToString();
        //}
        //else
        //{
        //    _tmpStr = "";
        //}
        //AddTxtFixLen(sb, 5, _tmpStr);
        AddTxtFixLen(sb, 5, "");
        //54.HndrInst1t
        if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        {
            _tmpStr = "";
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = itemRow["HNDLINST1"].ToString();
        }
        else
        {
            _tmpStr = "";
        }
        AddTxtFixLen(sb, 3, _tmpStr);
        //55.HndrInst2
        if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        {
            _tmpStr = "";
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = itemRow["HNDLINST2"].ToString();
        }
        else
        {
            _tmpStr = "";
        }
        AddTxtFixLen(sb, 3, _tmpStr);
        //56.HndrInst3
        if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        {
            _tmpStr = "";
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = itemRow["HNDLINST3"].ToString();
        }
        else
        {
            _tmpStr = "";
        }
        AddTxtFixLen(sb, 3, _tmpStr);
        //57.LodRmk1
        AddTxtFixLen(sb, 2, "");
        //58.LodRmk2
        AddTxtFixLen(sb, 2, "");
        //59.SndDmgFlg
        AddTxtFixLen(sb, 1, "");
        //60.RHO
        //AddTxtFixLen(sb, 3, itemRow["RHO"].ToString());
        AddTxtFixLen(sb, 3, "");
        //61.SetTemp
        AddTxtFixLen(sb, 7, itemRow["SETTEMP"].ToString().TrimEnd('.', '0')); // 小数点以下が".0"だった場合切り捨てる
        //62.TempLimU
        AddTxtFixLen(sb, 18, "");
        //63.TempLimL
        AddTxtFixLen(sb, 18, "");
        //64.VentMode
        //AddTxtFixLen(sb, 3, itemRow["VENTMODE"].ToString());
        AddTxtFixLen(sb, 3, "");
        //65.OvLengF
        AddTxtFixLen(sb, 4, itemRow["OVLENGF"].ToString().PadLeft(4, '0'));
        //66.OvLengA
        AddTxtFixLen(sb, 4, itemRow["OVLENGA"].ToString().PadLeft(4, '0'));
        //67.OvWidthR
        AddTxtFixLen(sb, 4, itemRow["OVWIDTHR"].ToString().PadLeft(4, '0'));
        //68.OvWidthL
        AddTxtFixLen(sb, 4, itemRow["OVWIDTHL"].ToString().PadLeft(4, '0'));
        //69.OvHeight
        AddTxtFixLen(sb, 4, itemRow["OVHEIGHT"].ToString().PadLeft(4, '0'));
        //70.ShoboFlg
        AddTxtFixLen(sb, 1, "");
        //71.SdwStwFlg
        AddTxtFixLen(sb, 1, "");
        //72.SrtIdntfy
        AddTxtFixLen(sb, 2, "");
        //73.RFWaterCool
        AddTxtFixLen(sb, 1, "");
        //74.RFVolt
        AddTxtFixLen(sb, 1, "");
        //75.RFDatLogr
        AddTxtFixLen(sb, 1, "");
        //76.InspTyp1
        AddTxtFixLen(sb, 1, "");
        //77.InspTyp2
        AddTxtFixLen(sb, 1, "");
        //78.InspTyp3
        AddTxtFixLen(sb, 1, "");
        //79.InspDate
        //if(itemRow["INSPESTDTS"].GetType() == typeof(System.DateTime))
        //{
        //    AddTxtFixLen(sb, 12, ((DateTime)itemRow["INSPESTDTS"]).ToString("yyyyMMdd"));
        //} else
        //{
        //    AddTxtFixLen(sb, 12, "");
        //}
        AddTxtFixLen(sb, 12, "");
        //80.Remark
        AddTxtFixLen(sb, 70, "");
        //81.Commodity
        AddTxtFixLen(sb, 16, "");
        //82.CstmFlg
        AddTxtFixLen(sb, 1, "");
        //83.BLNo
        if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        {
            //CHBL.ORGBLNO。ブランクの場合はCH.BLNO。
            if (!String.IsNullOrEmpty(itemRow["ORGBLNO"].ToString().Trim()))
            {
                _tmpStr = itemRow["ORGBLNO"].ToString();
            }
            else
            {
                _tmpStr = itemRow["BLNO"].ToString();
            }
            
            // ML.BLSCACCUTFLG='1'で、かつセットしようとするBL番号の頭４桁がSCACCODEに一致する場合は、
            // 頭４桁を取った値
            if (Equals(itemRow["BLSCACCUTFLG"].ToString(), "1")
                && Equals(_tmpStr.Substring(0, 4), _drMstms["SCACCode"].ToString().ToString().Trim()))
            {
                _tmpStr = _tmpStr.Substring(4);
            }
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD" )
        {
            _tmpStr = "";
        }
        else
        {
            _tmpStr = "";
        }
        
        AddTxtFixLen(sb, 35, _tmpStr);
        //84.BookingNo
        _tmpStr = "";
        if (itemRow["ACTCODE"].ToString() == "IDS")
        {
            _tmpStr = "";
        }
        else if (itemRow["ACTCODE"].ToString() == "OLD")
        {
            //但し、「ダミーブッキング」にチェックが入っている場合、BookingNoをセットしない。
            if (!String.IsNullOrEmpty(itemRow["BKDMYFLG"].ToString().Trim()))
                _tmpStr = "";
            else
                _tmpStr = itemRow["BOOKNO"].ToString();
        }
        else
        {
            _tmpStr = "";
        }

        AddTxtFixLen(sb, 35, _tmpStr);
        //85.SealNo
        AddTxtFixLen(sb, 16, itemRow["SEALNO"].ToString());
        //86.DcompFlg
        //if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        //{
        //    _tmpStr = "1";
        //}
        //else if (itemRow["ACTCODE"].ToString() == "OLD" )
        //{
        //    _tmpStr = "";
        //}
        //else
        //{
        //    _tmpStr = "";
        //}
        //AddTxtFixLen(sb, 1, _tmpStr);
        AddTxtFixLen(sb, 1, "");
        //87.LcompFlg
        //if (itemRow["ACTCODE"].ToString() == "IDS" ) 
        //{
        //    _tmpStr = "";
        //}
        //else if (itemRow["ACTCODE"].ToString() == "OLD" )
        //{
        //    _tmpStr = "1";
        //}
        //else
        //{
        //    _tmpStr = "";
        //}
        //AddTxtFixLen(sb, 1, _tmpStr);
        AddTxtFixLen(sb, 1, "");
        
        //88.Nationality Code
        AddTxtFixLen(sb, 2, "");
        //89.Trade Code
        AddTxtFixLen(sb, 10, "");
        //90.Trade
        AddTxtFixLen(sb, 35, "");
        //91.ETD Arrival Date
        AddTxtFixLen(sb, 8, "");
        //92.Sailing Date
        AddTxtFixLen(sb, 8, "");
        //93.Depart Port Code
        AddTxtFixLen(sb, 7, "");
        //94.Depart Port
        AddTxtFixLen(sb, 35, "");
        //95.Next Calling Port Code
        AddTxtFixLen(sb, 7, "");
        //96.Next Calling Port
        AddTxtFixLen(sb, 35, "");
        //97.OPT.DISCH PORT
        AddTxtFixLen(sb, 35, "");
        //98.Event Date/Time
        AddTxtFixLen(sb, 12,  ((DateTime)itemRow["ACTTIME"]).ToString("yyyyMMddHHmm"));
        //99.Facility code
        AddTxtFixLen(sb, 6, ""); 
        //100.voyage direction
        AddTxtFixLen(sb, 1, "");
        //101."Related place
        AddTxtFixLen(sb, 25, "");
        //102.No. of Package
        AddTxtFixLen(sb, 8, "");
        //103.Nature of Cargo Code
        AddTxtFixLen(sb, 3, "");
        //104.Equipment Status
        AddTxtFixLen(sb, 3, "");
        //105.Reference No.
        AddTxtFixLen(sb, 35, "");
        //106.Place/Port
        AddTxtFixLen(sb, 17, "");
        //107.Carrier Name
        //AddTxtFixLen(sb, 35, itemRow["FULLNAME"].ToString());
        AddTxtFixLen(sb, 35, "");
        //108.Activity date
        AddTxtFixLen(sb, 8, ((DateTime)itemRow["ACTTIME"]).ToString("yyyyMMdd"));
        //109.Activity time
        AddTxtFixLen(sb, 4, ((DateTime)itemRow["ACTTIME"]).ToString("HHmm"));
        
        return sb.ToString();
    }
    
    /// <summary>
    /// F2作成処理
    /// </summary>
    /// <param name="_pe">送信処理引数</param>
    /// <param name="itemRow">送信データ</param>
    /// <param name="_drMstms">送信処理マスタ</param>
    /// <returns>F2文字列</returns>
    private string CreateFL2(DGInfo _cntDg)
    {
        DateTime dt = DateTime.Now;
        var strDetail = new StringBuilder();
        var sb = strDetail;

        //1 RecType
        AddTxtFixLen(sb, 3, "FL2");
        //2 CntnrNo
        AddTxtFixLen(sb, 12, _cntDg.CntnrNo);
        //3 IMO
        AddTxtFixLen(sb, 7, _cntDg.IMO);
        //4 UNNo
        AddTxtFixLen(sb, 4, _cntDg.UNNo);
        //5 IMOPg
        AddTxtFixLen(sb, 7, "");
        //6 OthDGCd
        AddTxtFixLen(sb, 5, "");
        //7 Label
        AddTxtFixLen(sb, 32, "");
        //8 Flash Point
        AddTxtFixLen(sb, 5, "");
        //9 EMS No.
        AddTxtFixLen(sb, 6, "");
        //10 MFAG
        AddTxtFixLen(sb, 4, "");
        //11 "Hazard id. No.upper part"
        AddTxtFixLen(sb, 4, "");
        //12 "Substance id.No. lower part"
        AddTxtFixLen(sb, 4, "");
        //13 Type of damage
        AddTxtFixLen(sb, 35, "");
        //14 "Action request/notification"
        AddTxtFixLen(sb, 75, "");
        //15 Packing Group Code
        AddTxtFixLen(sb, 3, "");
        //16 "Dangerous GoodsLabel Marking"
        AddTxtFixLen(sb, 4, "");
        //17 Trem Card No.
        AddTxtFixLen(sb, 10, "");
        //18 Type of damage Code
        AddTxtFixLen(sb, 3, "");
        //19 Damage Area ID Code
        AddTxtFixLen(sb, 4, "");
        //20 Damage Area ID
        AddTxtFixLen(sb, 35, "");
        
        return sb.ToString();
    }

    /// <summary>
    /// 出力データ編集処理
    /// </summary>
    /// <param name="_pe">送信要求情報</param>
    /// <param name="ds">抽出ﾃﾞｰﾀﾘｽﾄ</param>
    /// <param name="_drMstms"></param>
    /// <param name="_SendFileName"></param>
    /// <param name="_completeList"></param>
    /// <returns></returns>
    private bool FileWrite(ParamExt _pe, DataSet ds, DataRow _drMstms, string _SendFolder, string _SendFileName, List<CompleteData> _completeList)
    {

        StreamWriter withBlock;
        System.IO.StreamWriter Writer = default(System.IO.StreamWriter);
        string SendFileName = "", TempFileName = "";
        string bfrCntnrLine = ""; // キーブレイク 船社
        string bfrActcode = "";   // キーブレイク 揚積
        string bfrVslcode = "";   // キーブレイク 本船
        string bfrVoyctrl = "";   // キーブレイク 航海次数
        string CtrlPath = "";
        bool FtpRet = default(bool); // FTP実行判定
        // FTP処理
        string FtpPath = Common.fgGetIni("EYM4", "EYM4DIR", "");
        // キーブレイク用変数

        int fileIdx = 1 ;
        try
        {
            //◇2023/04/07 暫定措置
            //// ファイルディレクトリ初期化 Outbound file cleaning ◇2022/10/31 Add
            //base.FileCleanup(_SendFileName, FtpPath, GetPgID);

            // tmpファイル名生成
            TempFileName = _SendFileName  + "-" + fileIdx.ToString() + ".tmp";

            // データファイル名生成
            SendFileName = _SendFileName + "-" + fileIdx.ToString() + ".snd";
            //DataPath = System.IO.Path.Combine(_SendFolder, SendFileName);

            CtrlPath = System.IO.Path.Combine(_SendFolder, SendFileName);
            Common.sgOutputLog(Common.LOGKBN_INFO, "ファイル作成:" + CtrlPath );
            Writer = new System.IO.StreamWriter(CtrlPath, false, Encoding.GetEncoding("Shift_JIS"));
            withBlock = Writer;
            // ----------------------
            // 【ﾍｯﾀﾞ】
            // ----------------------
            String strHeader = CreateFileHeader(_pe, ds.Tables[0].Rows[0],_drMstms); //1件目のデータを元にヘッダを作成
            withBlock.WriteLine(strHeader);
            
            foreach (DataRow itemRow in ds.Tables[0].Rows)
            {
            
               //揚積でデータを分ける
               if (!(bfrCntnrLine == ""
                    && bfrActcode == ""
                    && bfrVslcode == ""
                    && bfrVoyctrl == "") // 初期状態ではない
                    &&
                    (!(bfrCntnrLine == itemRow["CNTNRLINE"].ToString()
                    && bfrActcode == itemRow["ACTCODE"].ToString()
                    && bfrVslcode == itemRow["VSLCODE"].ToString()
                    && bfrVoyctrl == itemRow["VOYCTRL"].ToString()))) // キーブレイク発生
               {
                    // ----------------------
                    // 【終端】
                    // ----------------------
                    withBlock.WriteLine("DATAEND");
                    // ファイルクローズ
                    Writer.Close();
                    //◇2023/04/07 暫定措置
                    // FTP処理
                    //                    Common.sgOutputLog(Common.LOGKBN_INFO, "FTP送信 ファイルパス:" + CtrlPath + " FTPパス:" + FtpPath + " 送信後ファイル名:" + TempFileName);
                    //                    FtpRet = base.SendFileFtp(CtrlPath, FtpPath, TempFileName);
                    //                    // FTPエラー発生時、処理中断
                    //                    if (!FtpRet) break;
                    //                    Common.sgOutputLog(Common.LOGKBN_INFO, "FTP送信 ファイルパス:" + DataPath + " FTPパス:" + FtpPath + " 送信後ファイル名:" + SendFileName);
                    //                   FtpRet = base.SendFileFtp(DataPath, FtpPath, SendFileName);
                    //                    // FTPエラー発生時、処理中断
                    //                    if (!FtpRet) break;
                    FtpRet = true;
                    Common.sgOutputLog(Common.LOGKBN_INFO, "FTP送信 ファイルパス:" + CtrlPath + " FTPパス:" + FtpPath + " 送信後ファイル名:" + TempFileName);
                    if (base.SendFileFtp(CtrlPath, FtpPath, TempFileName))
                    {
                        //成功したなら拡張子を「tmp」から「snd」に変更する
                        Common.sgOutputLog(Common.LOGKBN_INFO, "FTPリネーム FTPパス:" + FtpPath + " リネーム前ファイル名:" + TempFileName + " リネーム後ファイル名:" + SendFileName);
                        FtpRet = base.RenameFileFtp(FtpPath, TempFileName, SendFileName);
                    }
                    else
                    {
                        FtpRet = false;
                    }

                    fileIdx++;
                    // tmpファイル名生成
                    TempFileName = _SendFileName  + "-" + fileIdx.ToString() + ".tmp";

                    // データファイル名生成
                    SendFileName = _SendFileName  + "-" + fileIdx.ToString() + ".snd";

                    CtrlPath = System.IO.Path.Combine(_SendFolder, SendFileName);
                    Common.sgOutputLog(Common.LOGKBN_INFO, "ファイル作成:" + CtrlPath );
                    Writer = new System.IO.StreamWriter(CtrlPath, false, Encoding.GetEncoding("Shift_JIS"));
                    withBlock = Writer;
                    // ----------------------
                    // 【ﾍｯﾀﾞ】
                    // ----------------------
                    strHeader = CreateFileHeader(_pe, itemRow, _drMstms);
                    withBlock.WriteLine(strHeader);
                }
                try
                {
                    // ----------------------
                    // 【F1:Container Format】
                    // ----------------------
                    // ファイルへの文字列出力処理
                    String strF1 = CreateFL1(_pe, itemRow, _drMstms);
                    withBlock.WriteLine(strF1);
                    // ----------------------
                    // 【F2:Dangerous Cargo Format】
                    // ----------------------
                    //var _cntDgList = _dgInfoList.AsEnumerable().Where(
                    //                        x => x.ActTime == ((DateTime)itemRow["ACTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff") 
                    //                          && x.ActCode == itemRow["ACTCODE"].ToString()
                    //                          && x.CntnrNo == itemRow["CNTNRNO"].ToString()).ToArray();
                    
                    var _cntDgList = GetCHistoryDGInfoList(_pe, itemRow);
                    foreach (var _cntDg in _cntDgList)
                    {
                        String strF2 = CreateFL2(_cntDg);
                        withBlock.WriteLine(strF2);
                    }
                    // 完了データリストにステータスをセット
                    var _completeData = new CompleteData();
                    _completeData.ActTime_D = ((DateTime)itemRow["ACTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff");
                    _completeData.ActCode = itemRow["ACTCODE"].ToString();
                    _completeData.CntNo = itemRow["CNTNRNO"].ToString();
                    _completeData.Status = Common.C_PROCFLG_SHORISUMI;
                    _completeList.Add(_completeData);
                    
                    // キーブレイク用変数に値をセット
                    bfrCntnrLine = itemRow["CNTNRLINE"].ToString(); //船社
                    bfrActcode = itemRow["ACTCODE"].ToString();   //揚積識別
                    bfrVslcode = itemRow["VSLCODE"].ToString();   //本船
                    bfrVoyctrl = itemRow["VOYCTRL"].ToString();   //航海時数
                    
                }
                catch (Exception ex)
                {
                    // ｼｽﾃﾑｴﾗｰ
                    Common.sgOutputLog(Common.LOGKBN_ERR, "[FileWriteでエラーが発生しました] " + ex.Message);
                    // 完了データリストにエラーステータスをセット
                    var _completeData = new CompleteData();
                    _completeData.ActTime_D = ((DateTime)itemRow["ACTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff");
                    _completeData.ActCode = itemRow["ACTCODE"].ToString();
                    _completeData.CntNo = itemRow["CNTNRNO"].ToString();
                    _completeData.Status = Common.C_PROCFLG_ERR;
                    _completeList.Add(_completeData);
                }
            }
            // ----------------------
            // 【終端】
            // ----------------------
            // FTP処理正常時
            if (FtpRet) withBlock.WriteLine("DATAEND");
            
            // ファイルクローズ
            Writer.Close();
            Common.sgOutputLog(Common.LOGKBN_INFO, "FTP送信 ファイルパス:" + CtrlPath + " FTPパス:" + FtpPath + " 送信後ファイル名:" + TempFileName);
            if (base.SendFileFtp(CtrlPath, FtpPath, TempFileName))
            {
                //成功したなら拡張子を「tmp」から「snd」に変更する
                Common.sgOutputLog(Common.LOGKBN_INFO, "FTPリネーム FTPパス:" + FtpPath + " リネーム前ファイル名:" + TempFileName + " リネーム後ファイル名:" + SendFileName);
                FtpRet = base.RenameFileFtp(FtpPath, TempFileName, SendFileName);
            }
            else
            {
                FtpRet = false;
            }
            //if (FtpRet)
            //{
            //    // FTP処理正常時
            //    Common.sgOutputLog(Common.LOGKBN_INFO, "FTP送信 ファイルパス:" + CtrlPath + " FTPパス:" + FtpPath + " 送信後ファイル名:" + TempFileName);
            //    FtpRet = base.SendFileFtp(CtrlPath, FtpPath, TempFileName);
            //}
            //if (FtpRet)
            //{
            //    // FTP処理正常時
            //    Common.sgOutputLog(Common.LOGKBN_INFO, "FTP送信 ファイルパス:" + DataPath + " FTPパス:" + FtpPath + " 送信後ファイル名:" + SendFileName);
            //    FtpRet = base.SendFileFtp(DataPath, FtpPath, SendFileName);
            //}

            //// FTP中エラーが発生した場合、実施前の状態に戻す ◇2022/10/31 Mod
            //// If an error occurs during FTP, return to the state before implementation
            //if (!FtpRet)
            //{
            //    Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[SendFileFtp]ファイル転送が正常に終了しておりません。");
            //    foreach (DataRow itemRow in ds.Tables[0].Rows)
            //    {
            //        // ステータス設定「未処理」
            //        var _completeData = new CompleteData();
            //        _completeData.ActTime_D = ((DateTime)itemRow["ACTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff");
            //        _completeData.ActCode = itemRow["ACTCODE"].ToString();
            //        _completeData.CntNo = itemRow["CNTNRNO"].ToString();
            //        _completeData.Status = string.Empty;
            //        _completeList.Add(_completeData);
            //    }
            //    // ファイルディレクトリ初期化 Outbound file cleaning
            //    base.FileCleanup(_SendFileName, FtpPath, GetPgID);

            //    return false;
            //}
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[FileWriteでエラーが発生しました] " + ex.Message);
            // 完了データリストにエラーステータスをセット
            // 全データをエラーにする
            foreach (DataRow itemRow in ds.Tables[0].Rows)
            {
                var _completeData = new CompleteData();
                _completeData.ActTime_D = ((DateTime)itemRow["ACTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff");
                _completeData.ActCode = itemRow["ACTCODE"].ToString();
                _completeData.CntNo = itemRow["CNTNRNO"].ToString();
                _completeData.Status = Common.C_PROCFLG_ERR;
                _completeList.Add(_completeData);
            }
            Common.sgOutputLog(Common.LOGKBN_ERR, "[FileWriteでエラーが発生しました] " + ex.Message);
            
            // エラー時、ファイル削除
            for(int i = 1; i <= fileIdx; i++)
            {
                TempFileName = _SendFileName + "-" + fileIdx.ToString() + ".tmp";
                SendFileName = _SendFileName + "-" + fileIdx.ToString() + ".snd";
                File.Delete(TempFileName);
                File.Delete(SendFileName);
            }
            Writer.Close();
            return false;
        }
        return true;
    }

    /// <summary>
    /// 中断処理
    /// </summary>
    /// <returns></returns>
    private void StopProcess(ParamExt _PrmData, DataSet _dataSet)
    {
        if (_dataSet != null)
        {
            // 全データをエラーにする
            foreach (DataRow itemRow in _dataSet.Tables[0].Rows)
            {
                var _completeData = new CompleteData();
                _completeData.ActTime_D = ((DateTime)itemRow["ACTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff");
                _completeData.ActCode = itemRow["ACTCODE"].ToString();
                _completeData.CntNo = itemRow["CNTNRNO"].ToString();
                _completeData.Status = Common.C_PROCFLG_ERR;
                UpdateEDISendFlg(_completeData.ActTime_D
                    , _completeData.ActCode, _completeData.CntNo, _completeData.Status);
            }
        }
        // ｹﾞｰﾄ搬出入EDI送信要求の処理中ｽﾃｰﾀｽを「ｴﾗｰ中断」に変更
        if (Equals(_PrmData.SndSchdule, "M"))
        {
            // 履歴の処理中ｽﾃｰﾀｽを「ｴﾗｰ中断」に変更
            var C_STR_ParamlExt = new ParamExt();
            C_STR_ParamlExt.Operator = _PrmData.Operator;
            C_STR_ParamlExt.SndSchdule = _PrmData.SndSchdule;
            C_STR_ParamlExt.ActiveTyp = _PrmData.ActiveTyp;
            C_STR_ParamlExt.CntnrLine = _PrmData.CntnrLine;
            C_STR_ParamlExt.InsTime = _PrmData.InsTime;
            C_STR_ParamlExt.VslCode = _PrmData.VslCode;//本船ｺｰﾄﾞ
            C_STR_ParamlExt.VoyCtrl =  _PrmData.VoyCtrl; //Voy管理番号
            
            UpdateDataVslDL(C_STR_ParamlExt, Common.C_PROCFLG_ERR);
        }

    }

    
    /// <summary>
    /// EDI用場所コード変換マスタ(三井倉庫用)エンティティ取得
    /// 名称を取得する
    /// </summary>
    /// <param name="_dr">ﾃﾞｰﾀﾘｽﾄ</param>
    /// <param name="_PlaceCd">場所ｺｰﾄﾞ</param>
    /// <param name="_Len">指定桁</param>
    /// <returns>名称</returns>
    private string GetEPlaceCdConvMS(DataRow _dr, string _PlaceCd, DataRow _itemRow, int _Len)
    {
        string GetEPlaceCdConvMS_Ret = "";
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
                withBlock.Append("  ISNULL(EPlaceCode,'') AS EPlaceCode");
                withBlock.Append(" FROM ePlaceCdConvMS");
                withBlock.Append(" WHERE LineCode = '"
                    + Common.fgReplaceSingleQuote(Common.fgNullToStr(_dr["LineCode"].ToString())).Trim() + "'");
                withBlock.Append(" AND Terminal = '"
                    + Common.fgReplaceSingleQuote(Common.fgNullToStr(_itemRow["TerminalMs"].ToString())).Trim() + "'");
                withBlock.Append(" AND PlaceCode = '"
                    + Common.fgReplaceSingleQuote(Common.fgNullToStr(_PlaceCd)).Trim() + "'");
                withBlock.Append(" AND EDITyp = 'V'");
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
                if(dsData.Tables[0].Rows[0]["EPlaceCode"].ToString().Length > _Len)
                    GetEPlaceCdConvMS_Ret = dsData.Tables[0].Rows[0]["EPlaceCode"].ToString().Substring(0, _Len);
                else
                    GetEPlaceCdConvMS_Ret = dsData.Tables[0].Rows[0]["EPlaceCode"].ToString();
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetEPlaceCdConvMSでエラーが発生しました] " + ex.Message);
            throw ex;
        }
        return GetEPlaceCdConvMS_Ret;
    }

    /// <summary>
    /// 港ｺｰﾄﾞエンティティ取得
    /// 名称を取得する
    /// </summary>
    /// <param name="_StrCode">港ｺｰﾄﾞ</param>
    /// <returns>SCACｺｰﾄﾞ</returns>
    private string GetMPortCode(string _StrCode)
    {
        string GetMPortCode_Ret = "";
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
                withBlock.Append(" WHERE PortCode = '" + Common.fgReplaceSingleQuote(_StrCode).Trim() + "'");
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
            } else {
                // データが取得できない場合そのままコードをセットする。
                GetMPortCode_Ret = _StrCode;
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetMPortCodeでエラーが発生しました] " + ex.Message);
            throw ex;
        }
        return GetMPortCode_Ret;
    }


    /// <summary>
    /// 船社別ポートｺｰﾄﾞ取得
    /// </summary>
    /// <returns></returns>
    private string GetEPortCode(string _CntnrOpe, string _portCode)
    {   

        string GetEPortCode_Ret = "";
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            if (String.IsNullOrEmpty(_CntnrOpe.Trim())) return GetEPortCode_Ret;
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append("SELECT ");
                withBlock.Append("  APortCode   "); // 船社別港ｺｰﾄﾞ
                withBlock.Append("  , AFullName "); // 変換用名称 
                withBlock.Append("FROM ");
                withBlock.Append("  ePortCode ");
                withBlock.Append("WHERE ");
                withBlock.Append("  LineCode = '"+ Common.fgReplaceSingleQuote(Common.fgNullToStr(_CntnrOpe).Trim()) + "'");
                withBlock.Append("  AND PortCode = '"+ Common.fgReplaceSingleQuote(Common.fgNullToStr(_portCode).Trim()) + "'");
                withBlock.Append("ORDER BY ");
                withBlock.Append("  MainCdFlg  ");
                withBlock.Append("  , APortCode ");
            }

            // データ取得(正常処理チェック)
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "ePortCode", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetEPortCode] eLineテーブルのデータ取得に失敗。");
                return GetEPortCode_Ret;
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count > 0)
            {
                // 単数件、複数件いずれも１レコード目
                DataRow row = dsData.Tables[0].Rows[0];
                GetEPortCode_Ret = row["APortCode"].ToString();
            } else {
                // データが取得できない場合そのままコードをセットする。
                GetEPortCode_Ret = _portCode;
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetEPortCodeでエラーが発生しました] " + ex.Message);
            throw ex;
        }
        return GetEPortCode_Ret;
    }
    
    
    /// <summary>
    /// 船社別ポートｺｰﾄﾞ取得
    /// </summary>
    /// <returns></returns>
    private string GetEStatus(DataRow dr, string _LineCode)
    {   

        string GetEStatus = "";
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            if (String.IsNullOrEmpty(_LineCode.Trim())) return GetEStatus;
            {
                /*
                本船揚積の場合、
                レコード抽出条件を、
                RedDelCls=U(揚げの場合), L(積の場合)
                ReqDelTyp=ブランク
                XIE=ブランク
                MngStat=ブランク
                CntnrLine=CH.CntnrLine
                に該当するレコードの
                StatusCdをセット。
                CntnrLine=CH.CntnrLineでは該当するレコードが無い場合、CntnrLine='###'に条件を変更し、
                該当するレコードのStatusCdをセット。*/
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append("SELECT ");
                withBlock.Append("   StatCd    "); // ステータスコード
                withBlock.Append("FROM ");
                withBlock.Append("  mCntnrActStatusConv ");
                withBlock.Append("WHERE ");
                switch (dr["ACTCODE"].ToString().Trim())
                {
                    case "IDS":
                        withBlock.Append("  RecDelCls = 'U'");
                        break;
                    case "OLD":
                        withBlock.Append("  RecDelCls = 'L'");
                        break;
                    default:
                        break;
                }
                withBlock.Append("  AND CntnrLine = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_LineCode )) + "'");
                withBlock.Append("  AND RecDelTyp = '' ");
                withBlock.Append("  AND XIE = '' ");
                withBlock.Append("  AND MngStat = '' ");
                withBlock.Append(" ORDER BY ");
                withBlock.Append("  CntnrLine, RecDelCls ");                
            }

            // データ取得(正常処理チェック)
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "StatCd", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetEStatus] eLineテーブルのデータ取得に失敗。");
                return GetEStatus;
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count > 0)
            {
                // 単数件、複数件いずれも１レコード目
                DataRow row = dsData.Tables[0].Rows[0];
                GetEStatus = row["StatCd"].ToString();
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetEStatusでエラーが発生しました] " + ex.Message);
            throw ex;
        }
        return GetEStatus;
    }

    /// <summary>
    /// 船社別ポートｺｰﾄﾞ取得
    /// </summary>
    /// <returns></returns>
    private string GetEPortName(string _CntnrOpe, string _portCode)
    {   

        string GetEPortName_Ret = "";
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            if (String.IsNullOrEmpty(_CntnrOpe.Trim())) return GetEPortName_Ret;
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append("SELECT ");
                withBlock.Append("  APortCode   "); // 船社別港ｺｰﾄﾞ
                withBlock.Append("  , AFullName "); // 変換用名称 
                withBlock.Append("FROM ");
                withBlock.Append("  ePortCode ");
                withBlock.Append("WHERE ");
                withBlock.Append("  LineCode = '"+ Common.fgReplaceSingleQuote(Common.fgNullToStr(_CntnrOpe).Trim()) + "'");
                withBlock.Append("  AND PortCode = '"+ Common.fgReplaceSingleQuote(Common.fgNullToStr(_portCode).Trim()) + "'");
                withBlock.Append("ORDER BY ");
                withBlock.Append("  MainCdFlg  ");
                withBlock.Append("  , APortCode ");
            }

            // データ取得(正常処理チェック)
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "ePortCode", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetEPortName] eLineテーブルのデータ取得に失敗。");
                return GetEPortName_Ret;
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count > 0)
            {
                // 単数件、複数件いずれも１レコード目
                DataRow row = dsData.Tables[0].Rows[0];
                GetEPortName_Ret = row["AFullName"].ToString();
            } else {
                // EPortNameが取得できない場合MPortから取得する。
                GetEPortName_Ret = GetMPortCode(_portCode);
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetEPortNameでエラーが発生しました] " + ex.Message);
            throw ex;
        }
        return GetEPortName_Ret;
    }

    /// <summary>
    /// 船社別取扱船社ｺｰﾄﾞ取得
    /// </summary>
    /// <param name="_CntnrOpe">ｺﾝﾃﾅｵﾍﾟﾚｰﾀ</param>
    /// <returns></returns>
    private string GetEline(string _LineCode, string _CntnrOpe)
    {   
        
        string GetEline_Ret = "";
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
                    + Common.fgReplaceSingleQuote(Common.fgNullToStr(_LineCode).Trim()) + "'");
                withBlock.Append(" AND CLineCode = '"
                    + Common.fgReplaceSingleQuote(Common.fgNullToStr(_CntnrOpe).Trim()) + "'");
                withBlock.Append(" AND LineCodeS = 'S'");
                withBlock.Append(" ORDER BY MainCdFlg DESC,BICSCAC"); // MainCdFlg=1優先のため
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
            else
            {
                GetEline_Ret = _CntnrOpe;
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetElineでエラーが発生しました] " + ex.Message);
            throw ex;
        }
        return GetEline_Ret;
    }

    /// <summary>
    /// ｻｲｽﾞﾀｲﾌﾟﾊｲﾄエンティティ取得
    /// </summary>
    /// <param name="dr">レコード情報</param>
    /// <param name="_IsoCode">ISOｺｰﾄﾞ</param>
    /// <returns></returns>
    private string GetMSzTpHt(DataRow dr, string _LineCode)
    {
        string GetMSzTpHt_Ret = "";
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = null;
        try
        {
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append(" SELECT");
                withBlock.Append("  ISOCode ");
                withBlock.Append(" FROM mSzTpHt ");
                withBlock.Append(" WHERE CntnrSiz = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(dr["CNTNRSIZ"].ToString())).Trim() + "'");
                withBlock.Append(" AND CntnrTyp = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(dr["CNTNRTYP"].ToString())).Trim() + "'");
                withBlock.Append(" AND CntnrHgh = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(dr["CNTNRHGH"].ToString())).Trim() + "'");
                withBlock.Append(" AND LineCode = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(_LineCode)).Trim() + "'");
            }

            // データ取得(正常処理チェック)
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "mSzTpHt", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetMSzTpHt] mSzTpHtテーブルのデータ取得に失敗。");
                return GetMSzTpHt_Ret;
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count != 0)
            {
                GetMSzTpHt_Ret = dsData.Tables[0].Rows[0]["ISOCode"].ToString();
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetMSzTpHtでエラーが発生しました] " + ex.Message);
            Common.sgOutputLog(Common.LOGKBN_ERR, ex.StackTrace);
            throw ex;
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
                
            withBlock.Append("  AND EDICtKbn = ''");

            withBlock.Append(" ORDER BY SzTpHtCd");

            // データ取得(正常処理チェック)
            if ((int)Common.fgSelectSQL(ref dsData, sbSQL.ToString(), "eSzTpHtCodeMS", Common.c_ConctSV.EDI, _DEBUG_) == (int)Common.c_DBRslt.Err)
            {
                // Failed to data acquisition
                Common.sgOutputLog(Common.LOGKBN_ERR, "[GetESzTpHtCodeMS] eSzTpHtCodeMSテーブルのデータ取得に失敗。");
            }
            // データが存在する場合 When data exists
            if (dsData.Tables[0].Rows.Count != 0)
            {
                GetESzTpHtCodeMS_Ret = dsData.Tables[0].Rows[0]["SZTPHTCD"].ToString();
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
    /// F2:Dangerous Cargo Format　データ取得処理
    /// </summary>
    /// <param name="_pe"></param>
    /// <param name="itemRow"></param>
    /// <returns></returns>
    private List<DGInfo> GetCHistoryDGInfoList(ParamExt _pe, DataRow itemRow)
    {
        DataSet dsDataDCF = null;
        // データ検索処理
        var _itemList = new List<DGInfo>();
        try
        {
            if (GetCHistoryDGInfo(ref dsDataDCF,  (DateTime)itemRow["ACTTIME"], itemRow["CNTNRNO"].ToString(),itemRow["ACTCODE"].ToString()))
            {
                if (dsDataDCF.Tables[0].Rows.Count != 0)
                {
                    foreach (DataRow dgRow in dsDataDCF.Tables[0].Rows)
                    {
                        var _item = new DGInfo();
                        _item.ActTime = ((DateTime)dgRow["ACTTIME"]).ToString("yyyy/MM/dd HH:mm:ss.fff");
                        _item.ActCode = dgRow["ActCode"].ToString();
                        _item.CntnrNo = dgRow["CntnrNo"].ToString();
                        _item.DSeqNo = dgRow["DSeqNo"].ToString();
                        _item.RHO = dgRow["RHO"].ToString();
                        _item.IMO = dgRow["IMO"].ToString();
                        _item.UNNo = dgRow["UNNo"].ToString();
                        _itemList.Add(_item);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            Common.sgOutputLog(Common.LOGKBN_ERR, "[GetCHistoryDGInfoでエラーが発生しました] " + ex.Message);
            throw ex;
        }
        return _itemList;
    }

    /// <summary>
    /// 危険品貨物情報取得
    /// 履歴危険品情報テーブルを参照しデータ取得
    /// </summary>
    /// <param name="_dataSet"></param>
    /// <param name="ActTime"></param>
    /// <param name="CntnrNo"></param>
    /// <param name="ActCode"></param>
    /// <returns></returns>
    private bool GetCHistoryDGInfo(ref DataSet _dataSet, DateTime ActTime, string CntnrNo, string ActCode )
    {
        bool GetDGInfo_Ret = default(bool);
        StringBuilder sbSQL = new StringBuilder();
        DataSet dsData = new DataSet();
        try
        {
            {
                var withBlock = sbSQL;
                withBlock.Length = 0;
                withBlock.Append("SELECT ");
                withBlock.Append("  CH.ActCode ");
                withBlock.Append("  , CH.CntnrNo ");
                withBlock.Append("  , CHDG.DSeqNo ");
                withBlock.Append("  , CH.RHO ");
                withBlock.Append("  , CHDG.IMO ");
                withBlock.Append("  , CHDG.UNNo ");
                withBlock.Append("  , CH.ActTime ");
                withBlock.Append("FROM ");
                withBlock.Append("  cHistory AS CH ");
                withBlock.Append("  JOIN CHISTORYDGINFO AS CHDG ");
                withBlock.Append("    ON CH.ActCode = CHDG.ActCode ");
                withBlock.Append("    AND CH.ActTime = CHDG.ActTime ");
                withBlock.Append("    AND CH.CntnrNo = CHDG.CntnrNo ");
                withBlock.Append("  LEFT JOIN CSCHEDULE AS CS ");
                withBlock.Append("    ON CH.VslCode = CS.VslCode ");
                withBlock.Append("    AND CH.VoyCtrl = CS.VoyCtrl ");
                withBlock.Append("  LEFT JOIN MLINE AS ML ");
                withBlock.Append("    ON CH.CntnrLine = ML.LineCode ");
                withBlock.Append("WHERE 0 = 0");
                withBlock.Append(" AND CH.ActCode = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(ActCode)).Trim() + "'");
                withBlock.Append(" AND CH.CntnrNo = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(CntnrNo)).Trim() + "'");
                withBlock.Append(" AND CH.ActTime = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(ActTime.ToString("yyyy/MM/dd HH:mm:ss.fff"))).Trim() + "'");
                withBlock.Append(" AND CH.RHO LIKE '%H%' ");
                //withBlock.Append(" AND CH.CntnrLine = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(OpeCd)).Trim() + "'");
                //withBlock.Append(" AND CH.VSLCODE = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(VslCode)).Trim() + "'");
                //withBlock.Append(" AND CH.VOYCTRL = '" + Common.fgReplaceSingleQuote(Common.fgNullToStr(VoyCtrl)).Trim() + "'");
                //switch (RDway)
                //{
                //    case "D":
                //        withBlock.Append("   AND CH.ActCode = 'IDS' ");
                //        break;
                //    case "L":
                //        withBlock.Append("   AND CH.ActCode = 'OLD' ");
                //        break;
                //    case "A":
                //        withBlock.Append("   AND CH.ActCode IN ('IDS','OLD') ");
                //        break;
                //    default:
                //     withBlock.Append("   AND CH.ActCode = 'OLD'  ");
                //        break;
                //}
                //withBlock.Append(" AND CH.XIE IN ('I','S','X') ");
                //withBlock.Append(" AND CH.CNCLFLG <> '1' ");
                //withBlock.Append(" AND CH.EDISENDFLG = 0 ");
                withBlock.Append(" ORDER BY CH.ActCode,CH.CntnrNo,CHDG.DSeqNo");
            }

            // データ取得(正常処理チェック)
            //Common.sgOutputSQLLog(0, "[GetMWSendData]" + sbSQL.ToString());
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
            throw ex;
        }
        return GetDGInfo_Ret;
    }

}

