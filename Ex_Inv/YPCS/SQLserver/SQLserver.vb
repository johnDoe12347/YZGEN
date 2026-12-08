''' <summary>
''' SQLサーバ接続クラス
''' </summary>
''' <remarks></remarks>
Public Class SQLserver

    Private myConnection As System.Data.SqlClient.SqlConnection = Nothing
    Private myTransaction As System.Data.SqlClient.SqlTransaction = Nothing
    Private mySQLConnString As String

    Private strDBName As String
    Private strSVName As String
    Private strAccount As String
    Private strPassword As String
    Private strCnTimeout As String
    Private intCmTimeout As Integer

    Public Enum DBRslt
        OK = 0
        NoRec = 1
        Err = 2
    End Enum

    Public Enum ConctSV
        YPCS = 0
    End Enum

    Public ReadOnly Property SQLConnString() As String
        Get
            SQLConnString = mySQLConnString
        End Get
    End Property

    Public Sub New(ByVal strpServerName As String, _
                ByVal strpDatabaseName As String, _
                ByVal strpAccount As String, _
                ByVal strpPassword As String, _
                ByVal strpConnectionTimeout As String, _
                ByVal intpCommandTimeout As Integer)
        'DB接続情報を設定
        strDBName = strpDatabaseName
        strSVName = strpServerName
        strAccount = strpAccount
        strPassword = strpPassword
        strCnTimeout = strpConnectionTimeout
        intCmTimeout = intpCommandTimeout

        Call ConnDB()
        '開く
        myConnection.Open()
    End Sub

    Private Sub ConnDB()

        Dim sbCN As New StringBuilder

        With sbCN
            .Append("Initial Catalog=").Append(strDBName).Append(";")
            .Append("Data Source=").Append(strSVName).Append(";")
            .Append("user id=").Append(strAccount).Append(";")
            .Append("password=").Append(strPassword).Append(";")
            .Append("persist security info=true;")
            .Append("Connection Timeout=").Append(strCnTimeout).Append(";")
        End With
        mySQLConnString = sbCN.ToString
        myConnection = New System.Data.SqlClient.SqlConnection(sbCN.ToString)

    End Sub

    ''' <summary>
    ''' SELECT文を発行して、データセットを返す
    ''' </summary>
    ''' <param name="SqlDtSet">実行後のデータセット</param>
    ''' <param name="mySQL">SQL文</param>
    ''' <param name="myName">データセットの名称</param>
    ''' <returns>true：正常、false：異常</returns>
    ''' <remarks></remarks>
    Public Function SelectSQL(ByRef SqlDtSet As DataSet, ByVal mySQL As String, ByVal myName As String) As DBRslt
        Try
            Dim myCommand As New System.Data.SqlClient.SqlCommand(mySQL, myConnection)
            myCommand.CommandTimeout = intCmTimeout
            If myTransaction Is Nothing = False Then
                myCommand.Transaction = myTransaction
            End If
            SqlDtSet = New DataSet(myName) 'データセットに名前を付ける
            Dim SqlDa As New SqlClient.SqlDataAdapter(myCommand)  'アダプターをセット
            SqlDa.Fill(SqlDtSet, myName) 'テーブルを指定

            If SqlDtSet.Tables(myName).Rows.Count = 0 Then
                Return DBRslt.NoRec
            Else
                Return DBRslt.OK
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Function

    ''' <summary>
    ''' 更新SQLの実行
    ''' </summary>
    ''' <param name="mySQL">実行SQL文</param>
    ''' <remarks></remarks>
    Public Sub ExecSQL(ByVal mySQL As String)
        Dim myCommand As New System.Data.SqlClient.SqlCommand(mySQL, myConnection)
        myCommand.CommandTimeout = intCmTimeout
        myCommand.ExecuteNonQuery()
    End Sub

    ''' <summary>
    ''' 更新SQLの実行
    ''' </summary>
    ''' <param name="mySQL">実行SQL文</param>
    ''' <remarks></remarks>
    Public Sub ExecSQLTrans(ByVal mySQL As String)
        Dim myCommand As New System.Data.SqlClient.SqlCommand(mySQL, myConnection)
        myCommand.CommandTimeout = intCmTimeout
        myCommand.Transaction = myTransaction
        myCommand.ExecuteNonQuery()
    End Sub

    Public Sub CloseDB()
        '閉じる
        SqlClient.SqlConnection.ClearPool(myConnection)
        myConnection.Close()
    End Sub

    Public Sub BiginTrans()
        myTransaction = myConnection.BeginTransaction()
    End Sub

    Public Sub CommitTrans()
        myTransaction.Commit()
        myTransaction.Dispose()
    End Sub

    Public Sub RoleBackTrans()
        myTransaction.Rollback()
        myTransaction.Dispose()
    End Sub
End Class
