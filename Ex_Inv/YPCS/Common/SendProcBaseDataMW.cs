using System.Data;
using System;
using System.Text;

/// <summary>

/// 送信処理基本ｸﾗｽ(三井倉庫用)

/// </summary>

/// <remarks></remarks>
public abstract class SendProcBaseDataMW : SendProcBaseMW
{
    /// <summary>抽出対象情報構造体</summary>
    protected struct ParamExt
    {
        public string Operator;    // ｵﾍﾟﾚｰﾀｺｰﾄﾞ
        public string SndSchdule;  // 送信ｽｹｼﾞｭｰﾙ区分
        public string ActiveTyp;   // ｱｸﾃｨﾌﾞﾀｲﾌﾟ(搬出入 R,D,A 本船揚積 D,L,A)
        public string CntnrLine;   // 船社ｺｰﾄﾞ
        public string VslCode;     // 本船ｺｰﾄﾞ
        public string VoyCtrl;     // Voy管理番号
        public string InsTime;     // 作成日時
        public string ResendFlg;   // 再送ﾌﾗｸﾞ
        public string ActTimeFrom; // アクティビティ時間(FROM)
        public string ActTimeTo;   // アクティビティ時間(TO)
        public string OutputSort;  // 出力ｿｰﾄ順
    }

    protected abstract string GetMWSendData(ParamExt _prmData, ref DataSet ds);

    protected abstract bool SendAutoAdvancePrepare(ref ParamExt[] _prmData, string[] Cmd);

    protected abstract bool SendManualAdvancePrepare(ref ParamExt[] _prmData, string[] Cmd);

    protected abstract bool SendProcessJudge(string SndAdmCls);

    protected abstract bool FileCreateBase_MW(ParamExt _prmData, DataSet ds, string SndSchCls);

    /// <summary>
    /// 送信処理
    /// </summary>
    /// <param name="argCmd">EDI要求(ｹﾞｰﾄ搬出入/本船揚積)</param>
    /// <remarks>
    /// 1.Operator オペレータ
    /// 2.SndSch 送信スケジュール区分(T or M)
    /// 3.SndCls 送信要求識別
    /// 4.SndAdm 送信管理区分(GTRD or VSLDL)
    /// 5.船社コード
    /// 6.OutputSort 出力ソート
    /// </remarks>
    protected override void SendProc(string[] argCmd)
    {
        DataSet ds = null;
        ParamExt[] ExtTgt = null;
        string strRet = string.Empty;

        // 送信管理区分が異なる場合は、処理終了
        if (!SendProcessJudge(argCmd[3]))
        {
            return;
        }
        else
        {
            // 自動送信処理要求
            if (argCmd[1] == "T")
            {
                if (!SendAutoAdvancePrepare(ref ExtTgt, argCmd)) return;
            }
            // 手動送信処理要求
            else if (argCmd[1] == "M")
            {
                if (!SendManualAdvancePrepare(ref ExtTgt, argCmd)) return;
            }
            else
                return;
        }
            
        try
        {
            foreach (ParamExt Pe in ExtTgt)
            {
                // 要求Key情報を元に実績データを抽出
                strRet = GetMWSendData(Pe, ref ds);
                switch (strRet)
                {
                    case "E":
                        break;

                    default:
                        // ファイル作成処理を行う
                        if (FileCreateBase_MW(Pe, ds, argCmd[1]) == false)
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

