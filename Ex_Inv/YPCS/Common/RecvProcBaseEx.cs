using Microsoft.VisualBasic;
using System;

/// <summary>

/// 受信処理基本ｸﾗｽ(ｹﾞｰﾄｳｪｲｻｰﾊﾞｰ起動)

/// </summary>

/// <remarks></remarks>
public abstract class RecvProcBaseEx : RecvProcBase
{

    /// <summary>
    /// 受信処理
    /// </summary>
    /// <param name="strLineLists">ﾌｧｲﾙﾃﾞｰﾀ</param>
    /// <returns>True：正常　False：異常</returns>
    /// <remarks></remarks>
    public override bool ProcMain(string[] strLineLists)
    {
        string CmpFlg = "";

        try
        {
            // 初期処理
            if (Init() == false)
                return false;

            // ファイル読込処理(ファイル内の必要情報を配列に格納)
            if (SetRecInfo(strLineLists) == false)
                return false;

            // トランザクション開始
            Common.fgBiginTrans(Common.c_ConctSV.EDI);

            // ﾃﾞｰﾀﾁｪｯｸ
            if (DataCheck(strLineLists, ref CmpFlg) == false)
            {
                Common.fgRoleBackTrans(Common.c_ConctSV.EDI);
                return  false;
            }

            // 取り込みｴﾗｰ（保留・エラー）の場合、処理を中断する。ただし正常終了
            //if ((CmpFlg ?? "") == Common.NNCRCVHIST_CMPFLG_ERROR || (CmpFlg ?? "") == Common.NNCRCVHIST_CMPFLG_HOLD)
            //{
            //    Common.fgRoleBackTrans(Common.c_ConctSV.EDI);
            //    return true;
            //}

            // データ登録
            if (SaveYPCSDB() == false)
            {
                Common.fgRoleBackTrans(Common.c_ConctSV.EDI);
                return false;
            }

            // コミット
            Common.fgCommitTrans(Common.c_ConctSV.EDI);

            // 正常終了
            return true;
        }
        catch (Exception ex)
        {
            Common.fgRoleBackTrans(Common.c_ConctSV.EDI);
            Common.sgOutputLog(Common.LOGKBN_ERR, Common.c_PgName + "[ProcMain(Catch)]受信処理に失敗しました。" + Constants.vbCrLf + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// 登録処理
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    protected override bool SaveYPCSDB()
    {
        bool SaveYPCSDBRet = default(bool);
        try
        {
            SaveYPCSDBRet = false;

            int SaveMode = default(int);

            SaveMode = GetSaveMode();
            switch (SaveMode)
            {
                case var @case when @case == (int)Common.c_SaveMode.Insert:
                    {
                        if (!InsertYPCSDB())
                            return false;
                        break;
                    }

                case var case1 when case1 == (int)Common.c_SaveMode.Update:
                    {
                        if (!UpdateYPCSDB())
                            return false;
                        break;
                    }

                default:
                    {
                        return false;
                    }
            }

            return true;

            return SaveYPCSDBRet;
        }
        catch (Exception ex)
        {
            SaveYPCSDBRet = false;
            throw ex;
        }
    }
}

