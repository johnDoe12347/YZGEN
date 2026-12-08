using log4net;
using System;
using System.Collections.Generic;
using System.Data;
//using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace MsExInvLinkage
{
    #region DBAccessBase クラス
    internal class DbAccessBase
    {
        #region -- Private Enum --

        #endregion

        #region -- Const --
        internal const string UpdateUser = "ExInvLinkage";
        internal const string Sysdate = "NOW()";
        internal const string Operator = "ROKKO";
        //internal const string SysdateTrunc = "convert(date, GETDATE())";
        protected const int SIZE_SQL_BUFFER = 4000 + 1;
        #endregion

        #region -- Fields --
        //log4net
        protected ILog _log = Log.Instance(Log.LogType.Db);

        protected NpgsqlConnection _conn = null;
        private string _connectionString = string.Empty;

        /// <summary>
        /// トランザクション
        /// </summary>
        private NpgsqlTransaction _tran;

        /// <summary>
        /// 実行時間計測用ストップウォッチ
        /// </summary>
        private readonly Stopwatch _sw = new Stopwatch();

        /// <summary>
        /// DB処理使用中のメソッド名
        /// </summary>
        private string _currentCmdName = "";

        /// <summary>
        /// DB処理中のトランザクション使用フラグ
        /// </summary>
        private bool _currentUseTran;

        ///// <summary>
        ///// 識別キー
        ///// </summary>
        //private string _key = "";

        ///// <summary>
        ///// ロック中フラグ
        ///// </summary>
        //private bool _locked = false;

        ///// <summary>
        ///// 排他制御用オブジェクト
        ///// </summary>
        //private static readonly object _syncRoot = new object();
        #endregion

        #region -- Public Methods --

        internal void DbOpen(string Host, string DbName, string User, string Password)
        {
            if (_conn == null)
            {
                _connectionString = CreateConnectionString(Host, DbName, User, Password);
            }
            OpenDBConnection();
        }

        internal void DbClose()
        {
            try
            {
                if (_conn != null)
                {
                    _conn.Close();
                    _conn.Dispose();
                    _conn = null;
                }
            }
            catch (Exception ex)
            {
                _conn = null;
                _log.Error(ex);
            }
        }

        internal bool IsDbOpened
        {
            get
            {
                return _conn?.State == ConnectionState.Open;
            }
        }
        #endregion

        #region -- Private Methods --

        #region DB接続/切断
        /// <summary>
        /// 接続文字列作成
        /// </summary>
        /// <returns></returns>
        private string CreateConnectionString(string Host, string DbName, string User, string Password)
        {
            string ConnectionString =
                $"Server={Host};"
                + "Port=5432;"
                + $"Database={DbName};"
                + $"User ID={User};"
                + $"Password={Password};";
            return ConnectionString;
            //SqlConnectionStringBuilder sb = null;
            //try
            //{
            //    sb = new SqlConnectionStringBuilder();
            //    sb.DataSource = Host;
            //    sb.IntegratedSecurity = false;//Windows認証でのログインしない
            //    sb.UserID = User;
            //    sb.Password = Password;
            //    sb.InitialCatalog = DbName;
            //}
            //catch (Exception ex)
            //{
            //    _log.Error(ex);
            //}
            //return sb != null ? sb.ToString() : "";
        }

        private void OpenDBConnection()
        {
            var conn = _conn;
            var connectionString = _connectionString;

            if (conn != null)
            {
                //DB接続が切れていたら、再度接続を行う
                if (conn.State != ConnectionState.Open)
                {
                    _conn = new NpgsqlConnection(connectionString);
                    conn = _conn;
                }
                else
                {
                    return;
                }
            }
            else
            {
                _conn = new NpgsqlConnection(connectionString);
                conn = _conn;
            }

            conn.Open();
        }

        #endregion

        #region SQL実行
        /// <summary>
        /// DB処理開始
        /// </summary>
        /// <param name="useTrans"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        protected bool DbStart(bool useTrans, string name)
        {
            _currentCmdName = name;
            _currentUseTran = useTrans;

            //接続先コネクション取得
            var conn = _conn;

            _log.Debug(string.Format(LogMsg.DbStart, name));

            //実行時間計測開始
            _sw.Reset();
            _sw.Start();

            if (useTrans)
            {
                try
                {
                    //トランザクション開始
                    _tran = conn.BeginTransaction();
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                    //再接続
                    OpenDBConnection();
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// DB処理終了
        /// </summary>
        protected bool DbEnd(bool result)
        {
            var ret = true;

            if (_currentUseTran)
            {
                //トランザクションを使用する
                if (result)
                {
                    //コミット
                    try
                    {
                        if (null != _tran)
                        {
                            _tran.Commit();
                            _tran.Dispose();
                            _tran = null;
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error(ex);
                        ret = false;
                    }
                    //時間計測終了
                    _sw.Stop();
                    _log.Info(string.Format(LogMsg.DbCommit, _sw.ElapsedMilliseconds, _currentCmdName));

                }
                else
                {
                    //ロールバック
                    try
                    {
                        if (null != _tran)
                        {
                            _tran.Rollback();
                            _tran.Dispose();
                            _tran = null;
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error(ex);
                        ret = false;
                    }
                    //時間計測終了
                    _sw.Stop();
                    _log.Info(string.Format(LogMsg.DbRollback, _sw.ElapsedMilliseconds, _currentCmdName));
                }
            }
            else
            {
                //トランザクションを使用しない
                //時間計測終了
                _sw.Stop();
                _log.Info(string.Format(LogMsg.DbEnd, _sw.ElapsedMilliseconds, _currentCmdName));
            }
            return ret;
        }

        protected int ExecuteNonQuery(NpgsqlCommand cmd)
        {
            int ret = -1;

            try
            {
                MeasureSQLSpeedStart(cmd.CommandText);
                ret = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                _sw2.Stop();

                var conn =_conn;
                conn.Close();
                OpenDBConnection(); //もしDB接続が切れていたら DBコネクションを作り直す

                //Exception を上位に戻す（接続切れたことを後々ログ解析するため）
                throw ex;
            }
            finally { MeasureSQLSpeedEnd(); }

            return ret;
        }

        protected int ExecuteSQL(string sql)
        {
            //if (!Locked)
            //    throw new DBNotLockedException();

            var conn = _conn;
            if (conn == null || conn.State != ConnectionState.Open)
                // DB再接続
                OpenDBConnection();

            int ret;
            try
            {
                using (NpgsqlCommand cmd = conn.CreateCommand())
                {
                    if (_tran != null)
                        cmd.Transaction = _tran;
                    cmd.CommandText = sql;
                    MeasureSQLSpeedStart(sql);
                    ret = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                _log.Error(sql, ex);
                throw;
            }
            finally { MeasureSQLSpeedEnd(); }
            return ret;
        }

        /// <summary>
        /// ストアドを実行する
        /// </summary>
        /// <param name="fnc">ストアド名</param>
        /// <param name="pramIn">ストアド引数@P_DATAの値</param>
        /// <returns>OUTPUT無しのパターン</returns>
        internal int ExecuteFunction(string fnc, string pramIn)
        {
            //if (!Locked)
            //    throw new DBNotLockedException();

            var conn = _conn;
            if (conn == null || conn.State != ConnectionState.Open)
                // DB再接続
                OpenDBConnection();

            int ret = 0;
            try
            {
                using (NpgsqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = fnc;
                    cmd.Parameters.Clear();

                    //INPUT
                    NpgsqlParameter pi = cmd.Parameters.Add("@P_DATA", NpgsqlTypes.NpgsqlDbType.Varchar, pramIn.Length);
                    pi.Direction = ParameterDirection.Input;
                    pi.Value = pramIn;

                    // RETURN
                    NpgsqlParameter rv = cmd.Parameters.Add("ReturnValue", NpgsqlTypes.NpgsqlDbType.Integer);
                    rv.Direction = ParameterDirection.ReturnValue;

                    _log.Info($"Stored Call [{fnc}]");

                    MeasureSQLSpeedStart($"{fnc}({pramIn})");
                    ret = cmd.ExecuteNonQuery();

                    _log.Info($"Stored Result [{fnc}] [{rv.ParameterName}:{rv.Value}]");
                    ret = (int)rv.Value;
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw;
            }
            finally { MeasureSQLSpeedEnd(); }
            return ret;
        }
        /// <summary>
        /// ストアドを実行する
        /// </summary>
        /// <param name="fnc">ストアド名</param>
        /// <param name="pramIn">ストアド引数@P_DATAの値</param>
        /// <param name="pramOut">ストアド引数@P_RTNの受け取りバッファ</param>
        /// <returns>OUTPUTありのパターン</returns>
        internal int ExecuteFunction(string fnc, string pramIn, out string pramOut)
        {
            pramOut = "";
            //if (!Locked)
            //    throw new DBNotLockedException();

            var conn = _conn;
            if (conn == null || conn.State != ConnectionState.Open)
                // DB再接続
                OpenDBConnection();

            int ret = 0;
            try
            {
                using (NpgsqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = fnc;
                    cmd.Parameters.Clear();

                    //INPUT
                    NpgsqlParameter pi = cmd.Parameters.Add("@P_DATA", NpgsqlTypes.NpgsqlDbType.Varchar, pramIn.Length);
                    pi.Direction = ParameterDirection.Input;
                    pi.Value = pramIn;

                    //OUTPUT
                    NpgsqlParameter po = cmd.Parameters.Add("@P_RTN", NpgsqlTypes.NpgsqlDbType.Varchar, 10);
                    po.Direction = ParameterDirection.Output;

                    // RETURN
                    NpgsqlParameter rv = cmd.Parameters.Add("ReturnValue", NpgsqlTypes.NpgsqlDbType.Integer);
                    rv.Direction = ParameterDirection.ReturnValue;

                    _log.Info($"Stored Call [{fnc}]");

                    MeasureSQLSpeedStart($"{fnc}({pramIn})");
                    ret = cmd.ExecuteNonQuery();

                    pramOut = po.Value.ToString();
                    _log.Info($"Stored Result [{fnc}] [{rv.ParameterName}:{rv.Value.ToString()}][{po.ParameterName}:{po.Value.ToString()}]");
                    ret = (int)rv.Value;
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw;
            }
            finally { MeasureSQLSpeedEnd(); }
            return ret;
        }

        protected NpgsqlDataReader ExecuteReader(string sql, CommandBehavior commandBehavior)
        {
            var conn = _conn;
            var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            if (_currentUseTran && _tran != null)
            { cmd.Transaction = _tran; }
            NpgsqlDataReader reader = null;

            try
            {
                MeasureSQLSpeedStart(sql);
                reader = cmd.ExecuteReader(commandBehavior);
            }
            catch (Exception ex)
            {
                conn.Close();
                OpenDBConnection(); //もしDB接続が切れていたら DBコネクションを作り直す

                //Exception を上位に戻す（接続切れたことを後々ログ解析するため）
                throw ex;
            }
            finally { MeasureSQLSpeedEnd(); }

            return reader;
        }

        /// <summary>
        /// DataReaderから文字列型でデータを取得する
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="colName"></param>
        /// <returns></returns>
        protected string ReadString(NpgsqlDataReader reader, string colName)
        {
            var ret = "";
            if (null != reader)
            {
                var obj = reader[colName];
                if (null != obj && DBNull.Value != obj)
                {
                    ret = obj.ToString();
                }
            }
            return ret;
        }
        #endregion

        #region SQL速度計測
        /// <summary>
        /// 実行時間計測用ストップウォッチ(SQL単発)
        /// </summary>
        private readonly Stopwatch _sw2 = new Stopwatch();
        private string _measuringSql = "";
        private void MeasureSQLSpeedStart(string sql)
        {
            _measuringSql = sql;
            //実行時間計測開始
            _sw2.Reset();
            _sw2.Start();
        }
        private void MeasureSQLSpeedEnd()
        {
            //時間計測終了
            _sw2.Stop();
            if (_sw2.ElapsedMilliseconds >= 1000)
            { //１秒以上かかった
                _log.Info(string.Format(LogMsg.DbMeasureSpeed, _sw.ElapsedMilliseconds, _currentCmdName, _measuringSql));
            }
        }
        #endregion

        #endregion
    }
    #endregion


}
