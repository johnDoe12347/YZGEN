using System;
using System.Collections;
using System.Data;
using System.IO; // For File.GetCreationTime()
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
/// <summary>
/// 共通関数クラス（三井倉庫用）
/// </summary>

/// <remarks></remarks>
public class Common
{
    /// <summary>
    /// INIファイル読込み用API関数定義
    /// </summary>
    /// <param name="lpApplicationName"></param>
    /// <param name="lpKeyName"></param>
    /// <param name="lpDefault"></param>
    /// <param name="lpReturnedString"></param>
    /// <param name="nSize"></param>
    /// <param name="lpFileName"></param>
    /// <returns></returns>
    /// <remarks></remarks>
    // [DllImport("kernel32", EntryPoint = "GetPrivateProfileStringA")]
    // static extern int GetPrivateProfileString(string lpApplicationName, string lpKeyName, string lpDefault, string lpReturnedString, int nSize, string lpFileName);    // ' 初期設定ファイルより文字列の取得

    [DllImport("kernel32", EntryPoint = "GetPrivateProfileStringA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
    public static extern int GetPrivateProfileString(string lpApplicationName, string lpKeyName, string lpDefault, StringBuilder lpReturnedString, int nSize, string lpFileName);
    /// <summary>
    /// DEFAULTのINIファイル名
    /// </summary>
    /// <remarks></remarks>
    private const string C_INIFILENAME = "EDICOMMON.INI";


    // NMVB4API.TXTの内容で定義を差し替える。
    public const int NMAPI_NORMAL = 0;    // 正常終了
    public const string NMA_JOB_END_NORMAL = "00000";     // 正常終了

    // ☆☆☆ Modify 2015/01/20 Start M.Hayashi GATIUSへの戻り値対応(ｴﾗｰでも正常終了を返すようにする)
    // Public Const NMA_JOB_END_ABNORMAL As String = "A0001"   ' 異常正常終了

    public const string NMA_JOB_END_ABNORMAL = NMA_JOB_END_NORMAL;   // 異常正常終了

    // ☆☆☆ Modify 2015/01/20 Start M.Hayashi GATIUSへの戻り値対応 (ｴﾗｰでも正常終了を返すようにする)
    public const int NMA_GET_REPLACE = 1;         // ﾘﾌﾟﾚｰｽﾓｰﾄﾞで書き出します
    public const int NMA_GET_APPEND = 2;          // ｱﾍﾟﾝﾄﾞﾓｰﾄﾞで書き出します
    public const int NMA_PF_NO_MODE = 0;              // ﾓｰﾄﾞ指定なし
    public const int NMA_PF_PERMIT_EMPTY_FILE = 1;    // 空ﾌｧｲﾙ投入可能指定

    [DllImport("nm_api2.dll", EntryPoint = "NmbJobEntry")]
    static extern int WinNmbJobEntry(string szApName, string szMailboxName, StringBuilder szSNO, ref int ipDetal1, ref int ipDetal2, ref int ipDetal3);

    [DllImport("nm_api2.dll", EntryPoint = "NmeJobInitialize")]
    static extern int WinNmeJobInitialize(string szSNO, string szMailboxName, string szApName, ref int ipDetal1, ref int ipDetal2, ref int ipDetal3);

    [DllImport("nm_api2.dll", EntryPoint = "NmaJobEnd")]
    static extern int WinNmaJobEnd(string szSNO, string szJobStatus, ref int ipDetal1, ref int ipDetal2, ref int ipDetal3);

    [DllImport("nm_api2.dll", EntryPoint = "NmaGetUseFile")]
    static extern int WinNmaGetUseFile(string szSNO, string szUserFileName, int iMode, ref int ipDetal1, ref int ipDetal2, ref int ipDetal3);

    [DllImport("nm_api2.dll", EntryPoint = "NmaPutFile")]
    static extern int WinNmaPutFile(string szSNO, int iMode, string szLogicalFileName, string szDistinationMailboxName, string szUserFileName, ref int ipDetal1, ref int ipDetal2, ref int ipDetal3);


    // ☆☆☆ Modify 2014/08/02 Start M.Hayashi 水島CTMS対応
    // Public Shared c_FileName As String
    // Public Shared c_TokuteiPreFix As String
    // Public Shared c_TokuteiSeq As String
    // ☆☆☆
    public static string c_SNO;           // ｼｽﾃﾑ採番
    public static string c_MailboxName;   // ﾒｰﾙﾎﾞｯｸｽ名
    public static string c_ApName;        // ｱﾌﾟﾘｹｰｼｮﾝ名
    // ☆☆☆ Modify 2014/08/02 End   M.Hayashi 水島CTMS対応
    
    public static string c_MngKey1;
    public static string c_MngKey2;
    public static string c_MngKey3;
    public static string c_MngKey4;
    public static string c_MngKey5;
    public static SQLserver clsEDI;
    public static string c_ErrMsgCommonHeader = string.Empty;

    // 送受信ﾓｰﾄﾞ
    public static c_SndRecMode c_SndRec = c_SndRecMode.None;

    // ☆☆☆ Delete 2019/02/28 Start M.Hayashi 
    // ' EDI送受信バックアップフォルダ名
    // Public Shared c_NCSndRcvBupFolder As String = ""
    // ☆☆☆ Delete 2019/02/28 End   M.Hayashi 

    /// <summary>
    /// サービス実行端末のHOST名
    /// </summary>
    /// <remarks>DBの項目定義(UpdtTmnl)がChar(12)なので、念のため先頭12桁としておく</remarks>
    public static string MachineName = Strings.Left(Environment.MachineName, 12);
    public static string c_PgID = string.Empty;
    public static string c_PgName = string.Empty;

    /// <summary>
    /// EDI側の自動採番テーブルを制御する為に別トランザクションを発行したいので
    /// それ専用のコネクションを作る
    /// </summary>
    /// <remarks>MES EDI コンテナ情報メッセージテーブルSeqNo取得用に追加</remarks>
    private static SQLserver clsEDILock;

    // ☆☆☆ 2019/02/07 Ins.Start Y.Moriwake 通関フラグ更新要求ログの登録処理を追加
    // 通関フラグ更新要求ログのキーテーブル
    public static Hashtable c_CstmFlgUpdtLogTbl = new Hashtable();
    // ☆☆☆ 2019/02/07 Ins.End   Y.Moriwake 通関フラグ更新要求ログの登録処理を追加

    /// <summary>
    /// EDI DB SERVER INFO
    /// </summary>
    /// <remarks>EDICOMMON.INI から取得した値を保持する変数群</remarks>
    private static string C_EDI_SERVERNAME = "ACEBI2024\"MSSQL2017";
    private static string C_EDI_DBNAME = "EDI_20191226";
    private static string C_EDI_DBACCOUNT = string.Empty;
    private static string C_EDI_DBPASSWORD = string.Empty;
    private static string C_EDI_CONTIMEOUT = string.Empty;
    private static int C_EDI_CMDTIMEOUT = -1;

    /// <summary>
    /// LOG FOLDER PATH
    /// </summary>
    /// <remarks>EDICOMMON.INI から取得した値を保持する変数</remarks>

    public static string c_strLog = string.Empty;

    public static string C_PATH_SENDFOLDER = string.Empty;

    // ☆☆☆ Modify 2014/08/02 Start M.Hayashi 水島CTMS対応

    public static string C_PATH_RECVFOLDER = string.Empty;        // 受信ﾌｫﾙﾀﾞ

    public static string C_DISTINATIONMAILBOXNAME = string.Empty; // 使用ﾒｰﾙﾎﾞｯｸｽ名
    public static bool C_DEBUGMODE = false;                // ﾃﾞﾊﾞｯｸﾓｰﾄﾞ
    // ☆☆☆ Modify 2014/08/02 End   M.Hayashi 水島CTMS対応

    /// <summary>
    /// EDI利用者情報
    /// </summary>
    /// <remarks></remarks>
    public static string C_NacRiyouID = string.Empty; // EDI利用者コード

    public static string C_NacRiyouPW = string.Empty; // EDI利用者パスワード

    // ☆☆☆ Modify 2014/08/02 Start M.Hayashi 水島CTMS対応

    public static string C_SndMailBoxName = string.Empty; // EDI利用者パスワード

    // ☆☆☆ Modify 2014/08/02 End   M.Hayashi 水島CTMS対応
    
    public enum c_RoundType
    {

        RoundDown = 0     // 切捨て
        ,RoundUp = 1      // 切り上げ
        ,Round = 2        // 四捨五入
        ,RoundUpEx = 3    // 以降切り上げ
    }

    public enum c_DBRslt
    {
        OK = 0,
        NoRec = 1,
        Err = 2
    }

    public enum c_ConctSV
    {
        EDI = 0
    }

    public enum c_SaveMode
    {
        Insert = 0,
        Update = 1
    }
    public enum c_SndRecMode
    {
        None = 0    // なし         
        , Snd         // 送信
        , ReSnd       // 再送信
        , RcvGatius   // 受信(GATIUS)
        , RcvFolder   // 受信(ﾌｫﾙﾀﾞ監視)
        , ReRcv       // 再受信
    }

    public enum c_SendRecv
    {
        Send = 0        // 送信
        , Recv            // 受信
    }

    public enum c_FileOperate
    {
        Copy = 0    // ｺﾋﾟｰ
        , Move        // 移動
    }

    /// <summary>
    /// c_ConctSV Enum の例外値(自動採番ロジック用)
    /// </summary>
    /// <remarks></remarks>
    public const int C_ConctSV_FOR_LOCK = 2;

    /// <summary>
    /// EDI指示情報テーブル(nNcInstruct)のCmpFlg設定値
    /// </summary>
    /// <remarks></remarks>
    public const string C_PROCFLG_MISHORI = "";

    public const string C_PROCFLG_SHORISUMI = "1";

    public const string C_PROCFLG_ERR = "9";

    public const string C_PROCFLG_NOW = "0";  // 処理中
    public const string C_PROCFLG_KEIZOKU = "2";

    // ☆☆☆ Modify 2014/08/06 Start Muroyama 水島CTMS対応
    /// <summary>
    /// UpdtUserIdの設定値
    /// </summary>
    /// <remarks></remarks>
    public const string C_UPDTUSERID = "GATIUS";

    // ☆☆☆ Modify 2015/1/20 End   Muroyama 入庫前申請送信対応
    public const string LOGKBN_NRM = "N";
    public const string LOGKBN_ERR = "ERROR ";
    public const string LOGKBN_INFO = "INFOMATION ";
    public const string LOGKBN_LOG = "LOG ";
    // ☆☆☆ Modify 2014/11/20 End   Muroyama 入庫前申請送信対応

    // ☆☆☆ 2015/03/16 Ins.Start T.Tagashira 対応No.96 中谷、日通：DEM=チェック、上組：DEM=チェックなしで改造
    /// <summary>
    /// オペレーター：中谷
    /// </summary>
    /// <remarks></remarks>
    public const string OPERATOR_NAKATANI = "1";

    /// <summary>
    /// INIファイルよりデータ設定
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    public static bool GetIniSet()
    {
        bool GetIniSetRet = default(bool);
        try
        {
            GetIniSetRet = false;

            // EDI DB INFO をINIファイルから取得し、変数に格納する
            C_EDI_SERVERNAME = fgGetIni("EDI", "HOSTNAME","");
            C_EDI_DBNAME = fgGetIni("EDI", "DBNAME","");
            C_EDI_DBACCOUNT = fgGetIni("EDI", "ACCOUNT","");
            C_EDI_DBPASSWORD = fgGetIni("EDI", "PASSWORD","");
            C_EDI_CONTIMEOUT = fgGetIni("EDI", "CONTIMEOUT","");
            //using Convert.ToInt32() because Cannot implicitly convert type 'string' to 'int' in c#
            C_EDI_CMDTIMEOUT = Convert.ToInt32(fgGetIni("EDI", "CMDTIMEOUT",""));

            c_strLog = fgGetIni("PATH", "Log");
            C_PATH_SENDFOLDER = fgGetIni("PATH", "SND");
            // ☆☆☆ Modify 2014/08/02 Start M.Hayashi 水島CTMS対応
            if ((fgNullToStr(fgGetIni("DEBUG", "MODE")).Trim().ToUpper() ?? "") == "ON")
                C_DEBUGMODE = true;
            else
                C_DEBUGMODE = false;
            // ☆☆☆ Modify 2014/08/02 End   M.Hayashi 水島CTMS対応

            // INIからデータを取得できない場合
            //if (((fgNullToStr(C_EDI_SERVERNAME) ?? "") == (string.Empty ?? "")) | ((fgNullToStr(C_EDI_DBNAME) ?? "") == (string.Empty ?? "")) | ((fgNullToStr(C_EDI_DBACCOUNT) ?? "") == (string.Empty ?? "")) | ((fgNullToStr(C_EDI_DBPASSWORD) ?? "") == (string.Empty ?? "")) | ((fgNullToStr(C_EDI_CONTIMEOUT) ?? "") == (string.Empty ?? "")) | (Conversions.ToDouble(fgNullToStr(C_EDI_CMDTIMEOUT)) == (double)-1))
            //{
            //    sgOutputLog(LOGKBN_ERR, "[GetIniSet]INIファイル取得失敗" + Constants.vbCrLf);
            //    return GetIniSetRet;
            //}

            GetIniSetRet = true;
        }
        catch (Exception ex)
        {
            sgOutputLog(LOGKBN_ERR, "INIファイルよりデータ設定処理が発生しました。[GetIniSet][" + ex.Message + "]");
        }

        return GetIniSetRet;
    }

    /// <summary>
    /// INIファイル読込み
    /// </summary>
    /// <param name="strSection">セクション名</param>
    /// <param name="strEntry">エントリ名</param>
    /// <param name="strFileName">ファイルパス</param>
    /// <returns>取得した文字列</returns>
    /// <remarks></remarks>
    public static string fgGetIni(string strSection, string strEntry, string strFileName = null)
    {
        string fgGetIniRet = default(string);
        int intRetCd = default(int);                 // リターンコード
        //string strWork = default(string);                   // 文字列取得用ワーク
        const int C_MaxLen = 5000;        // 取得最大文字数
        StringBuilder sbFilePass = new StringBuilder();   // iniファイルパス

        try
        {
            fgGetIniRet = null;
            //not use only null condition becasue may be strFileName value is blak or string empty in c#
            if (strFileName == null || strFileName == "" || strFileName == string.Empty)
            {
                // INIファイル名の取得
                {
                    var withBlock = sbFilePass;
                    withBlock.Length = 0;
                    withBlock.Append(Application.StartupPath.ToString());
                    withBlock.Append(@"\");
                    withBlock.Append(C_INIFILENAME);
                }
            }
            else
            {
                var withBlock1 = sbFilePass;
                withBlock1.Length = 0;
                withBlock1.Append(strFileName);
            }

            //  strWork = Strings.Space(C_MaxLen);    // 文字列取得用ワークのクリア
            //not working GetPrivateProfileString function because can not use String.Space()
            StringBuilder strWork = new StringBuilder(C_MaxLen); // 文字列取得用ワークのクリア
            //var arglpDefault = " ";
            intRetCd = GetPrivateProfileString(strSection.Trim(), strEntry.Trim(), " ", strWork, C_MaxLen, sbFilePass.ToString());
            if (intRetCd > 0)
                fgGetIniRet = Strings.Left(strWork.ToString().Trim(), intRetCd).Trim();
        }
        catch (Exception ex)
        {
            // 親にエラーを返す
            throw ex;
        }

        return fgGetIniRet;
    }

    /// <summary>
    /// アプリケーションログの出力を行う。
    /// </summary>
    /// <param name="LogKbn">出力内容の区分</param>
    /// <param name="strMsg">ログ出力内容</param>
    /// <param name="strFilePath">(オプション)ファイルパス 未指定の場合はデフォルトの出力先を使用します。</param>
    /// <remarks>Added storage destination specification processing</remarks>
    public static void sgOutputLog(string LogKbn, string strMsg, string strFilePath = "")
    {
        string msg = strMsg;

        // ログ格納先設定
        sgGetDir(ref strFilePath);

        // ﾛｸﾞの種別を付加する
        switch (LogKbn)
        {
            case LOGKBN_NRM:
                {
                    msg = "" + msg;
                    break;
                }

            case LOGKBN_ERR:
                {
                    msg = "ERROR " + msg;
                    break;
                }

            case LOGKBN_INFO:
                {
                    msg = "INFOMATION " + msg;
                    break;
                }

            case LOGKBN_LOG:
                {
                    msg = "" + msg;
                    break;
                }
        }

        sgOutputLogMain(msg, false, strFilePath);
    }

    /// <summary>
    /// SQLログの出力を行う。
    /// </summary>
    /// <param name="SV"></param>
    /// <param name="strMsg"></param>
    /// <param name="strFilePath"></param>
    public static void sgOutputSQLLog(c_ConctSV SV, string strMsg, string strFilePath = "")
    {
        string msg;
        // ログ格納先設定
        sgGetDir(ref strFilePath);

        if ((int)SV == (int)c_ConctSV.EDI)
            msg = string.Format("[EDI] {0}", strMsg);
        else if ((int)SV == C_ConctSV_FOR_LOCK)
            msg = string.Format("[FOR_LOCK] {0}", strMsg);
        else
            // 想定外
            msg = string.Format("[不明] {0}", strMsg);

        sgOutputLogMain(msg, true, strFilePath);
    }

    private static void sgGetDir(ref string strFilePath)
    {
        // ログ格納先設定
        DateTime outputDate = DateAndTime.Now;
        strFilePath = c_strLog + @"\" + outputDate.ToString("yyyyMMdd");
    }

    /// -----------------------------------------------------------------------------
    /// <summary>
    /// ログ出力処理
    /// </summary>
    /// <param name="strMsg">ログ出力内容</param >
    /// <param name="strFilePath">ログファイル格納パス（省略時はアプリケーションパス）</param >
    /// <remarks></remarks>
    /// -----------------------------------------------------------------------------
    private static void sgOutputLogMain(string strMsg, bool bSQLFlg, string strFilePath = "")
    {
        StringBuilder sbLogPath = new StringBuilder();
        DateTime outputDate = DateAndTime.Now;

        // ログの格納パスの取得
        if (string.IsNullOrEmpty(strFilePath))
            strFilePath = Application.StartupPath.ToString() + @"\Log";

        // 90日超えのログファイルを削除
        sgDelErrLog(strFilePath);

        // 出力用フォルダが存在しない場合は作成する
        slMakeDir(strFilePath);

        // ファイルパスを作成
        sbLogPath.Append(strFilePath);
        if ((Strings.Right(strFilePath, 1) ?? "") != @"\")
            sbLogPath.Append(@"\");

        string fileNameTail = "";
        if (bSQLFlg)
            fileNameTail = "_SQL";
        sbLogPath.AppendFormat("{0}_{1}{2}.log", c_PgID, outputDate.ToString("yyyyMMdd"), fileNameTail);

        // 出力内容の設定
        string strOut = string.Format("{0}  |{1}", outputDate.ToString("yyyy/MM/dd HH:mm:ss.fff"), strMsg);

        // ログファイルの出力
        for (int retryCount = 1; retryCount <= 50; retryCount++)
        {
            try
            {
                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(sbLogPath.ToString(), true))
                {
                    writer.WriteLine(strOut);
                }

                return;
            }
            catch (Exception ex)
            {
                // リトライまでの待機時間
                System.Threading.Thread.Sleep(100);
            }
        }
    }

    /// -----------------------------------------------------------------------------
    /// <summary>
    /// エラーログファイル削除
    /// </summary>
    /// -----------------------------------------------------------------------------
    private static void sgDelErrLog(string strPath)
    {
        DateTime datDelDate = default(DateTime);
        string[] strFiles = default(string[]);
        //string strName = default(string);
        try
        {
            if (System.IO.Directory.Exists(strPath) == false)
                return;

            datDelDate = DateAndTime.Now.AddDays((double)-90);   // 90日間保持
            strFiles = System.IO.Directory.GetFiles(strPath, "*.log");

            //Modify 2020-01-03 Start EiPhyoMay
            //foreach (string strName in strFiles)
            //{
            //    if (System.IO.Path.GetFileNameWithoutExtension(strName).Trim().Length == 17)
            //    {
            //        //if (System.IO.Path.GetFileNameWithoutExtension(strName).Substring(9, 8) < datDelDate.ToString("yyyyMMdd"))   
            //        //change stantance because Operator '<' cannot be applied to operands of type 'string' and 'string' in c#

            //        
            //        if (string.Compare(System.IO.Path.GetFileNameWithoutExtension(strName).Substring(9, 8), datDelDate.ToString("yyyyMMdd"), StringComparison.OrdinalIgnoreCase) < 0)
            //            System.IO.File.Delete(strName);
            //        
            //    }
            //}
            //Modify 2020-01-03 End EiPhyoMay
        }
        catch (Exception ex)
        {
        }
    }

    /// -----------------------------------------------------------------------------
    /// <summary>
    /// フォルダ作成
    /// </summary>
    /// <param name="strPath">フォルダパス</param >
    /// -----------------------------------------------------------------------------
    public static void slMakeDir(string strPath)
    {
        string[] strFolders = default(string[]);
        StringBuilder sbWork = new StringBuilder();
        int intIdx = default(int);
        try
        {
            // 指定されたパスのフォルダがなければ作成する
            if (System.IO.Directory.Exists(strPath) == false)
            {
                strFolders = strPath.Split(Conversions.ToChar(@"\"));
                sbWork.Append(strFolders[0]);
                var loopTo = strFolders.Length - 1;
                for (intIdx = 1; intIdx <= loopTo; intIdx++)
                {
                    sbWork.Append(@"\");
                    sbWork.Append(strFolders[intIdx]);
                    if (System.IO.Directory.Exists(sbWork.ToString()) == false)
                        System.IO.Directory.CreateDirectory(sbWork.ToString());
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    /// <summary>
    /// DB接続
    /// </summary>
    /// <param name="SV">接続サーバ</param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static bool fgConnectDB(c_ConctSV SV)
    {
        return fgConnectDB(SV, true);
    }

    /// <summary>
    /// DB接続
    /// </summary>
    /// <param name="SV">接続サーバ</param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static bool fgConnectDB(c_ConctSV SV, bool bSQLLogOut)
    {
        try
        {
            if (bSQLLogOut)
                sgOutputSQLLog(SV, "OPEN");

            // DBコネクションオープン
            switch (SV)
            {
                case c_ConctSV.EDI:
                    {
                        clsEDI = new SQLserver(C_EDI_SERVERNAME, C_EDI_DBNAME, C_EDI_DBACCOUNT, C_EDI_DBPASSWORD, C_EDI_CONTIMEOUT, C_EDI_CMDTIMEOUT);
                        break;

                    }
                //change convert enum(c_ConctSV) because Cannot implicitly convert type 'int' to 'Common.c_ConctSV' in c#
                case (c_ConctSV)C_ConctSV_FOR_LOCK:
                    {
                        clsEDILock = new SQLserver(C_EDI_SERVERNAME, C_EDI_DBNAME, C_EDI_DBACCOUNT, C_EDI_DBPASSWORD, C_EDI_CONTIMEOUT, C_EDI_CMDTIMEOUT);
                        break;
                    }
            }

            return true;
        }
        catch (Exception ex)
        {
            sgOutputLog(LOGKBN_ERR, "SQLサーバ接続失敗" + Constants.vbCrLf + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// SELECT文発行
    /// </summary>
    /// <param name="SqlDtSet">データセット</param>
    /// <param name="mySQL">SQL文</param>
    /// <param name="myName">データセットの名前</param>
    /// <param name="SV">接続DB</param>
    /// <returns>c_DBRslt</returns>
    /// <remarks></remarks>
    public static c_DBRslt fgSelectSQL(ref DataSet SqlDtSet, string mySQL, string myName, c_ConctSV SV = c_ConctSV.EDI)
    {
        return fgSelectSQL(ref SqlDtSet, mySQL, myName, SV, true);
    }

    /// <summary>
    /// SELECT文発行
    /// </summary>
    /// <param name="SqlDtSet">データセット</param>
    /// <param name="mySQL">SQL文</param>
    /// <param name="myName">データセットの名前</param>
    /// <param name="SV">接続DB</param>
    /// <returns>c_DBRslt</returns>
    /// <remarks></remarks>
    public static c_DBRslt fgSelectSQL(ref DataSet SqlDtSet, string mySQL, string myName, c_ConctSV SV, bool bSQLLogOut)
    {
        try
        {
            if (bSQLLogOut)
                sgOutputSQLLog(SV, mySQL);

            switch (SV)
            {
                case c_ConctSV.EDI:
                    {
                        return (c_DBRslt)clsEDI.SelectSQL(ref SqlDtSet, mySQL, myName);
                    }
                //change convert enum(c_ConctSV) because Cannot implicitly convert type 'int' to 'Common.c_ConctSV' in c#
                case (c_ConctSV)C_ConctSV_FOR_LOCK:
                    {
                        return (c_DBRslt)clsEDILock.SelectSQL(ref SqlDtSet, mySQL, myName);
                    }
            }
        }
        catch (Exception ex)
        {
            sgOutputLog(LOGKBN_ERR, "Select文発行失敗" + Constants.vbCrLf + mySQL + Constants.vbCrLf + ex.Message);
            return c_DBRslt.Err;
        }

        return default(c_DBRslt);
    }

    /// <summary>
    /// 更新SQLの実行
    /// </summary>
    /// <param name="mySQL">SQL文</param>
    /// <param name="SV">接続DB</param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static bool fgExecSQL(string mySQL, c_ConctSV SV = c_ConctSV.EDI)
    {
        try
        {
            sgOutputSQLLog(SV, mySQL);

            switch (SV)
            {
                case c_ConctSV.EDI:
                    {
                        clsEDI.ExecSQL(mySQL);
                        break;
                    }
                //change convert enum(c_ConctSV) because Cannot implicitly convert type 'int' to 'Common.c_ConctSV' in c#
                case (c_ConctSV)C_ConctSV_FOR_LOCK:
                    {
                        clsEDILock.ExecSQL(mySQL);
                        break;
                    }
            }
            return true;
        }
        catch (Exception ex)
        {
            sgOutputLog(LOGKBN_ERR, "DB更新失敗" + Constants.vbCrLf + mySQL + Constants.vbCrLf + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// 更新SQLの実行
    /// </summary>
    /// <param name="mySQL">SQL文</param>
    /// <param name="SV">接続DB</param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static bool fgExecSQLTrans(string mySQL, c_ConctSV SV = c_ConctSV.EDI)
    {
        try
        {
            sgOutputSQLLog(SV, mySQL);

            switch (SV)
            {
                case c_ConctSV.EDI:
                    {
                        clsEDI.ExecSQLTrans(mySQL);
                        break;
                    }
                //change convert enum(c_ConctSV) because Cannot implicitly convert type 'int' to 'Common.c_ConctSV' in c#
                case (c_ConctSV)C_ConctSV_FOR_LOCK:
                    {
                        clsEDILock.ExecSQLTrans(mySQL);
                        break;
                    }
            }
            return true;
        }
        catch (Exception ex)
        {
            sgOutputLog(LOGKBN_ERR, "DB更新失敗" + Constants.vbCrLf + mySQL + Constants.vbCrLf + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// DBクローズ
    /// </summary>
    /// <param name="SV">接続DB</param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static bool fgCloseDB(c_ConctSV SV)
    {
        return fgCloseDB(SV, true);
    }

    /// <summary>
    /// DBクローズ
    /// </summary>
    /// <param name="SV">接続DB</param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static bool fgCloseDB(c_ConctSV SV, bool bSQLLogOut)
    {
        try
        {
            if (bSQLLogOut)
                sgOutputSQLLog(SV, "CLOSE");

            switch (SV)
            {
                case c_ConctSV.EDI:
                    {
                        clsEDI.CloseDB();
                        break;
                    }
                //change convert enum(c_ConctSV) because Cannot implicitly convert type 'int' to 'Common.c_ConctSV' in c#
                case (c_ConctSV)C_ConctSV_FOR_LOCK:
                    {
                        clsEDILock.CloseDB();
                        break;
                    }
            }
            return true;
        }
        catch (Exception ex)
        {
            sgOutputLog(LOGKBN_ERR, "DBクローズ失敗" + Constants.vbCrLf + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// トランザクション開始
    /// </summary>
    /// <param name="SV">接続DB</param>
    /// <remarks></remarks>
    public static void fgBiginTrans(c_ConctSV SV = c_ConctSV.EDI)
    {
        sgOutputSQLLog(SV, "BEGIN TRANSACTION");

        switch (SV)
        {
            case c_ConctSV.EDI:
                {
                    clsEDI.BiginTrans();
                    break;
                }
            //change convert enum(c_ConctSV) because Cannot implicitly convert type 'int' to 'Common.c_ConctSV' in c#
            case (c_ConctSV)C_ConctSV_FOR_LOCK:
                {
                    clsEDILock.BiginTrans();
                    break;
                }
        }
    }

    /// <summary>
    /// コミット
    /// </summary>
    /// <param name="SV">接続DB</param>
    /// <remarks></remarks>
    public static void fgCommitTrans(c_ConctSV SV = c_ConctSV.EDI)
    {
        sgOutputSQLLog(SV, "COMMIT");
        switch (SV)
        {
            case c_ConctSV.EDI:
                {
                    clsEDI.CommitTrans();
                    break;
                }
            //change convert enum(c_ConctSV) because Cannot implicitly convert type 'int' to 'Common.c_ConctSV' in c#
            case (c_ConctSV)C_ConctSV_FOR_LOCK:
                {
                    clsEDILock.CommitTrans();
                    break;
                }
        }
    }

    /// <summary>
    /// ロールバック
    /// </summary>
    /// <param name="SV">接続DB</param>
    /// <remarks></remarks>
    public static void fgRoleBackTrans(c_ConctSV SV = c_ConctSV.EDI)
    {
        sgOutputSQLLog(SV, "ROLLBACK");

        switch (SV)
        {
            case c_ConctSV.EDI:
                {
                    if (!(clsEDI == null))
                        clsEDI.RoleBackTrans();
                    break;
                }

            case (c_ConctSV)C_ConctSV_FOR_LOCK:
                {
                    if (!(clsEDILock == null))
                        clsEDILock.RoleBackTrans();
                    break;
                }
        }
    }

    /// <summary>
    /// fgSQLEncode
    /// </summary>
    /// <param name="strSQL"></param>
    /// <returns></returns>
    public static string fgSQLEncode(object strSQL)
    {
        //using ToString() because Cannot Convert from 'object' to 'string' in c#
        return Strings.Replace(strSQL.ToString(), "'", "''");
    }

    /// -----------------------------------------------------------------------------
    /// <summary>
    /// Null文字列を""にして返す
    /// </summary>
    /// <param name="objString">変換対象オブジェクト</param >
    /// <remarks>変換後文字列</remarks>
    /// -----------------------------------------------------------------------------
    public static string fgNullToStr(object objString)
    {
        try
        {
            // オブジェクトをチェック
            if (Information.IsDBNull(objString) == true)
                // NULLの場合、空文字を返す
                return "";
            else if (Information.IsNothing(objString) == true)
                // Nothingの場合、空文字を返す
                return "";
            else
                // その他の場合、Stringに型変換して返す
                return Convert.ToString(objString).Trim();
        }
        catch (Exception ex)
        {
            // 親にエラーを返す
            throw ex;
        }
    }

    /// -----------------------------------------------------------------------------
    /// <summary>
    /// '→''変換
    /// </summary>
    /// <param name="strInText">変換する文字列</param >
    /// <remarks> 変換後の文字列</remarks>
    /// <history>
    /// [Konagawa]  2006/10/20	Created
    /// </history>
    /// -----------------------------------------------------------------------------
    public static string fgReplaceSingleQuote(string strInText)
    {
        try
        {
            // "'"を"''"に置き換える
            return strInText.Replace("'", "''");
        }
        catch (Exception ex)
        {
            // 親にエラーを返す
            throw ex;
        }
    }

    /// <summary>
    /// ﾊﾞｯﾁ型ｱﾌﾟﾘｹｰｼｮﾝのｼﾞｮﾌﾞ登録を行います
    /// </summary>
    /// <param name="ApName">ｱﾌﾟﾘｹｰｼｮﾝ名</param>
    /// <param name="MailboxName">ｱﾌﾟﾘｹｰｼｮﾝが定義されているﾒｰﾙﾎﾞｯｸｽ名</param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static bool fgNmbJobEntry(string ApName, string MailboxName)
    {
        try
        {

            // ﾃﾞﾊﾞｯｸﾞﾓｰﾄﾞのときは処理しない
            if (C_DEBUGMODE)
                return true;

            int ipDetal1 = 0;
            int ipDetal2 = 0;
            int ipDetal3 = 0;

            StringBuilder sNo = new StringBuilder();

            // ｼﾞｮﾌﾞ登録
            // sgOutputLog(LOGKBN_ERR, "[fgNmbJobEntry]ｼﾞｮﾌﾞ登録 " & ApName & " " & MailboxName & " " & c_SNO & vbCrLf)
            int rtn = WinNmbJobEntry(ApName, MailboxName, sNo, ref ipDetal1, ref ipDetal2, ref ipDetal3);
            if (rtn != NMAPI_NORMAL)
            {
                sgOutputLog(LOGKBN_ERR, "[fgNmbJobEntry]ｼﾞｮﾌﾞ登録 ｴﾗｰ[" + rtn.ToString() + "]" + Constants.vbCrLf);
                return false;
            }

            c_SNO = sNo.ToString();

            return true;
        }
        catch (Exception ex)
        {
            sgOutputLog(LOGKBN_ERR, "GATIUS関連処理で例外処理が発生しました。[fgNmbJobEntry][" + ex.Message + "]");
            throw ex;
        }
    }

    /// <summary>
    /// 起動型ｱﾌﾟﾘｹｰｼｮﾝ実行時の初期設定を行います
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    public static bool fgNmeJobInitialize()
    {
        try
        {
            // ﾃﾞﾊﾞｯｸﾞﾓｰﾄﾞのときは処理しない
            if (C_DEBUGMODE)
                return true;

            int ipDetal1 = 0;
            int ipDetal2 = 0;
            int ipDetal3 = 0;

            // 初期設定
            // sgOutputLog(LOGKBN_ERR, "[fgNmeJobInitialize]初期設定 " & c_SNO & " " & c_MailboxName & " " & c_ApName & vbCrLf)
            int rtn = WinNmeJobInitialize(c_SNO, c_MailboxName, c_ApName, ref ipDetal1, ref ipDetal2, ref ipDetal3);
            if (rtn != NMAPI_NORMAL)
            {
                sgOutputLog(LOGKBN_ERR, "[fgNmeJobInitialize]初期設定 ｴﾗｰ[" + rtn.ToString() + "]" + Constants.vbCrLf);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            sgOutputLog(LOGKBN_ERR, "GATIUS関連処理で例外処理が発生しました。[fgNmeJobInitialize][" + ex.Message + "]");
            throw ex;
        }
    }

    /// <summary>
    /// ｼﾞｮﾌﾞの終了をNISMAILに通知します
    /// </summary>
    /// <returns></returns>
    /// <param name="JobStatus">ｼﾞｮﾌﾞの終了状態</param>
    /// <remarks></remarks>
    public static bool fgNmaJobEnd(string JobStatus)
    {
        try
        {

            // ﾃﾞﾊﾞｯｸﾞﾓｰﾄﾞのときは処理しない
            if (C_DEBUGMODE)
                return true;

            int ipDetal1 = 0;
            int ipDetal2 = 0;
            int ipDetal3 = 0;

            // ｼﾞｮﾌﾞの終了を通知する
            // sgOutputLog(LOGKBN_ERR, "[fgNmaJobEnd]ｼﾞｮﾌﾞの終了を通知する " & c_SNO & " " & JobStatus & vbCrLf)
            int rtn = WinNmaJobEnd(c_SNO, JobStatus, ref ipDetal1, ref ipDetal2, ref ipDetal3);
            if (rtn != NMAPI_NORMAL)
            {
                sgOutputLog(LOGKBN_ERR, "[fgNmaJobEnd]ｼﾞｮﾌﾞの終了を通知する ｴﾗｰ[" + rtn.ToString() + "]" + Constants.vbCrLf);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            sgOutputLog(LOGKBN_ERR, "GATIUS関連処理で例外処理が発生しました。[fgNmaJobEnd][" + ex.Message + "]");
            throw ex;
        }
    }

    /// <summary>
    /// 使用ﾒｰﾙﾎﾞｯｸｽに届いているﾌｧｲﾙを、任意に指定したﾃﾝﾎﾟﾗﾘﾌｧｲﾙに書き出します
    /// </summary>
    /// <param name="UserFileName">ﾃﾝﾎﾟﾗﾘﾌｧｲﾙ名</param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static bool fgNmaGetUseFile(string UserFileName)
    {
        try
        {

            // ﾃﾞﾊﾞｯｸﾞﾓｰﾄﾞのときは処理しない
            if (C_DEBUGMODE)
                return true;

            int ipDetal1 = 0;
            int ipDetal2 = 0;
            int ipDetal3 = 0;

            // ﾃﾝﾎﾟﾗﾘﾌｧｲﾙに書き出す
            // sgOutputLog(LOGKBN_ERR, "[fgNmaGetUseFile]ﾃﾝﾎﾟﾗﾘﾌｧｲﾙに書き出す " & c_SNO & " " & UserFileName & " " & NMA_GET_REPLACE & vbCrLf)
            int rtn = WinNmaGetUseFile(c_SNO, UserFileName, NMA_GET_REPLACE, ref ipDetal1, ref ipDetal2, ref ipDetal3);
            if (rtn != NMAPI_NORMAL)
            {
                sgOutputLog(LOGKBN_ERR, "[fgNmaGetUseFile]ﾃﾝﾎﾟﾗﾘﾌｧｲﾙに書き出す ｴﾗｰ[" + rtn.ToString() + "]" + Constants.vbCrLf);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            sgOutputLog(LOGKBN_ERR, "GATIUS関連処理で例外処理が発生しました。[fgNmaGetUseFile][" + ex.Message + "]");
            throw ex;
        }
    }

    /// <summary>
    /// 文字列取得
    /// </summary>
    /// <param name="str">取得元文字列</param>
    /// <param name="StartIndex">開始ｲﾝﾃﾞｯｸｽ</param>
    /// <param name="Length">取得長さ</param>
    /// <returns>取得した文字列</returns>
    /// <remarks></remarks>
    public static string GetItem(string str, int StartIndex, int Length)
    {
        if (str.Length < (StartIndex + 1))
            return "";
        else if (str.Length < (StartIndex + Length + 1))
            return str.Substring(StartIndex);
        else
            return str.Substring(StartIndex, Length);
    }
  

    /// <summary>
    /// ﾊﾞｲﾄ数文字列取得
    /// </summary>
    /// <param name="str">文字列</param>
    /// <param name="byteLen">指定ﾊﾞｲﾄ数</param>
    /// <returns>指定ﾊﾞｲﾄ数の文字列</returns>
    /// <remarks>指定されたﾊﾞｲﾄ数の文字列を取得し元の文字列から削除する</remarks>
    public static string CutStrByte(ref string str, int byteLen)
    {
        try
        {

            // ﾊﾟﾗﾒｰﾀﾁｪｯｸ

            // ﾊﾞｲﾄ数が0以下の時は空文字列を返す
            if (byteLen <= 0)
                return "";

            string buff = "";                 // 編集文字列

            while (gfiLenB(buff) < byteLen)
            {
                if (str.Length > 0)
                {

                    // 先頭一文字を取得する
                    string wk = str.Substring(0, 1);

                    if (gfiLenB(buff + wk) <= byteLen)
                    {

                        // 取得した文字を加算する
                        buff += wk;

                        // 2文字目からをｾｯﾄする
                        str = str.Substring(1);
                    }
                    else

                        // 文字を付加した時ﾊﾞｲﾄ数をｵｰﾊﾞする時は半角ｽﾍﾟｰｽを付加する
                        buff += " ";
                }
                else

                    // 取得元の文字列がなくなった場合はｽﾍﾟｰｽを半角ｽﾍﾟｰｽを付加する
                    buff += " ";
            }

            return buff;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    /// <summary>
    /// ﾊﾞｲﾄ数文字列取得
    /// </summary>
    /// <param name="str">文字列</param>
    /// <param name="byteLen">指定ﾊﾞｲﾄ数</param>
    /// <returns>指定ﾊﾞｲﾄ数の文字列</returns>
    /// <remarks>指定されたﾊﾞｲﾄ数の文字列を取得する</remarks>
    public static string GetStrByte(string str, int byteLen)
    {
        try
        {
            string buff = str;

            return CutStrByte(ref buff, byteLen);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
 
    public static int gfiLenB(string sStr)
    {
        try
        {

            // Shift(-JIS変換後のﾊﾞｲﾄ数取得)
            return System.Text.Encoding.GetEncoding(932).GetByteCount(sStr);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public static string gfConvSingleQuoteNoTrim(string sInText)
    {
        try
        {
            const string STR_QUOTE = "'";

            string sText = default(string);
            string sOutText = default(string);
            int i = default(int);
            int j = default(int);
            int iPointer = default(int);

            sText = sInText;

            iPointer = 1;
            do
            {
                // ---シングルクオートの位置を求める---
                i = Strings.InStr(iPointer, sText, STR_QUOTE);
                if (i == 0)
                {
                    if (iPointer == 1)
                        sOutText = sInText;
                }
                else
                {
                    j = Strings.Len(sText) - i;
                    // ---シングルクオートを一つ追加-----------
                    sText = Strings.Mid(sText, 1, i) + STR_QUOTE + Strings.Mid(sText, i + 1, j);
                    iPointer = i + 2;
                }
            }
            while ((i != 0));
            sOutText = sText;

            return sOutText;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    //Create Temp Folder 
    public static void CreateTempFolder(c_SendRecv SendRecv, ref string FilePath, string Operator)
    {
        string NCSndTempFolder = "";    // 送受信ﾊﾞｯｸｱｯﾌﾟﾌｫﾙﾀﾞ

        // EDI送受信Tempフォルダ名を取得する
        switch (SendRecv)
        {
            case c_SendRecv.Recv:
                {
                    NCSndTempFolder = fgGetIni("TEMPFOLDER", "RCV") + @"\" + Operator + @"\RCV";
                    break;
                }
            case c_SendRecv.Send:
                {
                    NCSndTempFolder = fgGetIni("TEMPFOLDER", "SND") + @"\" + Operator + @"\SND";
                    break;
                }

            default:
                {
                    return;
                }
        }
        // ☆☆☆ Modify 2019/02/27 Start M.Hayashi Tempﾌｫﾙﾀﾞに移動させるように修正

        // ログの格納パスが未指定の時は処理しない
        if (string.IsNullOrEmpty(NCSndTempFolder))
            return;

        // 出力用フォルダが存在しない場合は作成する
        slMakeDir(NCSndTempFolder);

        FilePath = NCSndTempFolder;
    }
    
    // 20200304 Add by Aung Si Sin
    private static string CopyToBackUpFld(string folderPath)
    {
        string backupPath = string.Empty;

        backupPath = folderPath + @"\BackUp";

        // 出力用フォルダが存在しない場合は作成する
        slMakeDir(backupPath);
        
        return backupPath;
    }

    //20200130 Add by Aung Si Sin
    public static bool CheckIfFileExistsOnServer(string fileName, string userNm, string psswd)
    {

        FtpWebRequest request = (FtpWebRequest)FtpWebRequest.Create(fileName);
        request.Credentials = new NetworkCredential(userNm, psswd);
        request.Method = WebRequestMethods.Ftp.GetFileSize;
        request.UsePassive = true;

        try
        {
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            return true;
        }
        catch (WebException ex)
        {
            FtpWebResponse response = (FtpWebResponse)ex.Response;
            if (response.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                return false;
            else
                throw ex;
        }
#pragma warning disable CS0162 // Unreachable code detected
        return false;
#pragma warning restore CS0162 // Unreachable code detected
    }

    //20200130 Add by Aung Si Sin
    public static void UploadSendFile(string filename, string url, string userNm, string psswd)
    {
        try
        {
            FileInfo fileInf = new FileInfo(filename);
            FtpWebRequest reqFTP;

            // Create FtpWebRequest object from the Uri provided
            reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(url));
            //reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri("ftp://" + ftpServerIP + operatorURL + "/" + fileInf.Name));

            // Provide the WebPermission Credintials
            reqFTP.Credentials = new NetworkCredential(userNm, psswd);

            // By default KeepAlive is true, where the control connection is not closed
            // after a command is executed.
            reqFTP.KeepAlive = false;
            reqFTP.UsePassive = true;
            // Specify the command to be executed.
            reqFTP.Method = WebRequestMethods.Ftp.UploadFile;

            // Specify the data transfer type.
            reqFTP.UseBinary = true;

            // Notify the server about the size of the uploaded file
            reqFTP.ContentLength = fileInf.Length;

            // The buffer size is set to 2kb
            int buffLength = 2048;
            byte[] buff = new byte[buffLength];
            int contentLen;

            // Opens a file stream (System.IO.FileStream) to read the file to be uploaded
            FileStream fs = fileInf.OpenRead();

            // Stream to which the file to be upload is written
            Stream strm = reqFTP.GetRequestStream();

            // Read from the file stream 2kb at a time
            contentLen = fs.Read(buff, 0, buffLength);

            // Till Stream content ends
            while (contentLen != 0)
            {
                // Write Content from the file stream to the FTP Upload Stream
                strm.Write(buff, 0, contentLen);
                contentLen = fs.Read(buff, 0, buffLength);
            }

            // Close the file stream and the Request Stream
            strm.Close();
            fs.Close();

        }

        catch (Exception ex)
        {
            throw ex;
        }
    }

    //20200130 Add by Aung Si Sin
    public static void CreateBackUpFolder(string backUpUrl, string userNm, string psswd)
    {
        try
        {
            //create the directory
            FtpWebRequest requestDir = (FtpWebRequest)FtpWebRequest.Create(new Uri(backUpUrl));
            requestDir.Method = WebRequestMethods.Ftp.MakeDirectory;
            requestDir.Credentials = new NetworkCredential(userNm, psswd);
            requestDir.UsePassive = true;
            requestDir.UseBinary = true;
            requestDir.KeepAlive = false;
            FtpWebResponse response = (FtpWebResponse)requestDir.GetResponse();
            Stream ftpStream = response.GetResponseStream();

            ftpStream.Close();
            response.Close();

        }
        catch (WebException ex)
        {
            FtpWebResponse response = (FtpWebResponse)ex.Response;
            if (response.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
            {
                response.Close();
            }
            else
            {
                response.Close();
                throw ex;
            }
        }
    }

    //20200130 Add by Aung Si Sin
    /// <summary>
    /// EDIファイルバックアップ処理
    /// </summary>
    /// <param name="EDIFileName"></param>
    /// <param name="fileName"></param>
    /// <param name="opter"></param>
    /// <remarks>格納先指定不可</remarks>
    public static void CopyToBinBackUp(string EDIFileName, string fileName, string opter)
    {
        StringBuilder sbMoveToFile = new StringBuilder();
        string strFilePath = "";
        // ' ﾃﾞﾊﾞｯｸﾞﾓｰﾄﾞのときは処理しない
        // If C_DEBUGMODE Then Return

        // ログの格納パスの取得
        strFilePath = Application.StartupPath.ToString() + @"\BackUp" + @"\" + opter + @"\SND\";

        // 出力用フォルダが存在しない場合は作成する
        slMakeDir(strFilePath);

        // 移動元ﾌｧｲﾙが存在しないときは処理しない
        if (!System.IO.File.Exists(EDIFileName))
            return;

        // 移動先のﾌｧｲﾙ名を編集する
        sbMoveToFile.Append(strFilePath);
        if ((Strings.Right(strFilePath, 1) ?? "") != @"\")
            sbMoveToFile.Append(@"\");
        sbMoveToFile.Append(DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + fileName);

        try
        {
            // ﾌｧｲﾙｺﾋﾟｰ
            System.IO.File.Copy(EDIFileName, sbMoveToFile.ToString());

        }
        catch (Exception ex)
        {

            // ｼｽﾃﾑｴﾗｰ
            sgOutputLog(Common.LOGKBN_ERR, "ﾌｧｲﾙｺﾋﾟｰｴﾗｰ[" + EDIFileName + "]->[" + sbMoveToFile.ToString() + "] " + ex.Message);
        }
    }

    //20200130 Add by Aung Si Sin
    /// <summary>
    /// EDIファイルバックアップ処理
    /// </summary>
    /// <param name="EDIFileName"></param>
    /// <param name="fileName"></param>
    /// <param name="opter"></param>
    /// <remarks>格納先指定可</remarks>
    public static void CopyToBackUp(string EDIFileName, string fileName, string opter)
    {
        StringBuilder sbMoveToFile = new StringBuilder();

        string NCSndRcvBupFolder = "";
        NCSndRcvBupFolder = Common.fgGetIni("BACKUP", "SND") + @"\" + opter + @"\SND\Backup";

        // 出力用フォルダが存在しない場合は作成する
        slMakeDir(NCSndRcvBupFolder);

        // 移動元ﾌｧｲﾙが存在しないときは処理しない
        if (!System.IO.File.Exists(EDIFileName))
            return;

        // 移動先のﾌｧｲﾙ名を編集する
        sbMoveToFile.Append(NCSndRcvBupFolder);
        if ((Strings.Right(NCSndRcvBupFolder, 1) ?? "") != @"\")
            sbMoveToFile.Append(@"\");
        sbMoveToFile.Append(fileName);

        try
        {
            // ﾌｧｲﾙ移動
            System.IO.File.Copy(EDIFileName, sbMoveToFile.ToString());
            System.IO.File.Delete(EDIFileName);

        }
        catch (Exception ex)
        {
            // ｼｽﾃﾑｴﾗｰ
            sgOutputLog(Common.LOGKBN_ERR, "ﾌｧｲﾙｺﾋﾟｰｴﾗｰ[" + EDIFileName + "]->[" + sbMoveToFile.ToString() + "] " + ex.Message);
        }
    }

    // 20200130 Add by Aung Si Sin
    private static DateTime GetCreateDateTime(string fileName, string userNm, string pssWd)
    {

        FtpWebRequest request = (FtpWebRequest)FtpWebRequest.Create(fileName);
        request.Credentials = new NetworkCredential(userNm, pssWd);
        request.UsePassive = true;
        request.Method = WebRequestMethods.Ftp.GetDateTimestamp;
        DateTime dateTm;
        try
        {
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            dateTm = response.LastModified;
            response.Close();
            return dateTm;
        }
        catch (WebException ex)
        {
            throw ex;
        }
    }

    // 20200130 Add by Aung Si Sin
    public static void DownloadToTemp(string url, string fileName, string userNm, string pssWd)
    {
        FtpWebRequest reqFTP;
        try
        {
            //filePath = <<The full path where the file is to be created.>>, 
            //fileName = <<Name of the file to be created(Need not be the name of the file on FTP server).>>
            FileStream outputStream = new FileStream(fileName, FileMode.Create);

            reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(url));
            reqFTP.Method = WebRequestMethods.Ftp.DownloadFile;
            reqFTP.UseBinary = true;
            reqFTP.UsePassive = true;
            reqFTP.Credentials = new NetworkCredential(userNm, pssWd);
            FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
            Stream ftpStream = response.GetResponseStream();
            long cl = response.ContentLength;
            int bufferSize = 2048;
            int readCount;
            byte[] buffer = new byte[bufferSize];

            readCount = ftpStream.Read(buffer, 0, bufferSize);
            while (readCount > 0)
            {
                outputStream.Write(buffer, 0, readCount);
                readCount = ftpStream.Read(buffer, 0, bufferSize);
            }

            ftpStream.Close();
            outputStream.Close();
            response.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // 20200130 Add by Aung Si Sin
    public static void DeleteFTP(string fileName, string userNm, string pssWd)
    {
        try
        {
            FtpWebRequest reqFTP;
            reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(fileName));

            reqFTP.Credentials = new NetworkCredential(userNm, pssWd);
            reqFTP.UsePassive = true;
            reqFTP.KeepAlive = false;
            reqFTP.Method = WebRequestMethods.Ftp.DeleteFile;

            string result = String.Empty;
            FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
            long size = response.ContentLength;
            Stream datastream = response.GetResponseStream();
            StreamReader sr = new StreamReader(datastream);
            result = sr.ReadToEnd();
            sr.Close();
            datastream.Close();
            response.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private static void MoveToBackFolder(string currentFilename, string newFilename, string userNm, string pssWd)
    {
        FtpWebRequest reqFTP;
        try
        {
            reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(currentFilename));
            reqFTP.Method = WebRequestMethods.Ftp.Rename;
            reqFTP.RenameTo = newFilename;
            reqFTP.UsePassive = true;
            reqFTP.UseBinary = true;
            reqFTP.Credentials = new NetworkCredential(userNm, pssWd);
            FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
            Stream ftpStream = response.GetResponseStream();
            
            ftpStream.Close();
            response.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    /// <summary>
    /// 更新SQLの実行(ログ制御)
    /// </summary>
    /// <param name="mySQL">SQL文</param>
    /// <param name="SV">接続DB</param>
    /// <param name="bSQLLogOut">ログ出力有無</param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static bool fgExecSQLTrans(string mySQL, c_ConctSV SV, bool bSQLLogOut)
    {
        try
        {
            if (bSQLLogOut)
                sgOutputSQLLog(SV, mySQL);

            switch (SV)
            {
                case c_ConctSV.EDI:
                    {
                        clsEDI.ExecSQLTrans(mySQL);
                        break;
                    }
                //change convert enum(c_ConctSV) because Cannot implicitly convert type 'int' to 'Common.c_ConctSV' in c#
                case (c_ConctSV)C_ConctSV_FOR_LOCK:
                    {
                        clsEDILock.ExecSQLTrans(mySQL);
                        break;
                    }
            }
            return true;
        }
        catch (Exception ex)
        {
            sgOutputLog(LOGKBN_ERR, "DB更新失敗" + Constants.vbCrLf + mySQL + Constants.vbCrLf + ex.Message);
            return false;
        }
    }


    public static void RenameFtpFile(string ftpFilePathSrc, string ftpFileNameDest, string userNm, string psswd)
    {
        try
        {
            // FtpWebRequestの作成
            FtpWebRequest reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(ftpFilePathSrc));

            // ログインユーザー名とパスワードを設定
            reqFTP.Credentials = new NetworkCredential(userNm, psswd);

            // MethodにWebRequestMethods.Ftp.Rename(RENAME)を設定
            reqFTP.Method = WebRequestMethods.Ftp.Rename;
            // 変更後の新しいファイル名を設定
            reqFTP.RenameTo = ftpFileNameDest;
            // FtpWebResponseを取得
            FtpWebResponse ftpRes = (FtpWebResponse)reqFTP.GetResponse();

            // FTPサーバーから送信されたステータスを確認したい場合ば
            // ftpRes.StatusCode, ftpRes.StatusDescription をログ出力する

            //閉じる
            ftpRes.Close();
        }

        catch (Exception ex)
        {
            throw ex;
        }
    }


}

