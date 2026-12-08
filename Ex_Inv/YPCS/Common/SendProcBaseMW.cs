using System;
using System.Net;
using System.IO;
using Microsoft.VisualBasic;

/// <summary>
/// 送信処理基本ｸﾗｽ(三井倉庫用)
/// </summary>
/// <remarks></remarks>
public abstract class SendProcBaseMW
{
    
    /// <summary>SQL生成方法</summary>
    public static readonly string ExtPtnAdvance = "1";
    public static readonly string ExtPtnMain = "2";
    public static readonly string PrimeOpe = "MW";
    public static readonly string FtpTitle = "MWFTP";  

    protected abstract string TrnsMngName { get; }
    protected abstract string GetPgName { get; }
    protected abstract string GetPgID { get; }

    protected abstract void SendProc(string[] CmdArgs);

    /// <summary>
    /// 送信処理ﾒｲﾝ
    /// </summary>
    /// <param name="CmdArgs">
    /// パラメータ情報
    /// 1.ｵﾍﾟﾚｰﾀ
    /// 2.送信ｽｹｼﾞｭｰﾙ区分
    /// 3.送信識別
    /// 4.送信管理区分
    /// 5.船社ｺｰﾄﾞ
    /// </param>
    /// <remarks></remarks>
    public void Main(string[] CmdArgs)
    {
        string strRet = string.Empty;
        string CmpFlg = Common.C_PROCFLG_ERR;
        
        try
        {
            Common.c_PgName = GetPgName;
            Common.c_PgID = GetPgID;
            Common.MachineName = Strings.Left(Environment.MachineName, 12);
            string strMessage = "";

            // 引数チェック
            if (Common.GetIniSet() == false)
            {
                strMessage = "EDICOMMON.INI ファイルの読込みに失敗しました。[GetIniSet]";
                Common.sgOutputLog(Common.LOGKBN_ERR, strMessage);
                return;
            }
            if (Common.fgConnectDB(0) == false)
            {
                strMessage = "DBオープンに失敗しました。[fgConnectDB]";
                Common.sgOutputLog(Common.LOGKBN_ERR, strMessage);
               return;
            }
            // トランザクション開始
            Common.fgBiginTrans(Common.c_ConctSV.EDI);
            // 送信データ抽出処理開始
            SendProc(CmdArgs);
            Common.sgOutputLog(Common.LOGKBN_NRM, Common.c_PgName + "[Main]正常終了しました。" );
            // コミット
            Common.fgCommitTrans(Common.c_ConctSV.EDI);
        }
        catch (Exception ex)
        {
            Common.fgRoleBackTrans(Common.c_ConctSV.EDI);
            // 処理結果をErrで更新する。
            CmpFlg = Common.C_PROCFLG_ERR;
            Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[Main(Catch)]送信処理に失敗しました。" + Constants.vbCrLf + ex.Message);
        }

        finally
        {
            Common.fgCloseDB(0);
        }
    }

    /// <summary>
    /// FTP処理
    /// </summary>
    /// <param name="_FileName">ファイルパス</param>
    /// <param name="_FtpPath">FTPパス</param>
    /// <param name="_FtpNm">ファイル名称</param>
    /// <returns></returns>
    protected bool SendFileFtp(string _FileName, string _FtpPath, string _FtpNm)
    {
        bool SendFileFtp_Ret = default(bool);
        try
        {
            string senFol = "";
            // 三井倉庫用FTP設定を取得
            string userNm = Common.fgGetIni(FtpTitle, "FTPusername");
            string psswd = Common.fgGetIni(FtpTitle, "FTPpassword");
            string ftpServerLink = Common.fgGetIni(FtpTitle, "FTPLink");
            string ftpPort = Common.fgGetIni(FtpTitle, "FTPPort");

            //senFol = ftpServerLink + _FtpPath + _FtpNm;
            senFol = ftpServerLink + ":" + ftpPort + _FtpPath + _FtpNm;

            Common.UploadSendFile(_FileName, senFol, userNm, psswd);

            // バックアップ移動
            var fileNm = Path.GetFileName(_FileName);
            Common.CopyToBackUp(_FileName, fileNm, PrimeOpe);
            SendFileFtp_Ret = true;
        }
        catch (Exception ex)
        {
            Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[SendFileFtp(Catch)]処理に失敗しました。" + Constants.vbCrLf + ex.Message);
        }
        return SendFileFtp_Ret;
    }

    /// <summary>
    /// FTP処理
    /// </summary>
    /// <param name="_FileName">ファイルパス</param>
    /// <param name="_FtpPath">FTPパス</param>
    /// <param name="_FtpNm">ファイル名称</param>
    /// <returns></returns>
    protected bool RenameFileFtp( string _FtpPath, string _FtpNmSrc, string _FtpNmDest)
    {
        bool SendFileFtp_Ret = default(bool);
        try
        {
            // 三井倉庫用FTP設定を取得
            string userNm = Common.fgGetIni(FtpTitle, "FTPusername");
            string psswd = Common.fgGetIni(FtpTitle, "FTPpassword");
            string ftpServerLink = Common.fgGetIni(FtpTitle, "FTPLink");
            string ftpPort = Common.fgGetIni(FtpTitle, "FTPPort");

            //senFol = ftpServerLink + _FtpPath + _FtpNm;
            string renameFileSrc = ftpServerLink + ":" + ftpPort + _FtpPath + _FtpNmSrc;

            Common.RenameFtpFile(renameFileSrc, _FtpNmDest, userNm, psswd);

            // todo: バックアップファイルのリネームは行っていない
            
            SendFileFtp_Ret = true;
        }
        catch (Exception ex)
        {
            Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[SendFileFtp(Catch)]処理に失敗しました。" + Constants.vbCrLf + ex.Message);
        }
        return SendFileFtp_Ret;
    }

    /// <summary>
    /// 特定ファイル削除
    /// </summary>
    /// <param name="_PrefixNm">ファイル名</param>
    /// <param name="_FtpPath">ディレクトリ</param>
    /// <param name="_ExeNm">処理機能名</param>
    /// <returns name="FileCleanup_Ret">bool</returns>
    /// <remarks>FTPディレクトリより特定残ファイルが存在している場合、削除</remarks>
    protected bool FileCleanup(string _PrefixNm, string _FtpPath, string _ExeNm)
    {
        bool FileCleanup_Ret = default(bool);
        FtpWebRequest FtpReq;
        string senFol = "";
        try
        {
            // 三井倉庫用FTP設定を取得
            string userNm = Common.fgGetIni(FtpTitle, "FTPusername");
            string psswd = Common.fgGetIni(FtpTitle, "FTPpassword");
            string ftpServerLink = Common.fgGetIni(FtpTitle, "FTPLink");
            string ftpPort = Common.fgGetIni(FtpTitle, "FTPPort");
            senFol = ftpServerLink + ":" + ftpPort + _FtpPath;

            // Create FtpWebRequest object from the Uri provided
            FtpReq = (FtpWebRequest)FtpWebRequest.Create(new Uri(senFol));
            FtpReq.Method = WebRequestMethods.Ftp.ListDirectory;

            // Provide the WebPermission Credintials
            FtpReq.Credentials = new NetworkCredential(userNm, psswd);

            // By default KeepAlive is true, where the control connection is not closed
            // after a command is executed.
            FtpReq.KeepAlive = false;
            FtpReq.UsePassive = false;
            FtpReq.UseBinary = true;

            //FtpWebResponseを取得
            FtpWebResponse FtpRes = (FtpWebResponse)FtpReq.GetResponse();

            // Get file list sent from FTP server
            // FTPサーバーから送信されたファイル一覧を取得
            StreamReader readData = new StreamReader(FtpRes.GetResponseStream());
            // Existence check of the target transmission file
            // 前回実施分の対象送信ファイル存在チェック
            string editFn = string.Empty;
            switch (_ExeNm)
            {
                case "EYM3":
                    editFn = _PrefixNm.Remove(_PrefixNm.Length - 15);
                    break;
                case "EYM4":
                    editFn = _PrefixNm.Remove(_PrefixNm.Length - 18);
                    break;
                default:
                    break;
            }

            // If a specific file remains in the directory, delete it
            // 特定ファイルがディレクトリ内に残っていた場合削除する
            while (readData.Peek() >= 0)
            {
                string rs = readData.ReadLine();
                if (rs.Contains(editFn))
                {
                    // Deletion process execution
                    // 削除処理実施
                    //Console.WriteLine("ファイル：" + rs);
                    Common.DeleteFTP(senFol + rs, userNm, psswd);
                }
            }

            //ファイル一覧を表示
            readData.Close();

            // End processing
            // 終了処理(ステータスを表示)
            //Console.WriteLine( FtpRes.StatusCode);
            FtpRes.Close();
            FileCleanup_Ret = true;
        }
        catch (Exception ex)
        {
            Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[FileCleanup(Catch)]処理に失敗しました。" + Constants.vbCrLf + ex.Message);
        }
        return FileCleanup_Ret;
    }
}

