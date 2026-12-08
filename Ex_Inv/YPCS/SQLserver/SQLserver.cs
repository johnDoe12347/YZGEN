/// <summary>
/// SQLサーバ接続クラス
/// </summary>
/// <remarks></remarks>
using System.Data;
using System.Text;
using System;

public class SQLserver
{
    private System.Data.SqlClient.SqlConnection myConnection = null;
    private System.Data.SqlClient.SqlTransaction myTransaction = null;
    private string mySQLConnString;

    private string strDBName;
    private string strSVName;
    private string strAccount;
    private string strPassword;
    private string strCnTimeout;
    private int intCmTimeout;

    public enum DBRslt
    {
        OK = 0,
        NoRec = 1,
        Err = 2
    }

    public enum ConctSV
    {
        YPCS = 0
    }

    public string SQLConnString
    {
        get
        {
            string SQLConnStringRet = default(string);
            SQLConnStringRet = mySQLConnString;
            return SQLConnStringRet;
        }
    }

    public SQLserver(string strpServerName, string strpDatabaseName, string strpAccount, string strpPassword, string strpConnectionTimeout, int intpCommandTimeout)
    {
        // DB接続情報を設定
        strDBName = strpDatabaseName;
        strSVName = strpServerName;
        strAccount = strpAccount;
        strPassword = strpPassword;
        strCnTimeout = strpConnectionTimeout;
        intCmTimeout = intpCommandTimeout;

        ConnDB();
        // 開く
        myConnection.Open();
    }

    private void ConnDB()
    {
        StringBuilder sbCN = new StringBuilder();

        {
            var withBlock = sbCN;
            withBlock.Append("Initial Catalog=").Append(strDBName).Append(";");
            withBlock.Append("Data Source=").Append(strSVName).Append(";");
            withBlock.Append("user id=").Append(strAccount).Append(";");
            withBlock.Append("password=").Append(strPassword).Append(";");
            //withBlock.Append("persist security info=true;");
            withBlock.Append("Connection Timeout=").Append(strCnTimeout).Append(";");
        }
        mySQLConnString = sbCN.ToString();
        myConnection = new System.Data.SqlClient.SqlConnection(sbCN.ToString());
    }

    /// <summary>
    /// SELECT文を発行して、データセットを返す
    /// </summary>
    /// <param name="SqlDtSet">実行後のデータセット</param>
    /// <param name="mySQL">SQL文</param>
    /// <param name="myName">データセットの名称</param>
    /// <returns>true：正常、false：異常</returns>
    /// <remarks></remarks>
    public DBRslt SelectSQL(ref DataSet SqlDtSet, string mySQL, string myName)
    {
        try
        {
            System.Data.SqlClient.SqlCommand myCommand = new System.Data.SqlClient.SqlCommand(mySQL, myConnection);
            myCommand.CommandTimeout = intCmTimeout;
            if (myTransaction == null == false)
                myCommand.Transaction = myTransaction;
            SqlDtSet = new DataSet(myName); // データセットに名前を付ける
            System.Data.SqlClient.SqlDataAdapter SqlDa = new System.Data.SqlClient.SqlDataAdapter(myCommand);  // アダプターをセット
            SqlDa.Fill(SqlDtSet, myName); // テーブルを指定

            if (SqlDtSet.Tables[myName].Rows.Count == 0)
                return DBRslt.NoRec;
            else
                return DBRslt.OK;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    /// <summary>
    /// 更新SQLの実行
    /// </summary>
    /// <param name="mySQL">実行SQL文</param>
    /// <remarks></remarks>
    public void ExecSQL(string mySQL)
    {
        System.Data.SqlClient.SqlCommand myCommand = new System.Data.SqlClient.SqlCommand(mySQL, myConnection);
        myCommand.CommandTimeout = intCmTimeout;
        myCommand.ExecuteNonQuery();
    }

    /// <summary>
    /// 更新SQLの実行
    /// </summary>
    /// <param name="mySQL">実行SQL文</param>
    /// <remarks></remarks>
    public void ExecSQLTrans(string mySQL)
    {
        System.Data.SqlClient.SqlCommand myCommand = new System.Data.SqlClient.SqlCommand(mySQL, myConnection);
        myCommand.CommandTimeout = intCmTimeout;
        myCommand.Transaction = myTransaction;
        myCommand.ExecuteNonQuery();
    }

    public void CloseDB()
    {
        // 閉じる
        System.Data.SqlClient.SqlConnection.ClearPool(myConnection);
        myConnection.Close();
    }

    public void BiginTrans()
    {
        myTransaction = myConnection.BeginTransaction();
    }

    public void CommitTrans()
    {
        myTransaction.Commit();
        myTransaction.Dispose();
    }

    public void RoleBackTrans()
    {
        myTransaction.Rollback();
        myTransaction.Dispose();
    }
}

