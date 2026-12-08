using System.Data;
using System;

/// <summary>

/// 送信処理基本ｸﾗｽ(DataTable)

/// </summary>

/// <remarks></remarks>
public abstract class SendProcBaseDataTable : SendProcBase
{
    protected abstract string GetNaccsSendData(ref DataTable _dtData);
    protected abstract bool FileCreateBase(string strRet, DataTable dtData, ref string SendFileName, ref string NCTokuteiNum, ref string CmpFlg);

    /// <summary>
    /// 送信処理
    /// </summary>
    /// <param name="SendFileName">送信ﾌｧｲﾙ名</param>
    /// <param name="NCTokuteiNum">入力情報特定番号</param>
    protected override void SendProc(ref string SendFileName, ref string NCTokuteiNum, ref string CmpFlg)
    {
        DataTable dtData = null;
        string strRet = string.Empty;

        try
        {
            CmpFlg = Common.C_PROCFLG_ERR;

            // ①パラメータのKey情報を元にYPCSから必要な情報を取得しデータチェック
            strRet = GetNaccsSendData(ref dtData);
            switch (strRet)
            {
                case "E":
                    {
                        return;
                    }

                default:
                    {

                        // 正常終了(ファイルを作成する)の場合はファイル作成処理を行う
                        if (FileCreateBase(strRet, dtData, ref SendFileName, ref NCTokuteiNum, ref CmpFlg) == false)
                            return;
                        break;
                    }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}

