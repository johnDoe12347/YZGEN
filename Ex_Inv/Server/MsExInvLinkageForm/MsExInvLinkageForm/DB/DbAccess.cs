using MsExInvLinkageForm;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;

//using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;

namespace MsExInvLinkage
{
    internal class DbAccess : DbAccessBase
    {
        #region -- Fields --

        private string _strSql = "";
        #endregion

        #region -- public Methods --

        internal bool MergePortSchedule(VsSnd data, MstNacc mstNacc)
        {
            var ret = false;
            var sql = "";
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                //入港予定テーブルの型に仕立てる
                //var record = new MstPortschedule();
                var record = data.ToMstPortschedule();

                //新規：N　更新：R　削除：D
                if (data.RegistKind == "D")
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=1,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}', ");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("VESSEL_CD")} = {record.VesselCd.ToSqlStr()} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("IMP_VOYAGE_NO")} = {record.ImpVoyageNo.ToSqlStr()} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("EXP_VOYAGE_NO")} = {record.ExpVoyageNo.ToSqlStr()}");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    var isExists = false;
                    //既存データを取得
                    //既存データチェック
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("VESSEL_CD")} = {record.VesselCd.ToSqlStr()} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("IMP_VOYAGE_NO")} = {record.ImpVoyageNo.ToSqlStr()} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("EXP_VOYAGE_NO")} = {record.ExpVoyageNo.ToSqlStr()}");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                isExists = true;
                        }
                    }

                    if (isExists)
                    { //既存データあり
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;
                            var sb = new StringBuilder();
                            sb.Append($"update {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} set ");
                            sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")}={record.ShippingCd.ToSqlStr()},");
                            //sb.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")}={record.VesselCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("CALL_SIGN")}={record.CallSign.ToSqlStr()},");
                            //sb.Append($"{Utility.ToStrSqlColumn("IMP_VOYAGE_NO")}={record.ImpVoyageNo.ToSqlStr()},");
                            //sb.Append($"{Utility.ToStrSqlColumn("EXP_VOYAGE_NO")}={record.ExpVoyageNo.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")}={record.OperatorImpVoyageNo.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("OPERATOR_EXP_VOYAGE_NO")}={record.OperatorExpVoyageNo.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")}={record.OperatorCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("ETA")}={Utility.ToSqlStrDateTime(record.Eta)},");
                            sb.Append($"{Utility.ToStrSqlColumn("ETD")}={Utility.ToSqlStrDateTime(record.Etd)},");
                            sb.Append($"{Utility.ToStrSqlColumn("PORT_OF_CALL_CD")}={record.PortOfCallCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("YARD_BLOCK_ID")}={record.YardBlockId.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("IS_OFF_DOCK")}={record.IsOffDock},");
                            sb.Append($"{Utility.ToStrSqlColumn("INNER_FLG")}={record.InnerFlg},");
                            sb.Append($"{Utility.ToStrSqlColumn("ROUTES_CD")}={record.RoutesCd.ToSqlStr()},");
                            if (!string.IsNullOrWhiteSpace(record.LocalImpVoyageNo))
                            {
                                sb.Append($"{Utility.ToStrSqlColumn("LOCAL_IMP_VOYAGE_NO")}={record.LocalImpVoyageNo.ToSqlStr()},");
                            }
                            if (!string.IsNullOrWhiteSpace(record.LocalExpVoyageNo))
                            {
                                sb.Append($"{Utility.ToStrSqlColumn("LOCAL_EXP_VOYAGE_NO")}={record.LocalExpVoyageNo.ToSqlStr()},");
                            }
                            sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                            sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}', ");
                            sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                            sb.Append($"where {Utility.ToStrSqlColumn("VESSEL_CD")} = {record.VesselCd.ToSqlStr()} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("IMP_VOYAGE_NO")} = {record.ImpVoyageNo.ToSqlStr()} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("EXP_VOYAGE_NO")} = {record.ExpVoyageNo.ToSqlStr()}");

                            sql = sb.ToString();
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    { //既存データ無し
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;

                            var sb1 = new StringBuilder();
                            var sb2 = new StringBuilder();
                            sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                            sb2.Append($"{record.ShippingCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                            sb2.Append($"{record.VesselCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("CALL_SIGN")},");
                            sb2.Append($"{record.CallSign.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("IMP_VOYAGE_NO")},");
                            sb2.Append($"{record.ImpVoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("EXP_VOYAGE_NO")},");
                            sb2.Append($"{record.ExpVoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")},");
                            sb2.Append($"{record.OperatorImpVoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_EXP_VOYAGE_NO")},");
                            sb2.Append($"{record.OperatorExpVoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                            sb2.Append($"'ROKKO',");
                            //sb2.Append($"{record.OperatorCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("ETA")},");
                            sb2.Append($"{Utility.ToSqlStrDateTime(record.Eta)},");
                            sb1.Append($"{Utility.ToStrSqlColumn("ETD")},");
                            sb2.Append($"{Utility.ToSqlStrDateTime(record.Etd)},");
                            sb1.Append($"{Utility.ToStrSqlColumn("PORT_OF_CALL_CD")},");
                            sb2.Append($"{record.PortOfCallCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("YARD_BLOCK_ID")},");
                            sb2.Append($"{record.YardBlockId.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("IS_OFF_DOCK")},");
                            sb2.Append($"{record.IsOffDock},");
                            sb1.Append($"{Utility.ToStrSqlColumn("INNER_FLG")},");
                            sb2.Append($"{record.InnerFlg},");
                            sb1.Append($"{Utility.ToStrSqlColumn("ROUTES_CD")},");
                            sb2.Append($"{record.RoutesCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("LOCAL_IMP_VOYAGE_NO")},");
                            sb2.Append($"{record.LocalImpVoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("LOCAL_EXP_VOYAGE_NO")},");
                            sb2.Append($"{record.LocalExpVoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                            sb2.Append($"0,");
                            sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                            sb2.Append($"'{UpdateUser}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                            sb2.Append($"{Sysdate}");

                            sql = $"insert into {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ({sb1.ToString()}) values ({sb2.ToString()})";
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_SysemException;
                mstNacc.Message = ErrMsg.SysemException;
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool MergeSubPortSchedule(VsSnd data, MstNacc mstNacc)
        {
            var ret = false;
            var sql = "";
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                //入港予定テーブルの型に仕立てる
                var record = data.ToMstPortschedule();

                //親船社の本船データを取得
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("VESSEL_CD")} = {record.VesselCd.ToSqlStr()} ");
                    if (!string.IsNullOrWhiteSpace(record.ImpVoyageNo))
                        sb.Append($"and {Utility.ToStrSqlColumn("IMP_VOYAGE_NO")} = {record.ImpVoyageNo.ToSqlStr()} ");

                    if (!string.IsNullOrWhiteSpace(record.ExpVoyageNo))
                        sb.Append($"and {Utility.ToStrSqlColumn("EXP_VOYAGE_NO")} = {record.ExpVoyageNo.ToSqlStr()}");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            record.MasterCooperationPortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                        }
                    }
                }
                if (record.MasterCooperationPortScheduleId <= 0)
                {
                    return ret;
                }

                //新規：N　更新：R　削除：D
                if (data.RegistKind == "D")
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=1,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}', ");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("MASTER_COOPERATION_PORT_SCHEDULE_ID")} = {record.MasterCooperationPortScheduleId.ToSqlStr()} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("LOCAL_IMP_VOYAGE_NO")} = {record.LocalImpVoyageNo.ToSqlStr()} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("LOCAL_EXP_VOYAGE_NO")} = {record.LocalExpVoyageNo.ToSqlStr()} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("SHIPPING_CD")} = {record.OperatorCd.ToSqlStr()} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {

                    //既存データを取得
                    //既存データチェック
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("MASTER_COOPERATION_PORT_SCHEDULE_ID")} = {record.MasterCooperationPortScheduleId.ToSqlStr()} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("LOCAL_IMP_VOYAGE_NO")} = {record.LocalImpVoyageNo.ToSqlStr()} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("LOCAL_EXP_VOYAGE_NO")} = {record.LocalExpVoyageNo.ToSqlStr()} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("SHIPPING_CD")} = {record.ShippingCd.ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                record.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                            }
                        }
                    }

                    if (record.PortScheduleId == 0)
                    {
                        using (var cmd = new NpgsqlCommand())
                        {
                            var sb = new StringBuilder();
                            sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                            sb.Append($"where {Utility.ToStrSqlColumn("MASTER_COOPERATION_PORT_SCHEDULE_ID")} = {record.MasterCooperationPortScheduleId.ToSqlStr()} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("SHIPPING_CD")} = {record.ShippingCd.ToSqlStr()} ");
                            sb.Append($"and ( {Utility.ToStrSqlColumn("LOCAL_IMP_VOYAGE_NO")} IS NOT NULL ");
                            sb.Append($"and {Utility.ToStrSqlColumn("LOCAL_IMP_VOYAGE_NO")} = {record.LocalImpVoyageNo.ToSqlStr()} ) ");
                            sb.Append($"or ( {Utility.ToStrSqlColumn("LOCAL_EXP_VOYAGE_NO")} IS NOT NULL ");
                            sb.Append($"and {Utility.ToStrSqlColumn("LOCAL_EXP_VOYAGE_NO")} = {record.LocalExpVoyageNo.ToSqlStr()} ) ");
                            sql = sb.ToString();

                            cmd.Connection = _conn;
                            cmd.CommandText = sql;

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    record.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                                }
                            }
                        }
                    }

                    if (record.PortScheduleId > 0)
                    { //既存データあり
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;
                            var sb = new StringBuilder();
                            sb.Append($"update {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} set ");
                            sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                            sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}', ");
                            sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ,");

                            var updateParts = new List<string>();

                            if (!string.IsNullOrWhiteSpace(record.OperatorImpVoyageNo))
                                updateParts.Add($"{Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")}={record.OperatorImpVoyageNo.ToSqlStr()}");
                            if (!string.IsNullOrWhiteSpace(record.OperatorExpVoyageNo))
                                updateParts.Add($"{Utility.ToStrSqlColumn("OPERATOR_EXP_VOYAGE_NO")}={record.OperatorExpVoyageNo.ToSqlStr()}");
                            if (!string.IsNullOrWhiteSpace(record.LocalImpVoyageNo))
                                updateParts.Add($"{Utility.ToStrSqlColumn("LOCAL_IMP_VOYAGE_NO")}={record.LocalImpVoyageNo.ToSqlStr()}");
                            if (!string.IsNullOrWhiteSpace(record.LocalExpVoyageNo))
                                updateParts.Add($"{Utility.ToStrSqlColumn("LOCAL_EXP_VOYAGE_NO")}={record.LocalExpVoyageNo.ToSqlStr()}");

                            if (updateParts.Any())
                                sb.Append(string.Join(", ", updateParts));

                            sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {record.PortScheduleId} ");

                            sql = sb.ToString();
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    { //既存データ無し
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;

                            var sb1 = new StringBuilder();
                            var sb2 = new StringBuilder();
                            sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                            sb2.Append($"{record.ShippingCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("MASTER_COOPERATION_PORT_SCHEDULE_ID")},");
                            sb2.Append($"{record.MasterCooperationPortScheduleId.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")},");
                            sb2.Append($"{record.OperatorImpVoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_EXP_VOYAGE_NO")},");
                            sb2.Append($"{record.OperatorExpVoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("LOCAL_IMP_VOYAGE_NO")},");
                            sb2.Append($"{record.LocalImpVoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("LOCAL_EXP_VOYAGE_NO")},");
                            sb2.Append($"{record.LocalExpVoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                            sb2.Append($"0,");
                            sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                            sb2.Append($"'{UpdateUser}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                            sb2.Append($"{Sysdate}");

                            sql = $"insert into {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ({sb1.ToString()}) values ({sb2.ToString()})";
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_SysemException;
                mstNacc.Message = ErrMsg.SysemException;
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }


        internal bool MergeBl(ImbExbSnd data, MstNacc mstNacc)
        {
            var ret = false;
            var sql = "";
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                //B/lテーブルの型に仕立てる
                var record = data.ToMstBl();

                //コールサインしか無いので本船IDを取得
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_VESSELS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CALL_SIGN")} = {data.CallSign.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistCallSign, data.CallSign);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistCallSign;
                            return false;
                        }
                        record.VesselCd = reader["VESSEL_CD"].ToString();
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {record.VesselCd.ToSqlStr()} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("IMP_VOYAGE_NO")} = {record.VoyageNo.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistPortScheduleDsVoy, record.VesselCd, record.VoyageNo);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistPortScheduleDsVoy;
                            return false;
                        }
                        record.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                    }
                }

                //新規：N　更新：R　削除：D
                if (data.RegistKind == "D")
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_BL")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=1,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}', ");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {record.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BL_NO")} = {record.BlNo.ToSqlStr()} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    var isExists = false;
                    //既存データを取得
                    //既存データチェック
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_BL")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {record.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BL_NO")} = {record.BlNo.ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                isExists = true;
                        }
                    }

                    if (isExists)
                    { //既存データあり
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;
                            var sb = new StringBuilder();
                            sb.Append($"update {Utility.ToStrSqlTable("MST_BL")} set ");
                            sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                            sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                            sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                            sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {record.PortScheduleId} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("BL_NO")} = {record.BlNo.ToSqlStr()} ");

                            sql = sb.ToString();
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    { //既存データ無し
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;

                            var sb1 = new StringBuilder();
                            var sb2 = new StringBuilder();
                            sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                            sb2.Append($"{record.BlNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                            sb2.Append($"{record.PortScheduleId},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                            sb2.Append($"'{Operator}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                            sb2.Append($"{record.VesselCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                            sb2.Append($"{record.VoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                            sb2.Append($"{record.ShippingCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                            sb2.Append($"0,");
                            sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                            sb2.Append($"'{UpdateUser}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                            sb2.Append($"{Sysdate}");

                            sql = $"insert into {Utility.ToStrSqlTable("MST_BL")} ({sb1.ToString()}) values ({sb2.ToString()})";
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_SysemException;
                mstNacc.Message = ErrMsg.SysemException;
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool MergeBooking(ImbExbSnd data, MstNacc mstNacc)
        {
            var ret = false;
            var sql = "";
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                //B/lテーブルの型に仕立てる
                var record = data.ToMstBooking();

                //コールサインしか無いので本船IDを取得
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_VESSELS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CALL_SIGN")} = {data.CallSign.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistCallSign, data.CallSign);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistCallSign;
                            return false;
                        }
                        record.VesselCd = reader["VESSEL_CD"].ToString();
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {record.VesselCd.ToSqlStr()} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("EXP_VOYAGE_NO")} = {record.VoyageNo.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistPortScheduleLdVoy, record.VesselCd, record.VoyageNo);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistPortScheduleLdVoy;
                            return false;
                        }
                        record.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                    }
                }

                //新規：N　更新：R　削除：D
                if (data.RegistKind == "D")
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_BOOKING")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=1,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}', ");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {record.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_NO")} = {record.BookingNo.ToSqlStr()} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    var isExists = false;
                    //既存データを取得
                    //既存データチェック
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_BOOKING")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {record.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_NO")} = {record.BookingNo.ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                isExists = true;
                        }
                    }

                    if (isExists)
                    { //既存データあり
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;
                            var sb = new StringBuilder();
                            sb.Append($"update {Utility.ToStrSqlTable("MST_BOOKING")} set ");
                            sb.Append($"{Utility.ToStrSqlColumn("IS_DUMMY")}={record.IsDummy},");
                            sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                            sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                            sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                            sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {record.PortScheduleId} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_NO")} = {record.BookingNo.ToSqlStr()} ");

                            sql = sb.ToString();
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    { //既存データ無し
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;

                            var sb1 = new StringBuilder();
                            var sb2 = new StringBuilder();
                            sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                            sb2.Append($"{record.BookingNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                            sb2.Append($"{record.PortScheduleId},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                            sb2.Append($"'{Operator}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                            sb2.Append($"{record.VesselCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                            sb2.Append($"{record.VoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                            sb2.Append($"{record.ShippingCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("IS_DUMMY")},");
                            sb2.Append($"{record.IsDummy},");
                            sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                            sb2.Append($"0,");
                            sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                            sb2.Append($"'{UpdateUser}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                            sb2.Append($"{Sysdate}");

                            sql = $"insert into {Utility.ToStrSqlTable("MST_BOOKING")} ({sb1.ToString()}) values ({sb2.ToString()})";
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    //Bookingの枠を登録
                    if (data.ExportRreserveCount.ToInt() > 0)
                    {
                        RegistBookingReserve(data, mstNacc, record);
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_SysemException;
                mstNacc.Message = ErrMsg.SysemException;
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool MergeBlContainer(ImcExcSnd data, MstNacc mstNacc)
        {
            var ret = false;
            var sql = "";
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                //B/Lテーブルの型に仕立てる
                var recordBl = data.ToMstBl();
                var recordCntr = data.ToMstContainer();

                //コールサインしか無いので本船IDを取得
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_VESSELS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CALL_SIGN")} = {data.CallSign.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistCallSign, data.CallSign);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistCallSign;
                            return false;
                        }
                        recordBl.VesselCd = reader["VESSEL_CD"].ToString();
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {recordBl.VesselCd.ToSqlStr()} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("IMP_VOYAGE_NO")} = {recordBl.VoyageNo.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistPortScheduleDsVoy, recordBl.VesselCd, recordBl.VoyageNo);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistPortScheduleDsVoy;
                            return false;
                        }
                        recordBl.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_BL")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordBl.PortScheduleId} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("BL_NO")} = {recordBl.BlNo.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            //B/Lが登録されていない
                            mstNacc.Message = string.Format(ErrMsg.NotExistBl, recordBl.BlNo);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExitBl;
                            return false;
                        }
                        recordBl.BlId = reader["BL_ID"].ToString().ToInt();
                    }
                }

                recordCntr.VesselCd = recordBl.VesselCd;
                recordCntr.PortScheduleId = recordBl.PortScheduleId;
                recordCntr.BlId = recordBl.BlId;

                //新規：N　更新：R　削除：D
                if (data.RegistKind == "D")
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=1,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}', ");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BL_ID")} = {recordCntr.BlId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    //まずB/L情報更新
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;
                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_BL")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")}={recordBl.ShippingCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("POR")}={recordBl.Por.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("POD")}={recordBl.Pod.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("POL")}={recordBl.Pol.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}={recordBl.ReturnPlaceCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("TEMP_DS_REASON_CD")}={recordBl.TempDsReasonCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordBl.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BL_ID")} = {recordBl.BlId} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }

                    var isExists = false;
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BL_ID")} = {recordCntr.BlId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                isExists = true;
                        }
                    }

                    if (isExists)
                    { //既存データあり
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;
                            var sb = new StringBuilder();
                            sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} set ");
                            sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")}={recordCntr.ContainerNo.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")}={recordCntr.ContainerSize.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")}={recordCntr.ContainerType.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")}={recordCntr.ContainerHeight.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")}={recordCntr.FreightformCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")}={recordCntr.PortScheduleId},");
                            sb.Append($"{Utility.ToStrSqlColumn("BL_ID")}={recordCntr.BlId},");
                            sb.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")}=1,");
                            sb.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")}='{Operator}',");
                            sb.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")}={recordCntr.VesselCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")}={recordCntr.VoyageNo.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")}={recordCntr.ShippingCd.ToSqlStr()},");
                            //sb.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")}='IMRV',");
                            sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}={recordCntr.ReturnPlaceCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("POD")}={recordCntr.Pod.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("POL")}={recordCntr.Pol.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("MOVEMENT_PLACE_CD")}={recordCntr.MovementPlaceCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("MOVEMENT")}={recordCntr.Delivery.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                            sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                            sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                            sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("BL_ID")} = {recordCntr.BlId} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");

                            sql = sb.ToString();
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    { //既存データ無し
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;

                            var sb1 = new StringBuilder();
                            var sb2 = new StringBuilder();
                            sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                            sb2.Append($"{recordCntr.ContainerNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                            sb2.Append($"{recordCntr.ContainerSize.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                            sb2.Append($"{recordCntr.ContainerType.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                            sb2.Append($"{recordCntr.ContainerHeight.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                            sb2.Append($"{recordCntr.FreightformCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                            sb2.Append($"{recordCntr.PortScheduleId},");
                            sb1.Append($"{Utility.ToStrSqlColumn("BL_ID")},");
                            sb2.Append($"{recordCntr.BlId},");
                            sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                            sb2.Append($"1,");
                            sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                            sb2.Append($"'{Operator}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                            sb2.Append($"{recordCntr.VesselCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                            sb2.Append($"{recordCntr.VoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                            sb2.Append($"{recordCntr.ShippingCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")},");
                            sb2.Append($"'IMRV',");
                            sb1.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")},");
                            sb2.Append($"{recordCntr.ReturnPlaceCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                            sb2.Append($"{recordCntr.Pod.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("POL")},");
                            sb2.Append($"{recordCntr.Pol.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("MOVEMENT_PLACE_CD")},");
                            sb2.Append($"{recordCntr.MovementPlaceCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("MOVEMENT")},");
                            sb2.Append($"{recordCntr.Delivery.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                            sb2.Append($"0,");
                            sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                            sb2.Append($"'{UpdateUser}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                            sb2.Append($"{Sysdate}");

                            sql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    InsertMstBlMstContainer(recordCntr.PortScheduleId, recordCntr.BlId, recordCntr.ContainerNo);

                    if (!MergeContainerMaster(recordCntr, mstNacc))
                    {
                        mstNacc.Message = string.Format(ErrMsg.FailRegistContainerMaster, recordCntr.ContainerNo);
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_FailRegistContainerMaster;
                        return false;
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_SysemException;
                mstNacc.Message = ErrMsg.SysemException;
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        private bool InsertMstBlMstContainer(int? portScheduleId, int? blId, string containerNo)
        {
            if (!portScheduleId.HasValue || portScheduleId == 0) return false;
            if (!blId.HasValue || blId == 0) return false;

            var ret = false;
            var sql = "";
            try
            {
                var containerInfoId = 0;
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("BL_ID")} = {blId} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {containerNo.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        //データ無し
                        if (!reader.Read())
                            return ret;

                        containerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                    }
                }

                ret = InsertMstBlMstContainer(portScheduleId, blId, containerInfoId);
            }
            catch (Exception ex)
            {
                _log.Error(sql);
                throw ex;
            }
            return ret;
        }

        private bool InsertMstBlMstContainer(int? portScheduleId, int? blId, int? containerInfoId)
        {
            if (!portScheduleId.HasValue || portScheduleId == 0) return false;
            if (!blId.HasValue || blId == 0) return false;
            if (!containerInfoId.HasValue || containerInfoId == 0) return false;

            var ret = false;
            var sql = "";
            try
            {
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MstBlMstContainer")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("BlsBlId")} = {blId} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("ContainersContainerInfoId")} = {containerInfoId} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        //データが既にあるなら正常終了
                        if (reader.Read())
                            return true;
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = _conn;

                    var sb1 = new StringBuilder();
                    var sb2 = new StringBuilder();
                    sb1.Append($"{Utility.ToStrSqlColumn("BlsBlId")},");
                    sb2.Append($"{blId},");
                    sb1.Append($"{Utility.ToStrSqlColumn("ContainersContainerInfoId")}");
                    sb2.Append($"{containerInfoId}");

                    sql = $"insert into {Utility.ToStrSqlTable("MstBlMstContainer")} ({sb1.ToString()}) values ({sb2.ToString()})";
                    cmd.CommandText = sql;
                    cmd.ExecuteNonQuery();
                }
                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(sql);
                throw ex;
            }
            return ret;

        }

        private bool MergeContainerMaster(MstContainer mstContainer, MstNacc mstNacc)
        {
            var ret = false;
            var sql = "";
            bool isExitCntrInWork = true;
            try
            {
                var isExists = false;
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_CONTAINERS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_NO")} = {mstContainer.ContainerNo.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isExists = true;
                            _conn.Close();
                            if (HandleIsExistContainerNo(mstContainer.ContainerNo.ToSqlStr()))
                                isExitCntrInWork = false;
                        }
                    }
                }
                if (isExists && isExitCntrInWork)
                { //既存データあり
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MSM_CONTAINERS")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE_CD")}={mstContainer.ContainerSize.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE_CD")}={mstContainer.ContainerType.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT_CD")}={mstContainer.ContainerHeight.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_NO")} = {mstContainer.ContainerNo.ToSqlStr()} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (!isExists)
                { //既存データ無し
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                        sb2.Append($"{mstContainer.ContainerNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE_CD")},");
                        sb2.Append($"{mstContainer.ContainerSize.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE_CD")},");
                        sb2.Append($"{mstContainer.ContainerType.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT_CD")},");
                        sb2.Append($"{mstContainer.ContainerHeight.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'{UpdateUser}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"{Sysdate}");

                        sql = $"insert into {Utility.ToStrSqlTable("MSM_CONTAINERS")} ({sb1.ToString()}) values ({sb2.ToString()})";
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(sql);
                throw ex;
            }
            return ret;
        }

        internal bool MergeBookingContainer(ImcExcSnd data, MstNacc mstNacc)
        {
            var ret = false;
            var sql = "";
            var mstNaccs = new List<MstNacc>();
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                //B/Lテーブルの型に仕立てる
                var recordBooking = data.ToMstBooking();
                var recordCntr = data.ToMstContainer();

                //コールサインしか無いので本船IDを取得
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_VESSELS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CALL_SIGN")} = {data.CallSign.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistCallSign, data.CallSign);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistCallSign;
                            return false;
                        }
                        recordBooking.VesselCd = reader["VESSEL_CD"].ToString();
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {recordBooking.VesselCd.ToSqlStr()} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("EXP_VOYAGE_NO")} = {recordBooking.VoyageNo.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistPortScheduleLdVoy, recordBooking.VesselCd, recordBooking.VoyageNo);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistPortScheduleLdVoy;
                            return false;
                        }
                        recordBooking.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_BOOKING")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordBooking.PortScheduleId} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_NO")} = {recordBooking.BookingNo.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistBooking, recordBooking.BookingNo);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistBooking;
                            return false;
                        }
                        recordBooking.BookingId = reader["BOOKING_ID"].ToString().ToInt();
                    }
                }

                recordCntr.VesselCd = recordBooking.VesselCd;
                recordCntr.PortScheduleId = recordBooking.PortScheduleId;
                recordCntr.BookingId = recordBooking.BookingId;

                //新規：N　更新：R　削除：D
                if (data.RegistKind == "D")
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=1,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}', ");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_ID")} = {recordCntr.BookingId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    //まずBooking情報更新
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;
                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_BOOKING")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")}={Utility.ToSqlStr(recordBooking.ShippingCd)},");
                        sb.Append($"{Utility.ToStrSqlColumn("POR")}={Utility.ToSqlStr(recordBooking.Por)},");
                        sb.Append($"{Utility.ToStrSqlColumn("POD")}={Utility.ToSqlStr(recordBooking.Pod)},");
                        sb.Append($"{Utility.ToStrSqlColumn("POL")}={Utility.ToSqlStr(recordBooking.Pol)},");
                        //sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}={recordBooking.ReturnPlaceCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("FINAL_DESTINATION_CD")}={Utility.ToSqlStr(recordBooking.FinalDestinationCd)},");
                        sb.Append($"{Utility.ToStrSqlColumn("COMMODITY_NM_ENG")}={Utility.ToSqlStr(recordBooking.CommodityNmEng)},");

                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordBooking.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_ID")} = {recordBooking.BookingId} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }

                    var isExists = false;
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_ID")} = {recordCntr.BookingId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isExists = true;
                                recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                            }
                        }
                    }
                    if (!isExists)
                    { //既存データが無ければ次に枠を探す
                        using (var cmd = new NpgsqlCommand())
                        {
                            var sb = new StringBuilder();
                            sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                            sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_ID")} = {recordCntr.BookingId} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_SIZE")} = {recordCntr.ContainerSize.ToSqlStr()} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_TYPE")} = {recordCntr.ContainerType.ToSqlStr()} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_HEIGHT")} = {recordCntr.ContainerHeight.ToSqlStr()} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} is null ");
                            sql = sb.ToString();

                            cmd.Connection = _conn;
                            cmd.CommandText = sql;

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    isExists = true;
                                    recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                                }
                                else
                                {
                                    mstNacc.Message = string.Format(ErrMsg.NotExistContainerNoNull, recordBooking.BookingNo, recordCntr.ContainerSize, recordCntr.ContainerType, recordCntr.ContainerNo);
                                    mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistContainerNoNull;
                                    if (mstNacc.NaccsErrorCd.ToInt() != 0)
                                        mstNaccs.Add(mstNacc);
                                    return false;
                                }
                            }
                        }
                    }
                    if (isExists)
                    { //既存データあり
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;
                            var sb = new StringBuilder();
                            sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} set ");
                            sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")}={recordCntr.ContainerNo.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")}={recordCntr.ContainerSize.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")}={recordCntr.ContainerType.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")}={recordCntr.ContainerHeight.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")}={recordCntr.FreightformCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")}={recordCntr.PortScheduleId},");
                            sb.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")}={recordCntr.BookingId},");
                            sb.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")}=2,");
                            sb.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")}='{Operator}',");
                            sb.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")}={recordCntr.VesselCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")}={recordCntr.VoyageNo.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")}={recordCntr.ShippingCd.ToSqlStr()},");
                            //sb.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")}='EXRV',");
                            sb.Append($"{Utility.ToStrSqlColumn("FINAL_DESTINATION_CD")}={recordCntr.FinalDestinationCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}={recordCntr.ReturnPlaceCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("MOVEMENT_PLACE_CD")}={recordCntr.MovementPlaceCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("POD")}={recordCntr.Pod.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("POL")}={recordCntr.Pol.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("DELIVERY")}={recordCntr.Delivery.ToSqlStr()},");

                            sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                            sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                            sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                            sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {recordCntr.ContainerInfoId} ");
                            //sb.Append($"and {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                            //sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_ID")} = {recordCntr.BookingId} ");

                            sql = sb.ToString();
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    { //既存データ無し
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;

                            var sb1 = new StringBuilder();
                            var sb2 = new StringBuilder();
                            sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                            sb2.Append($"{recordCntr.ContainerNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                            sb2.Append($"{recordCntr.ContainerSize.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                            sb2.Append($"{recordCntr.ContainerType.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                            sb2.Append($"{recordCntr.ContainerHeight.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                            sb2.Append($"{recordCntr.FreightformCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                            sb2.Append($"{recordCntr.PortScheduleId},");
                            sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")},");
                            sb2.Append($"{recordCntr.BookingId},");
                            sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                            sb2.Append($"2,");
                            sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                            sb2.Append($"'{Operator}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                            sb2.Append($"{recordCntr.VesselCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                            sb2.Append($"{recordCntr.VoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                            sb2.Append($"{recordCntr.ShippingCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")},");
                            sb2.Append($"'EXRV',");
                            sb1.Append($"{Utility.ToStrSqlColumn("FINAL_DESTINATION_CD")},");
                            sb2.Append($"{recordCntr.FinalDestinationCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")},");
                            sb2.Append($"{recordCntr.ReturnPlaceCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("MOVEMENT_PLACE_CD")},");
                            sb2.Append($"{recordCntr.MovementPlaceCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                            sb2.Append($"{recordCntr.Pod.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("POL")},");
                            sb2.Append($"{recordCntr.Pol.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("DELIVERY")},");
                            sb2.Append($"{recordCntr.Delivery.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                            sb2.Append($"0,");
                            sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                            sb2.Append($"'{UpdateUser}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                            sb2.Append($"{Sysdate}");

                            sql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (!MergeContainerMaster(recordCntr, mstNacc))
                    {
                        mstNacc.Message = string.Format(ErrMsg.FailRegistContainerMaster, recordCntr.ContainerNo);
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_FailRegistContainerMaster;
                        return false;
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_SysemException;
                mstNacc.Message = ErrMsg.SysemException;
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal List<MstNacc> MergePermitContainer(LstSnd data)
        {
            var ret = false;
            var sql = "";
            var mstNaccs = new List<MstNacc>();
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                //コンテナ許可テーブルの型に仕立てる
                var recordCntr = data.ToMstContainer();
                var recordPermission = data.ToMstPermission();

                //コールサインしか無いので本船IDを取得
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_VESSELS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CALL_SIGN")} = {data.CallSign.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNaccs.Add(new MstNacc
                            {
                                Message = string.Format(ErrMsg.NotExistCallSign, data.CallSign),
                                NaccsErrorCd = ErrMsg.ErrNo_NotExistCallSign
                            });
                            return mstNaccs;
                        }
                        recordCntr.VesselCd = reader["VESSEL_CD"].ToString();
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {recordCntr.VesselCd.ToSqlStr()} ");
                    if (recordCntr.ImpOrExp == 1)
                    {
                        sb.Append($"and {Utility.ToStrSqlColumn("IMP_VOYAGE_NO")} = {recordCntr.VoyageNo.ToSqlStr()} ");
                    }
                    else
                    {
                        sb.Append($"and {Utility.ToStrSqlColumn("EXP_VOYAGE_NO")} = {recordCntr.VoyageNo.ToSqlStr()} ");
                    }
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNaccs.Add(new MstNacc
                            {
                                Message = string.Format(ErrMsg.NotExistPortScheduleVoy, recordCntr.VesselCd, recordCntr.VoyageNo),
                                NaccsErrorCd = ErrMsg.ErrNo_NotExistPortScheduleVoy
                            });
                            return mstNaccs;
                        }
                        recordCntr.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNaccs.Add(new MstNacc
                            {
                                Message = string.Format(ErrMsg.NotExistContainerInfo, recordCntr.ContainerNo),
                                NaccsErrorCd = ErrMsg.ErrNo_NotExistContainerInfo
                            });
                            return mstNaccs;
                        }
                        recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                        recordCntr.BlId = reader["BL_ID"].ToString().ToInt();
                        recordCntr.BookingId = reader["BOOKING_ID"].ToString().ToInt();

                        if (recordCntr.ImpOrExp == 1)
                        {
                            if (recordCntr.BlId == 0)
                            {
                                mstNaccs.Add(new MstNacc
                                {
                                    Message = string.Format(ErrMsg.NotExistBlId, data.ContainerNo),
                                    NaccsErrorCd = ErrMsg.ErrNo_NotExitBlId
                                });
                                return mstNaccs;
                            }
                        }
                        else if (recordCntr.ImpOrExp == 2)
                        {
                            if (recordCntr.BookingId == 0)
                            {
                                mstNaccs.Add(new MstNacc
                                {
                                    Message = string.Format(ErrMsg.NotExistBookingId, data.ContainerNo),
                                    NaccsErrorCd = ErrMsg.ErrNo_NotExistBookingId
                                });
                                return mstNaccs;
                            }
                        }
                    }
                }

                recordPermission.PortScheduleId = recordCntr.PortScheduleId;
                recordPermission.ContainerInfoId = recordCntr.ContainerInfoId;
                recordPermission.BlId = recordCntr.BlId;
                recordPermission.BookingId = recordCntr.BookingId;

                if (recordPermission.BlId > 0)
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_BL")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordPermission.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BL_ID")} = {recordPermission.BlId} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                recordPermission.BlNo = reader["BL_NO"].ToString();
                        }
                    }
                }
                if (recordPermission.BookingId > 0)
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_BOOKING")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordPermission.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_ID")} = {recordPermission.BookingId} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                recordPermission.BookingNo = reader["BOOKING_NO"].ToString();
                        }
                    }
                }

                //新規：N　更新：R　削除：D
                if (data.RegistKind == "D")
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_PERMISSION")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=1,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}', ");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {recordCntr.ContainerInfoId} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    ////まずコンテナ情報更新
                    //using (var cmd = new NpgsqlCommand())
                    //{
                    //    cmd.Connection = _conn;
                    //    var sb = new StringBuilder();
                    //    sb.Append($"update {Utility.ToStrSqlTable("MST_BOOKING")} set ");
                    //    sb.Append($"{Utility.ToStrSqlColumn("POR")}={Utility.ToSqlStr(recordBooking.Por)},");
                    //    sb.Append($"{Utility.ToStrSqlColumn("POD")}={Utility.ToSqlStr(recordBooking.Pod)},");
                    //    sb.Append($"{Utility.ToStrSqlColumn("POL")}={Utility.ToSqlStr(recordBooking.Pol)},");
                    //    //sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}={recordBooking.ReturnPlaceCd.ToSqlStr()},");
                    //    sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                    //    sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                    //    sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                    //    sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordBooking.PortScheduleId} ");
                    //    sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_ID")} = {recordBooking.BookingId} ");

                    //    sql = sb.ToString();
                    //    cmd.CommandText = sql;
                    //    cmd.ExecuteNonQuery();
                    //}

                    var isExists = false;
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_PERMISSION")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {recordCntr.ContainerInfoId} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                isExists = true;
                        }
                    }

                    if (isExists)
                    { //既存データあり
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;
                            var sb = new StringBuilder();
                            sb.Append($"update {Utility.ToStrSqlTable("MST_PERMISSION")} set ");
                            sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")}={recordPermission.ContainerNo.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")}={recordPermission.ImpOrExp},");
                            if (recordPermission.ImpOrExp == 1)
                            {
                                sb.Append($"{Utility.ToStrSqlColumn("BL_ID")}={recordPermission.BlId},");
                                sb.Append($"{Utility.ToStrSqlColumn("BL_NO")}={recordPermission.BlNo.ToSqlStr()},");
                            }
                            else
                            {
                                sb.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")}={recordPermission.BookingId},");
                                sb.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")}={recordPermission.BookingNo.ToSqlStr()},");
                            }
                            sb.Append($"{Utility.ToStrSqlColumn("DS_LIST_NO")}={recordPermission.DsListNo.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("LD_LIST_NO")}={recordPermission.LdListNo.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("DS_LIST_DATE")}={Utility.ToSqlStrDateTime(recordPermission.DsListDate)},");
                            sb.Append($"{Utility.ToStrSqlColumn("LD_LIST_DATE")}={Utility.ToSqlStrDateTime(recordPermission.LdListDate)},");
                            sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                            sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                            sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                            sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordPermission.PortScheduleId} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {recordPermission.ContainerInfoId} ");

                            sql = sb.ToString();
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    { //既存データ無し
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;

                            var sb1 = new StringBuilder();
                            var sb2 = new StringBuilder();
                            sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                            sb2.Append($"{recordPermission.PortScheduleId},");
                            sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                            sb2.Append($"{recordPermission.ContainerInfoId},");
                            sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                            sb2.Append($"{recordPermission.ContainerNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                            sb2.Append($"{recordPermission.ImpOrExp},");
                            if (recordPermission.ImpOrExp == 1)
                            {
                                sb1.Append($"{Utility.ToStrSqlColumn("BL_ID")},");
                                sb2.Append($"{recordPermission.BlId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                sb2.Append($"{recordPermission.BlNo.ToSqlStr()},");
                            }
                            else
                            {
                                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")},");
                                sb2.Append($"{recordPermission.BookingId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                                sb2.Append($"{recordPermission.BookingNo.ToSqlStr()},");
                            }
                            sb1.Append($"{Utility.ToStrSqlColumn("DS_LIST_NO")},");
                            sb2.Append($"{recordPermission.DsListNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("LD_LIST_NO")},");
                            sb2.Append($"{recordPermission.LdListNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("DS_LIST_DATE")},");
                            sb2.Append($"{Utility.ToSqlStrDateTime(recordPermission.DsListDate)},");
                            sb1.Append($"{Utility.ToStrSqlColumn("LD_LIST_DATE")},");
                            sb2.Append($"{Utility.ToSqlStrDateTime(recordPermission.LdListDate)},");
                            sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                            sb2.Append($"0,");
                            sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                            sb2.Append($"'{UpdateUser}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                            sb2.Append($"{Sysdate}");

                            sql = $"insert into {Utility.ToStrSqlTable("MST_PERMISSION")} ({sb1.ToString()}) values ({sb2.ToString()})";
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
                mstNaccs.Add(new MstNacc
                {
                    Message = ErrMsg.SysemException,
                    NaccsErrorCd = ErrMsg.ErrNo_SysemException
                });
            }
            finally
            {
                DbEnd(ret);
            }
            return mstNaccs;
        }

        internal bool RegistActResult(ActHSnd dataH, ActDSnd dataD, MstNacc mstNacc)
        {
            var ret = false;
            var sql = "";
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                //コンテナ許可テーブルの型に仕立てる
                var recordCntr = dataD.ToMstContainer();
                var recordPermission = dataD.ToMstPermission();
                var recordWork = dataD.ToYotWorkSchedule();
                recordCntr.InventoryStatus = recordWork.InventoryStatusTo;

                var damageCodeRank = string.Concat(dataD.DamageCode, dataD.DamageRank);
                recordCntr.RankCd = damageCodeRank;
                recordWork.DamageSoundDiv = damageCodeRank;

                var setReeferUnit = "";
                var setReeferTemp = "";

                if (!string.IsNullOrEmpty(recordCntr.SetReeferTemp) && recordCntr.SetReeferTemp.Length > 1)
                {
                    setReeferUnit = recordCntr.SetReeferTemp.Substring(0, 1);
                    setReeferTemp = recordCntr.SetReeferTemp.Substring(1).TrimStart('+');
                }

                if (setReeferUnit == "F")
                    recordCntr.SetReeferUnit = 1;

                recordWork.SetReeferTemp = setReeferTemp;

                //コールサインから本船IDを取得
                if (!string.IsNullOrWhiteSpace(dataD.Callsign))
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MSM_VESSELS")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                        sb.Append($"and {Utility.ToStrSqlColumn("CALL_SIGN")} = {dataD.Callsign.TrimEnd().ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                mstNacc.Message = string.Format(ErrMsg.NotExistCallSign.Trim(), dataD.Callsign);
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistCallSign;
                                return false;
                            }
                            recordCntr.VesselCd = reader["VESSEL_CD"].ToString();
                        }
                    }
                    recordWork.VesselCd = recordCntr.VesselCd;
                }

                //SCACから船社IDを取得
                if (!string.IsNullOrWhiteSpace(dataD.ContainerOperator))
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MSM_SHIPPING_LINES")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                        sb.Append($"and {Utility.ToStrSqlColumn("NACCS_CD")} = {dataD.ContainerOperator.TrimEnd().ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                mstNacc.Message = string.Format(ErrMsg.NotExistScac, dataD.ContainerOperator.TrimEnd());
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistScac;
                                return false;
                            }
                            recordCntr.ShippingCd = reader["SHIPPING_CD"].ToString();
                        }
                    }
                    if (recordWork.OperationCd == "VI")
                    { //空返却の場合、親船社に切り替え
                        recordCntr.ShippingCd = GetMainShippingCdOrDefault(recordCntr.ShippingCd);
                    }
                }

                //入港予定ID取得
                if (!string.IsNullOrWhiteSpace(recordCntr.VesselCd))
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                        sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {recordCntr.VesselCd.ToSqlStr()} ");
                        if (recordCntr.ImpOrExp == 1)
                        {
                            sb.Append($"and {Utility.ToStrSqlColumn("IMP_VOYAGE_NO")} = {recordCntr.VoyageNo.ToSqlStr()} ");
                        }
                        else
                        {
                            sb.Append($"and {Utility.ToStrSqlColumn("EXP_VOYAGE_NO")} = {recordCntr.VoyageNo.ToSqlStr()} ");
                        }
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                mstNacc.Message = string.Format(ErrMsg.NotExistPortScheduleVoy, recordCntr.VesselCd, recordCntr.VoyageNo);
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistPortScheduleVoy;
                                return false;
                            }
                            recordCntr.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                        }
                    }
                    recordPermission.PortScheduleId = recordCntr.PortScheduleId;
                }

                //B/L ID取得
                var isExists = false;
                if (!string.IsNullOrWhiteSpace(recordWork.BlNo))
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_BL")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BL_NO")} = {recordWork.BlNo.ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isExists = true;
                                recordCntr.BlId = reader["BL_ID"].ToString().ToInt();
                                recordCntr.ReturnPlaceCd = dataD.OtherCy;
                                recordPermission.BlId = reader["BL_ID"].ToString().ToInt();
                                recordPermission.BlNo = reader["BL_NO"].ToString();
                            }
                        }
                    }

                    // B/L Update or Insert(InsertならCntrInfo更新)
                    var recordBl = dataD.ToMstBl(recordCntr.PortScheduleId, recordCntr.BlId);
                    InsertOrUpdateBl(mstNacc, recordBl);

                    if (recordCntr.BlId == 0 && recordBl.BlId > 0)
                    {
                        recordCntr.BlId = recordBl.BlId;
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;
                            var sb = new StringBuilder();
                            sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} set ");
                            sb.Append($"{Utility.ToStrSqlColumn("BL_ID")}={recordCntr.BlId},");

                            sb.Append($"{Utility.ToStrSqlColumn("POL")}={recordCntr.Pol.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("POD")}={recordCntr.Pod.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("DELIVERY")}={recordCntr.Delivery.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}={recordCntr.ReturnPlaceCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("RANK_CD")}={recordCntr.RankCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")}={recordCntr.FreightformCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("IS_SOC")}={recordCntr.IsSoc},");
                            sb.Append($"{Utility.ToStrSqlColumn("SEAL1")}={recordCntr.Seal1.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")}={Utility.ToSqlStrNumeric(recordCntr.GrossWeight)},");
                            sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_FRONT")}={recordCntr.OverLengthFront},");
                            sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_AFTER")}={recordCntr.OverLengthAfter},");
                            sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_RIGHT")}={recordCntr.OverWideRight},");
                            sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_LEFT")}={recordCntr.OverWideLeft},");
                            sb.Append($"{Utility.ToStrSqlColumn("OVER_TOP")}={recordCntr.OverTop},");
                            sb.Append($"{Utility.ToStrSqlColumn("OVER_SIZE_FLG")}={recordCntr.OverSizeFlg},");
                            sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")}={setReeferTemp.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_UNIT")}={recordCntr.SetReeferUnit},");

                            sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                            sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                            sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                            sb.Append($"where  {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {recordCntr.ContainerInfoId} ");

                            sql = sb.ToString();
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    //B/L-Cntr紐付けテーブル登録
                    InsertMstBlMstContainer(recordCntr.PortScheduleId, recordBl.BlId, recordCntr.ContainerNo);
                }

                //Booking ID取得
                if (!string.IsNullOrWhiteSpace(recordWork.BookingNo))
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_BOOKING")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_NO")} = {recordWork.BookingNo.ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isExists = true;
                                recordCntr.BookingId = reader["BOOKING_ID"].ToString().ToInt();
                                recordCntr.ReturnPlaceCd = reader["RECEIPT_PLACE_CD"].ToString();
                                recordPermission.BookingId = reader["BOOKING_ID"].ToString().ToInt();
                                recordPermission.BookingNo = reader["BOOKING_NO"].ToString();
                            }
                        }
                    }
                }

                //コンテナマスタ登録
                if (!MergeContainerMaster(recordCntr, mstNacc))
                {
                    mstNacc.Message = string.Format(ErrMsg.FailRegistContainerMaster, recordCntr.ContainerNo);
                    mstNacc.NaccsErrorCd = ErrMsg.ErrNo_FailRegistContainerMaster;
                    return false;
                }

                //コンテナ情報登録
                bool isExitCntrInWork = true;
                isExists = false;
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                    if (recordCntr.BlId > 0)
                    {
                        sb.Append($"and {Utility.ToStrSqlColumn("BL_ID")} = {recordCntr.BlId} ");
                    }
                    if (recordCntr.BookingId > 0)
                    {
                        sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_ID")} = {recordCntr.BookingId} ");
                    }
                    sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                    sb.Append($"order by {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} desc");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isExists = true;
                            recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                            recordPermission.ContainerInfoId = recordCntr.ContainerInfoId;
                            recordWork.ContainerInfoId = recordCntr.ContainerInfoId;

                            _conn.Close();
                            if (HandleIsExistContainer(recordCntr.ContainerInfoId))
                                isExitCntrInWork = false;
                        }
                    }
                }

                if (dataH.DataCancelFlag.TrimEnd() == "1")
                {
                    // Fetch Yot Work Result List
                    var workResultList = GetListByContainerInfoId(recordCntr.ContainerInfoId);

                    if (workResultList.Count <= 1)
                    {
                        mstNacc.Message = string.Format(ErrMsg.FailDeleteOneOrLessContainerRecord);
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_FailDeleteOneOrLessContainerRecord;
                        return false;
                    }

                    workResultList = workResultList.OrderByDescending(x => x.WorkEndDt).ToList();

                    if (recordWork.OperationCd != workResultList.FirstOrDefault().OperationCd)
                    {
                        mstNacc.Message = string.Format(ErrMsg.NotDeleteContainerRecord, recordCntr.ContainerNo.TrimEnd());
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotDeleteContainerRecord;
                        return false;
                    }

                    var deleteWorkList = workResultList.Where(x => x.OperationCd == recordWork.OperationCd).ToList();

                    DeleteYotWorkSchedule(deleteWorkList);
                    DeleteYotWorkResult(deleteWorkList);

                    if (deleteWorkList.Count() == workResultList.Count())
                        DeleteMstContainer(recordCntr.ContainerInfoId);

                    workResultList = workResultList.Where(item => !deleteWorkList.Contains(item)).ToList();

                    if (!workResultList.Any())
                    {
                        mstNacc.Message = string.Format(ErrMsg.NotExitWorkResultRecord);
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExitWorkResultRecord;
                        return false;
                    }

                    if (!InventoryStatus.TryParse(workResultList.FirstOrDefault().InventoryStatusTo, out var inventoryStatus))
                    {
                        mstNacc.Message = string.Format(ErrMsg.InvalidInventoryStatus);
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_InvalidInventoryStatus;
                        return false;
                    }

                    recordCntr.InventoryStatus = inventoryStatus;
                }

                if (isExists && isExitCntrInWork)
                { //既存データあり
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;
                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")}={recordCntr.ContainerNo.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")}={recordCntr.ContainerSize.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")}={recordCntr.ContainerType.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")}={recordCntr.ContainerHeight.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")}={recordCntr.FreightformCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")}={recordCntr.PortScheduleId},");
                        sb.Append($"{Utility.ToStrSqlColumn("BL_ID")}={recordCntr.BlId},");
                        sb.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")}={recordCntr.BookingId},");
                        sb.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")}={recordCntr.ImpOrExp.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")}='{Operator}',");
                        sb.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")}={recordCntr.VesselCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")}={recordCntr.VoyageNo.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")}={recordCntr.ShippingCd.ToSqlStr()},");
                        //sb.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")}='IMRV',");
                        sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}={recordCntr.ReturnPlaceCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("POD")}={recordCntr.Pod.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("POL")}={recordCntr.Pol.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DELIVERY")}={recordCntr.Delivery.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("RANK_CD")}={recordCntr.RankCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("IS_SOC")}={recordCntr.IsSoc},");
                        sb.Append($"{Utility.ToStrSqlColumn("SEAL1")}={recordCntr.Seal1.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")}={Utility.ToSqlStrNumeric(recordCntr.GrossWeight)},");
                        sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_FRONT")}={Utility.ToSqlStrNumeric(recordCntr.OverLengthFront)},");
                        sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_AFTER")}={Utility.ToSqlStrNumeric(recordCntr.OverLengthAfter)},");
                        sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_RIGHT")}={Utility.ToSqlStrNumeric(recordCntr.OverWideRight)},");
                        sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_LEFT")}={Utility.ToSqlStrNumeric(recordCntr.OverWideLeft)},");
                        sb.Append($"{Utility.ToStrSqlColumn("OVER_TOP")}={Utility.ToSqlStrNumeric(recordCntr.OverTop)},");
                        sb.Append($"{Utility.ToStrSqlColumn("OVER_SIZE_FLG")}={recordCntr.OverSizeFlg},");
                        sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")}={setReeferTemp.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_UNIT")}={recordCntr.SetReeferUnit},");
                        sb.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")}={recordCntr.InventoryStatus.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG1")}={recordCntr.DangerImdg1.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG2")}={recordCntr.DangerImdg2.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG3")}={recordCntr.DangerImdg3.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG4")}={recordCntr.DangerImdg4.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG5")}={recordCntr.DangerImdg5.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN1")}={recordCntr.DangerUn1.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN2")}={recordCntr.DangerUn2.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN3")}={recordCntr.DangerUn3.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN4")}={recordCntr.DangerUn4.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN5")}={recordCntr.DangerUn5.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("VENTILATOR_OPENING_DIV")}={recordCntr.VentilatorOpeningDiv.ToSqlStr()},");

                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where  {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {recordCntr.ContainerInfoId} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (!isExists)
                { //既存データ無し
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                        sb2.Append($"{recordCntr.ContainerNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                        sb2.Append($"{recordCntr.ContainerSize.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                        sb2.Append($"{recordCntr.ContainerType.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                        sb2.Append($"{recordCntr.ContainerHeight.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                        sb2.Append($"{recordCntr.FreightformCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                        sb2.Append($"{recordCntr.PortScheduleId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BL_ID")},");
                        sb2.Append($"{recordCntr.BlId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")},");
                        sb2.Append($"{recordCntr.BookingId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                        sb2.Append($"{recordCntr.ImpOrExp.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                        sb2.Append($"'{Operator}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                        sb2.Append($"{recordCntr.VesselCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                        sb2.Append($"{recordCntr.VoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                        sb2.Append($"{recordCntr.ShippingCd.ToSqlStr()},");
                        //sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")},");
                        //sb2.Append($"'IMRV',");
                        sb1.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")},");
                        sb2.Append($"{recordCntr.ReturnPlaceCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                        sb2.Append($"{recordCntr.Pod.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("POL")},");
                        sb2.Append($"{recordCntr.Pol.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DELIVERY")},");
                        sb2.Append($"{recordCntr.Delivery.ToSqlStr()},");

                        sb1.Append($"{Utility.ToStrSqlColumn("RANK_CD")},");
                        sb2.Append($"{recordCntr.RankCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("IS_SOC")},");
                        sb2.Append($"{recordCntr.IsSoc},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SEAL1")},");
                        sb2.Append($"{recordCntr.Seal1.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.GrossWeight)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_FRONT")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverLengthFront)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_AFTER")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverLengthAfter)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_RIGHT")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverWideRight)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_LEFT")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverWideLeft)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OVER_TOP")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverTop)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OVER_SIZE_FLG")},");
                        sb2.Append($"{recordCntr.OverSizeFlg},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                        sb2.Append($"{setReeferTemp.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_UNIT")},");
                        sb2.Append($"{recordCntr.SetReeferUnit},");
                        sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")},");
                        sb2.Append($"{recordCntr.InventoryStatus.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG1")},");
                        sb2.Append($"{recordCntr.DangerImdg1.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG2")},");
                        sb2.Append($"{recordCntr.DangerImdg2.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG3")},");
                        sb2.Append($"{recordCntr.DangerImdg3.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG4")},");
                        sb2.Append($"{recordCntr.DangerImdg4.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG5")},");
                        sb2.Append($"{recordCntr.DangerImdg5.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DANGER_UN1")},");
                        sb2.Append($"{recordCntr.DangerUn1.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DANGER_UN2")},");
                        sb2.Append($"{recordCntr.DangerUn2.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DANGER_UN3")},");
                        sb2.Append($"{recordCntr.DangerUn3.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DANGER_UN4")},");
                        sb2.Append($"{recordCntr.DangerUn4.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DANGER_UN5")},");
                        sb2.Append($"{recordCntr.DangerUn5.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("VENTILATOR_OPENING_DIV")},");
                        sb2.Append($"{recordCntr.VentilatorOpeningDiv.ToSqlStr()},");

                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'{UpdateUser}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"{Sysdate}");

                        sql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                    InsertMstBlMstContainer(recordCntr.PortScheduleId, recordCntr.BlId, recordCntr.ContainerNo);

                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                        sb.Append($"and {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                        sb.Append($"order by {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} desc");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                mstNacc.Message = string.Format(ErrMsg.NotExistContainerInfoId, recordCntr.ContainerNo);
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistContainerInfoId;
                                return false;
                            }
                            recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                            recordPermission.ContainerInfoId = recordCntr.ContainerInfoId;
                            recordWork.ContainerInfoId = recordCntr.ContainerInfoId;

                        }
                    }
                }

                //許可情報登録
                isExists = false;
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PERMISSION")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {recordCntr.ContainerInfoId} ");
                    sb.Append($"order by {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} desc");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isExists = true;
                            _conn.Close();
                            if (HandleIsExistContainer(recordCntr.ContainerInfoId))
                                isExitCntrInWork = false;
                        }
                    }
                }
                if (isExists && isExitCntrInWork)
                { //既存データあり
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;
                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_PERMISSION")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")}={recordPermission.ContainerNo.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")}={recordPermission.ImpOrExp},");
                        if (recordPermission.ImpOrExp == 1)
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("BL_ID")}={recordPermission.BlId},");
                            sb.Append($"{Utility.ToStrSqlColumn("BL_NO")}={recordPermission.BlNo.ToSqlStr()},");
                        }
                        else if (recordPermission.ImpOrExp == 2)
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")}={recordPermission.BookingId},");
                            sb.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")}={recordPermission.BookingNo.ToSqlStr()},");
                        }
                        sb.Append($"{Utility.ToStrSqlColumn("DS_LIST_NO")}={recordPermission.DsListNo.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DS_LIST_DATE")}={Utility.ToSqlStrDateTime(recordPermission.DsListDate)},");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordPermission.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {recordPermission.ContainerInfoId} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (!isExists)
                { //既存データ無し
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();
                        sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                        sb2.Append($"{recordPermission.PortScheduleId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                        sb2.Append($"{recordPermission.ContainerInfoId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                        sb2.Append($"{recordPermission.ContainerNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                        sb2.Append($"{recordPermission.ImpOrExp},");
                        if (recordPermission.ImpOrExp == 1)
                        {
                            sb1.Append($"{Utility.ToStrSqlColumn("BL_ID")},");
                            sb2.Append($"{recordPermission.BlId},");
                            sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                            sb2.Append($"{recordPermission.BlNo.ToSqlStr()},");
                        }
                        else if (recordPermission.ImpOrExp == 2)
                        {
                            sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")},");
                            sb2.Append($"{recordPermission.BookingId},");
                            sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                            sb2.Append($"{recordPermission.BookingNo.ToSqlStr()},");
                        }
                        sb1.Append($"{Utility.ToStrSqlColumn("DS_LIST_NO")},");
                        sb2.Append($"{recordPermission.DsListNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DS_LIST_DATE")},");
                        sb2.Append($"{Utility.ToSqlStrDateTime(recordPermission.DsListDate)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'{UpdateUser}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"{Sysdate}");

                        sql = $"insert into {Utility.ToStrSqlTable("MST_PERMISSION")} ({sb1.ToString()}) values ({sb2.ToString()})";
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }

                if (string.IsNullOrEmpty(recordWork.InventoryStatusTo))
                {
                    mstNacc.Message = string.Format(ErrMsg.NotSetInventryStatus, recordWork.ContainerNo);
                    mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotSetInventryStatus;
                    return false;
                }

                var tmpWk = new YotWorkResult();
                GetWorkResultNewest(tmpWk, recordCntr.ContainerNo);
                //最新実績が同じであればスキップ
                if (tmpWk.OperationCd != recordWork.OperationCd)
                {

                    //作業予定登録
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                        sb2.Append($"{recordWork.ContainerNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                        sb2.Append($"{recordWork.ContainerInfoId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                        sb2.Append($"{recordWork.ContainerSize.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                        sb2.Append($"{recordWork.ContainerType.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                        sb2.Append($"{recordWork.ContainerHeight.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordWork.GrossWeight)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                        sb2.Append($"{recordWork.FreightformCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_END_DT")},");
                        sb2.Append($"{Utility.ToSqlStrDateTime(recordWork.WorkEndDt)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("REQUESTING_AGENCY_CD")},");
                        sb2.Append($"'GT',");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATION_CD")},");
                        sb2.Append($"{recordWork.OperationCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                        sb2.Append($"'{Operator}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                        sb2.Append($"{recordWork.VesselCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                        sb2.Append($"{recordWork.BookingNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                        sb2.Append($"{recordWork.BlNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DS_VOYAGE_NO")},");
                        sb2.Append($"{recordWork.DsVoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("LD_VOYAGE_NO")},");
                        sb2.Append($"{recordWork.LdVoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                        sb2.Append($"{recordWork.SetReeferTemp.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_STATE_CD")},");
                        sb2.Append($"9,");
                        sb1.Append($"{Utility.ToStrSqlColumn("CARGOHANDRING_ISSUE_CLASS")},");
                        sb2.Append($"3,");
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_ISSUED_DT")},");
                        sb2.Append($"{Utility.ToSqlStrDateTime(recordWork.WorkEndDt)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("REMARKS")},");
                        sb2.Append($"{recordWork.Remarks.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("TERMINAL_CD")},");
                        sb2.Append($"{recordWork.TerminalCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DAMAGE_SOUND_DIV")},");
                        sb2.Append($"{recordWork.DamageSoundDiv.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")},");
                        sb2.Append($"{recordWork.InventoryStatusTo.ToSqlStr()},");

                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'{UpdateUser}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"{Sysdate}");

                        sql = $"insert into {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ({sb1.ToString()}) values ({sb2.ToString()})";
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new NpgsqlCommand())
                    { //作業予定ID取得
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                        sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordWork.ContainerNo.ToSqlStr()} ");
                        sb.Append($"order by {Utility.ToStrSqlColumn("CREATE_DT")} desc, ");
                        sb.Append($"{Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")} desc ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                mstNacc.Message = string.Format(ErrMsg.NotExistWorkScheduleId, recordCntr.ContainerNo);
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistWorkScheduleId;
                                return false;
                            }
                            recordWork.WorkScheduleId = reader["WORK_SCHEDULE_ID"].ToString().ToInt();
                        }
                    }

                    //作業実績登録
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")},");
                        sb2.Append($"{recordWork.WorkScheduleId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                        sb2.Append($"{recordWork.ContainerNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                        sb2.Append($"{recordWork.ContainerInfoId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                        sb2.Append($"{recordWork.ContainerSize.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                        sb2.Append($"{recordWork.ContainerType.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                        sb2.Append($"{recordWork.ContainerHeight.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordWork.GrossWeight)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                        sb2.Append($"{recordWork.FreightformCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_END_DT")},");
                        sb2.Append($"{Utility.ToSqlStrDateTime(recordWork.WorkEndDt)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("REQUESTING_AGENCY_CD")},");
                        sb2.Append($"'GT',");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATION_CD")},");
                        sb2.Append($"{recordWork.OperationCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                        sb2.Append($"'{Operator}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                        sb2.Append($"{recordWork.VesselCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                        sb2.Append($"{recordWork.BookingNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                        sb2.Append($"{recordWork.BlNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DS_VOYAGE_NO")},");
                        sb2.Append($"{recordWork.DsVoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("LD_VOYAGE_NO")},");
                        sb2.Append($"{recordWork.LdVoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                        sb2.Append($"{recordWork.SetReeferTemp.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_STATE_CD")},");
                        sb2.Append($"9,");
                        sb1.Append($"{Utility.ToStrSqlColumn("CARGOHANDRING_ISSUE_CLASS")},");
                        sb2.Append($"3,");
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_ISSUED_DT")},");
                        sb2.Append($"{Utility.ToSqlStrDateTime(recordWork.WorkEndDt)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("REMARKS")},");
                        sb2.Append($"{recordWork.Remarks.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("TERMINAL_CD")},");
                        sb2.Append($"{recordWork.TerminalCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DAMAGE_SOUND_DIV")},");
                        sb2.Append($"{recordWork.DamageSoundDiv.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")},");
                        sb2.Append($"{recordWork.InventoryStatusTo.ToSqlStr()},");

                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'{UpdateUser}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"{Sysdate}");

                        sql = $"insert into {Utility.ToStrSqlTable("YOT_WORK_RESULT")} ({sb1.ToString()}) values ({sb2.ToString()})";
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }

                }
                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_SysemException;
                mstNacc.Message = ErrMsg.SysemException;
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        public bool HandleIsExistContainer(int? containerInfoId)
        {
            var sql = "";
            var isExit = true;
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"SELECT * FROM {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ");
                    sb.Append($"WHERE {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {containerInfoId} ");
                    sb.Append($"AND {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;
                    _conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var workScheduleId = reader["WORK_SCHEDULE_ID"].ToString().ToInt();
                            _conn.Close();
                            if (!FindContainerInWorkResult(workScheduleId))
                                isExit = false;
                        }
                        else
                            isExit = false;
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            return isExit;
        }

        public bool FindContainerInWorkResult(int workScheduleId)
        {
            var sql = "";
            var isExit = false;
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"SELECT * FROM {Utility.ToStrSqlTable("YOT_WORK_RESULT")} ");
                    sb.Append($"WHERE {Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")} = {workScheduleId} ");
                    sb.Append($"AND {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;
                    _conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            isExit = true;
                        else
                            isExit = false;
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            return isExit;
        }

        public bool HandleIsExistContainerNo(string containerNo)
        {
            var sql = "";
            var isExit = true;
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"SELECT * FROM {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ");
                    sb.Append($"WHERE {Utility.ToStrSqlColumn("CONTAINER_NO")} = {containerNo} ");
                    sb.Append($"AND {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;
                    _conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var workScheduleId = reader["WORK_SCHEDULE_ID"].ToString().ToInt();
                            _conn.Close();
                            if (!FindContainerInWorkResult(workScheduleId))
                                isExit = false;
                        }
                        else
                            isExit = false;
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            return isExit;
        }

        private void DeleteMstContainer(int containerInfoId)
        {
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                //作業予定を削除する
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = _conn;
                    cmd.CommandText = $@"
                UPDATE {Utility.ToStrSqlTable("MST_CONTAINER")} 
                SET 
                    {Utility.ToStrSqlColumn("DELETE_FLG")} = @DeleteFlg,
                    {Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")} = @LastUpdatedBy,
                    {Utility.ToStrSqlColumn("UPDATE_DT")} = @UpdateDt
                WHERE 
                    {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = @ContainerInfoId";

                    // Add parameters
                    cmd.Parameters.AddWithValue("@DeleteFlg", 1);
                    cmd.Parameters.AddWithValue("@LastUpdatedBy", UpdateUser ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@UpdateDt", DateTime.Now);
                    cmd.Parameters.AddWithValue("@ContainerInfoId", containerInfoId);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
        }

        private List<YotWorkResult> GetListByContainerInfoId(int containerInfoId)
        {
            var results = new List<YotWorkResult>();
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"SELECT * FROM {Utility.ToStrSqlTable("YOT_WORK_RESULT")} ");
                    sb.Append($"WHERE {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {containerInfoId} ");
                    sb.Append($"AND {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"ORDER BY {Utility.ToStrSqlColumn("WORK_END_DT")} DESC");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add(new YotWorkResult
                            {
                                OrderId = reader["ORDER_ID"].ToString().ToInt(),
                                OperationCd = reader["OPERATION_CD"].ToString(),
                                WorkScheduleId = reader["WORK_SCHEDULE_ID"].ToString().ToInt(),
                                InventoryStatusTo = reader["INVENTORY_STATUS_TO"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            return results;
        }

        private YotWorkSchedule GetWorkScheduleByWorkScheduleId(int workScheduleId)
        {
            YotWorkSchedule workSchedule = null;

            using (var cmd = new NpgsqlCommand())
            {
                var sb = new StringBuilder();
                sb.Append($"SELECT * FROM {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ");
                sb.Append($"WHERE {Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")} = {workScheduleId} ");
                sb.Append($"AND {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                string sql = sb.ToString();

                cmd.Connection = _conn;
                cmd.CommandText = sql;

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        workSchedule = new YotWorkSchedule
                        {
                            OperationCd = reader["OPERATION_CD"].ToString(),
                            WorkScheduleId = reader["WORK_SCHEDULE_ID"].ToString().ToInt()
                        };
                    }
                }
            }

            return workSchedule;
        }

        private void DeleteYotWorkResult(List<YotWorkResult> workResultList)
        {
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                foreach (var workResult in workResultList)
                {
                    var targetResult = GetWorkResult(workResult.OrderId);

                    if (!targetResult) continue;

                    //作業予定を削除する
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;
                        cmd.CommandText = $@"
                UPDATE {Utility.ToStrSqlTable("YOT_WORK_RESULT")} 
                SET 
                    {Utility.ToStrSqlColumn("DELETE_FLG")} = @DeleteFlg,
                    {Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")} = @LastUpdatedBy,
                    {Utility.ToStrSqlColumn("UPDATE_DT")} = @UpdateDt
                WHERE 
                    {Utility.ToStrSqlColumn("ORDER_ID")} = @OrderId";

                        // Add parameters
                        cmd.Parameters.AddWithValue("@DeleteFlg", 1);
                        cmd.Parameters.AddWithValue("@LastUpdatedBy", UpdateUser ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@UpdateDt", DateTime.Now);
                        cmd.Parameters.AddWithValue("@OrderId", workResult.OrderId);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        private bool GetWorkResult(int orderId)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"SELECT * FROM {Utility.ToStrSqlTable("YOT_WORK_RESULT")} ");
                    sb.Append($"WHERE {Utility.ToStrSqlColumn("ORDER_ID")} = {orderId} ");
                    sb.Append($"AND {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;
                    }
                }
                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        private string DeleteYotWorkSchedule(List<YotWorkResult> workResultList)
        {
            var errorMessage = "";

            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                foreach (var workResult in workResultList)
                {
                    //作業予定情報の取得
                    var ws = GetWorkScheduleByWorkScheduleId((int)workResult.WorkScheduleId);

                    // 該当データが無い場合、エラーをセット
                    if (ws == null) continue;

                    //作業予定を削除する
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;
                        cmd.CommandText = $@"
                UPDATE {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} 
                SET 
                    {Utility.ToStrSqlColumn("DELETE_FLG")} = @DeleteFlg,
                    {Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")} = @LastUpdatedBy,
                    {Utility.ToStrSqlColumn("UPDATE_DT")} = @UpdateDt
                WHERE 
                    {Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")} = @WorkScheduleId";

                        // Add parameters
                        cmd.Parameters.AddWithValue("@DeleteFlg", 1);
                        cmd.Parameters.AddWithValue("@LastUpdatedBy", UpdateUser ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@UpdateDt", DateTime.Now);
                        cmd.Parameters.AddWithValue("@WorkScheduleId", workResult.WorkScheduleId);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }

            return errorMessage;
        }

        private string GetMainShippingCdOrDefault(string shippingCd)
        {
            var ret = "";
            using (var cmd = new NpgsqlCommand())
            {
                var sb = new StringBuilder();
                sb.Append($"select * from {Utility.ToStrSqlTable("MSM_SHIPPING_LINE_GROUPS")} ");
                sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                sb.Append($"and {Utility.ToStrSqlColumn("SUB_SHIPPING_LINE_CODE")} = {shippingCd.ToSqlStr()} ");
                var sql = sb.ToString();

                cmd.Connection = _conn;
                cmd.CommandText = sql;

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        ret = reader["MAIN_SHIPPING_LINE_CODE"].ToString();
                    }
                }
            }
            return ret;
        }

        internal bool RegistDlcResult(DlcHSnd dataH, DlcD1Snd dataD1, DlcD2Snd dataD2, MstNacc mstNacc)
        {
            var ret = false;
            var sql = "";
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                //コンテナ許可テーブルの型に仕立てる
                var recordCntr = dataD1.ToMstContainer(dataH);
                var recordWork = dataD1.ToYotWorkSchedule(dataH);
                recordWork.DamageSoundDiv = dataD2 == null ? "S" : "D";
                recordCntr.InventoryStatus = recordWork.InventoryStatusTo;
                recordWork.BerthCd = "RC2";
                DateTime? workEndDate = null;
                if (!string.IsNullOrWhiteSpace(dataD1.Activitydate) && !string.IsNullOrWhiteSpace(dataD1.Activitytime))
                    workEndDate = DateTime.ParseExact(dataD1.Activitydate + "" + dataD1.Activitytime, "yyyyMMddHHmm", CultureInfo.InvariantCulture);

                if (string.IsNullOrEmpty(recordCntr.ContainerNo))
                    recordCntr.ContainerNo = dataD2.CntnrNo;

                //コールサインから本船IDを取得
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_VESSELS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CALL_SIGN")} = {dataH.CallSign.TrimEnd().ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistCallSign, dataH.CallSign.TrimEnd());
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistCallSign;
                            return false;
                        }
                        recordCntr.VesselCd = reader["VESSEL_CD"].ToString();
                    }
                }
                recordWork.VesselCd = recordCntr.VesselCd;

                var setReeferUnit = "";
                var setReeferTemp = "";

                if (!string.IsNullOrEmpty(recordCntr.SetReeferTemp) && recordCntr.SetReeferTemp.Length > 1)
                {
                    setReeferUnit = recordCntr.SetReeferTemp.Substring(0, 1);
                    setReeferTemp = recordCntr.SetReeferTemp.Substring(1).TrimStart('+');
                }

                if (setReeferUnit == "F")
                    recordCntr.SetReeferUnit = 1;

                recordWork.SetReeferTemp = setReeferTemp;

                //入港予定ID取得
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {recordCntr.VesselCd.ToSqlStr()} ");
                    if (recordCntr.ImpOrExp == 1)
                    {
                        sb.Append($"and {Utility.ToStrSqlColumn("IMP_VOYAGE_NO")} = {recordCntr.VoyageNo.ToSqlStr()} ");
                    }
                    else
                    {
                        sb.Append($"and {Utility.ToStrSqlColumn("EXP_VOYAGE_NO")} = {recordCntr.VoyageNo.ToSqlStr()} ");
                    }
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistPortScheduleVoy, recordCntr.VesselCd, recordCntr.VoyageNo);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistPortScheduleVoy;
                            return false;
                        }
                        recordCntr.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                    }
                }

                //SCACから船社IDを取得
                if (!string.IsNullOrWhiteSpace(dataD1.OpeCode))
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MSM_SHIPPING_LINES")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                        sb.Append($"and {Utility.ToStrSqlColumn("NACCS_CD")} = {dataD1.OpeCode.TrimEnd().ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                mstNacc.Message = string.Format(ErrMsg.NotExistScac, dataD1.OpeCode.TrimEnd());
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistScac;
                                return false;
                            }
                            recordCntr.ShippingCd = reader["SHIPPING_CD"].ToString();
                        }
                    }
                }

                //B/L ID取得
                if (!string.IsNullOrWhiteSpace(recordWork.BlNo))
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_BL")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BL_NO")} = {recordWork.BlNo.ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                recordCntr.BlId = reader["BL_ID"].ToString().ToInt();
                            }
                        }
                    }
                }

                //Booking ID取得
                if (!string.IsNullOrWhiteSpace(recordWork.BookingNo))
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_BOOKING")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_NO")} = {recordWork.BookingNo.ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                recordCntr.BookingId = reader["BOOKING_ID"].ToString().ToInt();
                            }
                        }
                    }
                }

                if(recordCntr.ImpOrExp == 1)
                {
                    if(recordCntr.BlId == 0)
                    {
                        mstNacc.Message = string.Format(ErrMsg.NotExistBl, recordWork.BlNo);
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExitBl;
                        return false;
                    }
                }
                else if(recordCntr.ImpOrExp == 2)
                {
                    if (recordCntr.BookingId == 0)
                    {
                        mstNacc.Message = string.Format(ErrMsg.NotExistBooking, recordWork.BookingNo);
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistBooking;
                        return false;
                    }
                }
                else
                {
                    mstNacc.Message = string.Format(ErrMsg.NotClassifiedImportExportContainerNo, recordCntr.ContainerNo);
                    mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotClassifiedImportExportContainerNo;
                    return false;

                }

                //コンテナマスタ登録
                if (!MergeContainerMaster(recordCntr, mstNacc))
                {
                    mstNacc.Message = string.Format(ErrMsg.FailRegistContainerMaster, recordCntr.ContainerNo);
                    mstNacc.NaccsErrorCd = ErrMsg.ErrNo_FailRegistContainerMaster;
                    return false;
                }

                //コンテナ情報登録
                bool isExitCntrInWork = true;
                var isExists = false;
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                    if (recordCntr.ImpOrExp == 1)
                    {
                        sb.Append($"and {Utility.ToStrSqlColumn("BL_ID")} = {recordCntr.BlId} ");
                    }
                    else
                    {
                        sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_ID")} = {recordCntr.BookingId} ");
                    }
                    sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                    sb.Append($"order by {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} desc");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isExists = true;
                            recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                            recordCntr.DangerImdg1 = reader["DANGER_IMDG1"].ToString();
                            recordCntr.DangerImdg2 = reader["DANGER_IMDG2"].ToString();
                            recordCntr.DangerImdg3 = reader["DANGER_IMDG3"].ToString();
                            recordCntr.DangerImdg4 = reader["DANGER_IMDG4"].ToString();
                            recordCntr.DangerImdg5 = reader["DANGER_IMDG5"].ToString();
                            recordCntr.DangerUn1 = reader["DANGER_UN1"].ToString();
                            recordCntr.DangerUn2 = reader["DANGER_UN2"].ToString();
                            recordCntr.DangerUn3 = reader["DANGER_UN3"].ToString();
                            recordCntr.DangerUn4 = reader["DANGER_UN4"].ToString();
                            recordCntr.DangerUn5 = reader["DANGER_UN5"].ToString();

                            recordWork.ContainerInfoId = recordCntr.ContainerInfoId;

                            _conn.Close();
                            if (HandleIsExistContainer(recordCntr.ContainerInfoId))
                                isExitCntrInWork = false;
                        }
                    }
                }
                if (isExists && isExitCntrInWork)
                { //既存データあり
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;
                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")}={recordCntr.ContainerNo.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")}={recordCntr.ContainerSize.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")}={recordCntr.ContainerType.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")}={recordCntr.ContainerHeight.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")}={recordCntr.FreightformCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")}={recordCntr.PortScheduleId},");
                        sb.Append($"{Utility.ToStrSqlColumn("BL_ID")}={recordCntr.BlId},");
                        sb.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")}={recordCntr.BookingId},");
                        sb.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")}={recordCntr.ImpOrExp.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")}='{Operator}',");
                        sb.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")}={recordCntr.VesselCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")}={recordCntr.VoyageNo.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")}={recordCntr.ShippingCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")}={recordCntr.InventoryStatus.ToSqlStr()},");
                        //sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}={recordCntr.ReturnPlaceCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("POD")}={recordCntr.Pod.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("POL")}={recordCntr.Pol.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DELIVERY")}={recordCntr.Delivery.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("RANK_CD")}={recordCntr.RankCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("SEAL1")}={recordCntr.Seal1.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")}={Utility.ToSqlStrNumeric(recordCntr.GrossWeight)},");
                        sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_FRONT")}={Utility.ToSqlStrNumeric(recordCntr.OverLengthFront)},");
                        sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_AFTER")}={Utility.ToSqlStrNumeric(recordCntr.OverLengthAfter)},");
                        sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_RIGHT")}={Utility.ToSqlStrNumeric(recordCntr.OverWideRight)},");
                        sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_LEFT")}={Utility.ToSqlStrNumeric(recordCntr.OverWideLeft)},");
                        sb.Append($"{Utility.ToStrSqlColumn("OVER_TOP")}={Utility.ToSqlStrNumeric(recordCntr.OverTop)},");
                        sb.Append($"{Utility.ToStrSqlColumn("OVER_SIZE_FLG")}={recordCntr.OverSizeFlg},");
                        sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")}={setReeferTemp.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_UNIT")}={recordCntr.SetReeferUnit},");

                        if (!string.IsNullOrEmpty(dataD2?.Imo.Trim()) || !string.IsNullOrEmpty(dataD2?.UnNo.Trim()))
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("DANGER_FLG")}={1},");
                        }
                        if (string.IsNullOrEmpty(recordCntr.DangerImdg1) && !string.IsNullOrEmpty(dataD2?.Imo))
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG1")}={dataD2.Imo.ToSqlStr()},");
                        }
                        else if (string.IsNullOrEmpty(recordCntr.DangerImdg2) && !string.IsNullOrEmpty(dataD2?.Imo))
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG2")}={dataD2.Imo.ToSqlStr()},");
                        }
                        else if (string.IsNullOrEmpty(recordCntr.DangerImdg3) && !string.IsNullOrEmpty(dataD2?.Imo))
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG3")}={dataD2.Imo.ToSqlStr()},");
                        }
                        else if (string.IsNullOrEmpty(recordCntr.DangerImdg4) && !string.IsNullOrEmpty(dataD2?.Imo))
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG4")}={dataD2.Imo.ToSqlStr()},");
                        }
                        else if (string.IsNullOrEmpty(recordCntr.DangerImdg5) && !string.IsNullOrEmpty(dataD2?.Imo))
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG5")}={dataD2.Imo.ToSqlStr()},");
                        }
                        if (string.IsNullOrEmpty(recordCntr.DangerUn1) && !string.IsNullOrEmpty(dataD2?.UnNo))
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN1")}={dataD2.UnNo.ToSqlStr()},");
                        }
                        else if (string.IsNullOrEmpty(recordCntr.DangerUn2) && !string.IsNullOrEmpty(dataD2?.UnNo))
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN2")}={dataD2.UnNo.ToSqlStr()},");
                        }
                        else if (string.IsNullOrEmpty(recordCntr.DangerUn3) && !string.IsNullOrEmpty(dataD2?.UnNo))
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN3")}={dataD2.UnNo.ToSqlStr()},");
                        }
                        else if (string.IsNullOrEmpty(recordCntr.DangerUn4) && !string.IsNullOrEmpty(dataD2?.UnNo))
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN4")}={dataD2.UnNo.ToSqlStr()},");
                        }
                        else if (string.IsNullOrEmpty(recordCntr.DangerUn5) && !string.IsNullOrEmpty(dataD2?.UnNo))
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN5")}={dataD2.UnNo.ToSqlStr()},");
                        }

                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where  {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {recordCntr.ContainerInfoId} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (!isExists)
                { //既存データ無し
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                        sb2.Append($"{recordCntr.ContainerNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                        sb2.Append($"{recordCntr.ContainerSize.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                        sb2.Append($"{recordCntr.ContainerType.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                        sb2.Append($"{recordCntr.ContainerHeight.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                        sb2.Append($"{recordCntr.FreightformCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                        sb2.Append($"{recordCntr.PortScheduleId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BL_ID")},");
                        sb2.Append($"{recordCntr.BlId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")},");
                        sb2.Append($"{recordCntr.BookingId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                        sb2.Append($"{recordCntr.ImpOrExp.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                        sb2.Append($"'{Operator}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                        sb2.Append($"{recordCntr.VesselCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                        sb2.Append($"{recordCntr.VoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                        sb2.Append($"{recordCntr.ShippingCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")},");
                        sb2.Append($"{recordCntr.InventoryStatus.ToSqlStr()},");
                        //sb2.Append($"'IMRV',");
                        //sb1.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")},");
                        //sb2.Append($"{recordCntr.ReturnPlaceCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                        sb2.Append($"{recordCntr.Pod.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("POL")},");
                        sb2.Append($"{recordCntr.Pol.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DELIVERY")},");
                        sb2.Append($"{recordCntr.Delivery.ToSqlStr()},");

                        sb1.Append($"{Utility.ToStrSqlColumn("RANK_CD")},");
                        sb2.Append($"{recordCntr.RankCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SEAL1")},");
                        sb2.Append($"{recordCntr.Seal1.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.GrossWeight)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_FRONT")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverLengthFront)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_AFTER")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverLengthAfter)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_RIGHT")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverWideRight)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_LEFT")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverWideLeft)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OVER_TOP")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverTop)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OVER_SIZE_FLG")},");
                        sb2.Append($"{recordCntr.OverSizeFlg},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                        sb2.Append($"{setReeferTemp.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_UNIT")},");
                        sb2.Append($"{recordCntr.SetReeferUnit},");

                        if (!string.IsNullOrEmpty(dataD2?.Imo.Trim()) || !string.IsNullOrEmpty(dataD2?.UnNo.Trim()))
                        {
                            sb1.Append($"{Utility.ToStrSqlColumn("DANGER_FLG")},");
                            sb2.Append($"1,");
                        }
                        if (string.IsNullOrEmpty(recordCntr.DangerImdg1) && !string.IsNullOrEmpty(dataD2?.Imo.Trim()))
                        {
                            sb1.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG1")},");
                            sb2.Append($"{dataD2.Imo.ToSqlStr()},");
                        }
                        if (string.IsNullOrEmpty(recordCntr.DangerUn1) && !string.IsNullOrEmpty(dataD2?.UnNo.Trim()))
                        {
                            sb1.Append($"{Utility.ToStrSqlColumn("DANGER_UN1")},");
                            sb2.Append($"{dataD2.UnNo.ToSqlStr()},");
                        }

                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'{UpdateUser}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"{Sysdate}");

                        sql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                    InsertMstBlMstContainer(recordCntr.PortScheduleId, recordCntr.BlId, recordCntr.ContainerNo);

                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                        sb.Append($"and {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                mstNacc.Message = string.Format(ErrMsg.NotExistContainerInfoId, recordCntr.ContainerNo);
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistContainerInfoId;
                                return false;
                            }
                            recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                            recordWork.ContainerInfoId = recordCntr.ContainerInfoId;
                        }
                    }
                }

                var tmpWk = new YotWorkResult();
                GetWorkResultNewest(tmpWk, recordCntr.ContainerNo);

                //最新実績が同じであればスキップ
                if (tmpWk.OperationCd != recordWork.OperationCd)
                {
                    //作業予定登録
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                        sb2.Append($"{recordWork.ContainerNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                        sb2.Append($"{recordWork.ContainerInfoId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                        sb2.Append($"{recordWork.ContainerSize.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                        sb2.Append($"{recordWork.ContainerType.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                        sb2.Append($"{recordWork.ContainerHeight.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordWork.GrossWeight)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                        sb2.Append($"{recordWork.FreightformCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_END_DT")},");
                        sb2.Append($"{Utility.ToSqlStrDateTime(workEndDate)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("REQUESTING_AGENCY_CD")},");
                        sb2.Append($"'VP',");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATION_CD")},");
                        sb2.Append($"{recordWork.OperationCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                        sb2.Append($"'{Operator}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                        sb2.Append($"{recordWork.VesselCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                        sb2.Append($"{recordWork.BookingNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                        sb2.Append($"{recordWork.BlNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DS_VOYAGE_NO")},");
                        sb2.Append($"{recordWork.DsVoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("LD_VOYAGE_NO")},");
                        sb2.Append($"{recordWork.LdVoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                        sb2.Append($"{recordWork.SetReeferTemp.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_STATE_CD")},");
                        sb2.Append($"9,");
                        sb1.Append($"{Utility.ToStrSqlColumn("CARGOHANDRING_ISSUE_CLASS")},");
                        sb2.Append($"3,");
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_ISSUED_DT")},");
                        sb2.Append($"{Utility.ToSqlStrDateTime(workEndDate)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("TERMINAL_CD")},");
                        sb2.Append($"{recordWork.TerminalCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DAMAGE_SOUND_DIV")},");
                        sb2.Append($"{recordWork.DamageSoundDiv.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")},");
                        sb2.Append($"{recordWork.InventoryStatusTo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BERTH_CD")},");
                        sb2.Append($"{recordWork.BerthCd.ToSqlStr()},");

                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'{UpdateUser}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"{Sysdate}");

                        sql = $"insert into {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ({sb1.ToString()}) values ({sb2.ToString()})";
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new NpgsqlCommand())
                    { //作業予定ID取得
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                        sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordWork.ContainerNo.ToSqlStr()} ");
                        sb.Append($"order by {Utility.ToStrSqlColumn("CREATE_DT")} desc, ");
                        sb.Append($"{Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")} desc ");
                        sql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = sql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                mstNacc.Message = string.Format(ErrMsg.NotExistWorkScheduleId, recordCntr.ContainerNo);
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistWorkScheduleId;
                                return false;
                            }
                            recordWork.WorkScheduleId = reader["WORK_SCHEDULE_ID"].ToString().ToInt();
                        }
                    }

                    //作業実績登録
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")},");
                        sb2.Append($"{recordWork.WorkScheduleId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                        sb2.Append($"{recordWork.ContainerNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                        sb2.Append($"{recordWork.ContainerInfoId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                        sb2.Append($"{recordWork.ContainerSize.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                        sb2.Append($"{recordWork.ContainerType.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                        sb2.Append($"{recordWork.ContainerHeight.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                        sb2.Append($"{Utility.ToSqlStrNumeric(recordWork.GrossWeight)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                        sb2.Append($"{recordWork.FreightformCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_END_DT")},");
                        sb2.Append($"{Utility.ToSqlStrDateTime(workEndDate)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("REQUESTING_AGENCY_CD")},");
                        sb2.Append($"'VP',");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATION_CD")},");
                        sb2.Append($"{recordWork.OperationCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                        sb2.Append($"'{Operator}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                        sb2.Append($"{recordWork.VesselCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                        sb2.Append($"{recordWork.BookingNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                        sb2.Append($"{recordWork.BlNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DS_VOYAGE_NO")},");
                        sb2.Append($"{recordWork.DsVoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("LD_VOYAGE_NO")},");
                        sb2.Append($"{recordWork.LdVoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                        sb2.Append($"{recordWork.SetReeferTemp.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_STATE_CD")},");
                        sb2.Append($"9,");
                        sb1.Append($"{Utility.ToStrSqlColumn("CARGOHANDRING_ISSUE_CLASS")},");
                        sb2.Append($"3,");
                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_ISSUED_DT")},");
                        sb2.Append($"{Utility.ToSqlStrDateTime(workEndDate)},");
                        sb1.Append($"{Utility.ToStrSqlColumn("TERMINAL_CD")},");
                        sb2.Append($"{recordWork.TerminalCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DAMAGE_SOUND_DIV")},");
                        sb2.Append($"{recordWork.DamageSoundDiv.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")},");
                        sb2.Append($"{recordWork.InventoryStatusTo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("BERTH_CD")},");
                        sb2.Append($"{recordWork.BerthCd.ToSqlStr()},");

                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'{UpdateUser}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"{Sysdate}");

                        sql = $"insert into {Utility.ToStrSqlTable("YOT_WORK_RESULT")} ({sb1.ToString()}) values ({sb2.ToString()})";
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }

                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_SysemException;
                mstNacc.Message = ErrMsg.SysemException;
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool InsertMstNacc(MstNacc record)
        {
            var ret = false;
            var sql = "";
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = _conn;

                    var sb1 = new StringBuilder();
                    var sb2 = new StringBuilder();

                    sb1.Append($"{Utility.ToStrSqlColumn("NACCS_TYPE")},");
                    sb2.Append($"{record.NaccsType},");
                    sb1.Append($"{Utility.ToStrSqlColumn("NACCS_FOLDER")},");
                    sb2.Append($"{record.NaccsFolder.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("NACCS_SEND_FILE")},");
                    sb2.Append($"{record.NaccsSendFile.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("NACCS_RECEIVE_FILE")},");
                    sb2.Append($"{record.NaccsReceiveFile.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("PROCESS_TIME")},");
                    sb2.Append($"{Utility.ToSqlStrDateTime(record.ProcessTime)},");
                    sb1.Append($"{Utility.ToStrSqlColumn("NACCS_ERROR_CD")},");
                    sb2.Append($"{record.NaccsErrorCd.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("MESSAGE")},");
                    sb2.Append($"{record.Message.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                    sb2.Append($"{record.ShippingCd.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                    sb2.Append($"0,");
                    sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                    sb2.Append($"'ExInvLinkage',");
                    sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                    sb2.Append($"NOW()");

                    sql = $"insert into {Utility.ToStrSqlTable("MST_NACCS")} ({sb1.ToString()}) values ({sb2.ToString()})";
                    cmd.CommandText = sql;
                    cmd.ExecuteNonQuery();
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool MergeNaccsBl(NaccsImiSas090 data, List<MstNacc> mstNaccs, string terminal, string shippingCd)
        {
            var mstNacc = new MstNacc(shippingCd);
            var ret = false;
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                var mstPortschedule = new MstPortschedule();
                mstPortschedule.CallSign = data.CallSign.Trim();
                mstPortschedule.ImpVoyageNo = data.VoyageNo.Trim();
                mstPortschedule.OperatorImpVoyageNo = data.VoyageNo.Trim();
                mstPortschedule.Eta = data.Eta.Trim().ToDate();
                mstPortschedule.PodBranchNo = data.PodBranchNo.Trim();

                //コールサインしか無いので本船IDを取得
                mstPortschedule.VesselCd = GetVesselCdByCallSign(mstPortschedule.CallSign, mstNacc);
                if (mstNacc.NaccsErrorCd.ToInt() != 0)
                {
                    mstNaccs.Add(mstNacc);
                    return ret;
                }

                //SCACしか無いので船社コードを取得
                mstPortschedule.ShippingCd = GetShippingCdByScac(data.ShippingCd.Trim(), mstNacc);
                if (mstNacc.NaccsErrorCd.ToInt() != 0)
                {
                    mstNaccs.Add(mstNacc);
                    return ret;
                }
                if (string.IsNullOrWhiteSpace(shippingCd))
                {
                    shippingCd = mstPortschedule.ShippingCd;
                    mstNacc = new MstNacc(shippingCd);
                }

                //入港予定取得
                var isExists = false;
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {mstPortschedule.VesselCd.ToSqlStr()} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")} = {mstPortschedule.OperatorImpVoyageNo.ToSqlStr()} ");
                    _strSql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = _strSql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isExists = true;
                            mstPortschedule.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                            mstPortschedule.ImpVoyageNo = reader["IMP_VOYAGE_NO"].ToString();
                        }
                        else
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistPortScheduleEdiVoy, mstPortschedule.ShippingCd, data.VoyageNo.Trim());
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistPortScheduleEdiVoy;
                            mstNaccs.Add(mstNacc);
                            return false;
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(mstPortschedule.ImpVoyageNo))
                {
                    mstNacc.Message = string.Format(ErrMsg.NotExistPortScheduleVoy, mstPortschedule.VesselCd, data.VoyageNo.Trim());
                    mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistPortScheduleVoy;
                    if (mstNacc.NaccsErrorCd.ToInt() != 0)
                        mstNaccs.Add(mstNacc);
                    return ret;
                }

                if (isExists)
                { //既存データあり
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;
                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} set ");
                        if (mstPortschedule.Eta.HasValue)
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("ETA")}={Utility.ToSqlStrDateTime(mstPortschedule.Eta)},");
                        }
                        sb.Append($"{Utility.ToStrSqlColumn("POD_BRANCH_NO")}={mstPortschedule.PodBranchNo.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("CALL_SIGN")}={mstPortschedule.CallSign.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {mstPortschedule.PortScheduleId} ");

                        _strSql = sb.ToString();
                        cmd.CommandText = _strSql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                { //既存データ無し
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();
                        sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                        sb2.Append($"{mstPortschedule.ShippingCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                        sb2.Append($"{mstPortschedule.VesselCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CALL_SIGN")},");
                        sb2.Append($"{mstPortschedule.CallSign.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("IMP_VOYAGE_NO")},");
                        sb2.Append($"{mstPortschedule.ImpVoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")},");
                        sb2.Append($"{mstPortschedule.OperatorImpVoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                        sb2.Append($"'ROKKO',");
                        //sb2.Append($"{mstPortschedule.OperatorCd.ToSqlStr()},");
                        if (mstPortschedule.Eta.HasValue)
                        {
                            sb1.Append($"{Utility.ToStrSqlColumn("ETA")},");
                            sb2.Append($"{Utility.ToSqlStrDateTime(mstPortschedule.Eta)},");
                        }
                        sb1.Append($"{Utility.ToStrSqlColumn("PORT_OF_CALL_CD")},");
                        sb2.Append($"{data.Pod.Trim().ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("YARD_BLOCK_ID")},");
                        sb2.Append($"{terminal.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("POD_BRANCH_NO")},");
                        sb2.Append($"{mstPortschedule.PodBranchNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'{UpdateUser}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"{Sysdate}");

                        _strSql = $"insert into {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ({sb1.ToString()}) values ({sb2.ToString()})";
                        cmd.CommandText = _strSql;
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                        sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {mstPortschedule.VesselCd.ToSqlStr()} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")} = {mstPortschedule.OperatorImpVoyageNo.ToSqlStr()} ");
                        _strSql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = _strSql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                mstNacc.Message = string.Format(ErrMsg.FailRegistPortScheduleVesEdiImpVoy, mstPortschedule.VesselCd, mstPortschedule.OperatorImpVoyageNo);
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_FailRegistPortScheduleVesEdiImpVoy;
                                mstNaccs.Add(mstNacc);
                                return false;
                            }

                            mstPortschedule.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                        }
                    }
                }

                //B/L情報登録
                foreach (var blInfo in data.Bls)
                {
                    MstBl recordbl = new MstBl();
                    recordbl.PortScheduleId = mstPortschedule.PortScheduleId;
                    recordbl.VesselCd = mstPortschedule.VesselCd;
                    recordbl.VoyageNo = mstPortschedule.ImpVoyageNo;
                    recordbl.ShippingCd = mstPortschedule.ShippingCd;
                    if (!string.IsNullOrWhiteSpace(shippingCd))
                    {
                        recordbl.ShippingCd = shippingCd;
                    }
                    recordbl.BlNo = blInfo.BlNo.Trim();
                    recordbl.Pod = data.Pod.Trim();
                    recordbl.Pol = blInfo.Pol.Trim();
                    recordbl.FinalDestinationCd = blInfo.FDest.Trim();
                    recordbl.ConsigneeNm = blInfo.ConsigneeNm.Trim();
                    recordbl.CommodityNmEng = blInfo.CommodityNmEng.Trim();
                    recordbl.Quantity = blInfo.Quantity;
                    recordbl.PackageCd = blInfo.PackageCd.Trim();
                    recordbl.GrossWeight = blInfo.GrossWeight;
                    recordbl.TempDsReasonCd = blInfo.TempDsReasonCd.Trim();
                    recordbl.MarkNo = blInfo.MarkNo.Trim();
                    recordbl.OtherLawCd1 = blInfo.OtherLawCd1.Trim();
                    recordbl.OtherLawCd2 = blInfo.OtherLawCd2.Trim();
                    recordbl.OtherLawCd3 = blInfo.OtherLawCd3.Trim();
                    recordbl.OtherLawCd4 = blInfo.OtherLawCd4.Trim();
                    recordbl.OtherLawCd5 = blInfo.OtherLawCd5.Trim();

                    //既存データチェック
                    isExists = false;
                    var blId = 0;
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_BL")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {mstPortschedule.PortScheduleId} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("BL_NO")} = {recordbl.BlNo.ToSqlStr()} ");
                        _strSql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = _strSql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                blId = reader["BL_ID"].ToString().ToInt();
                                isExists = true;
                            }
                        }
                    }
                    if (isExists)
                    { //既存データあり
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;
                            var sb = new StringBuilder();
                            sb.Append($"update {Utility.ToStrSqlTable("MST_BL")} set ");
                            sb.Append($"{Utility.ToStrSqlColumn("POD")}={recordbl.Pod.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("POL")}={recordbl.Pol.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("FINAL_DESTINATION_CD")}={recordbl.FinalDestinationCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("VESSEL_NM_ENG")}={mstPortschedule.CallSign.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("CONSIGNEE_NM")}={recordbl.ConsigneeNm.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("COMMODITY_NM_ENG")}={recordbl.CommodityNmEng.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("QUANTITY")}={recordbl.Quantity.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("PACKAGE_CD")}={recordbl.PackageCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")}={recordbl.GrossWeight},");
                            sb.Append($"{Utility.ToStrSqlColumn("TEMP_DS_REASON_CD")}={recordbl.TempDsReasonCd.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("MARK_NO")}={recordbl.MarkNo.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("OTHER_LAW_CD_1")}={recordbl.OtherLawCd1.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("OTHER_LAW_CD_2")}={recordbl.OtherLawCd2.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("OTHER_LAW_CD_3")}={recordbl.OtherLawCd3.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("OTHER_LAW_CD_4")}={recordbl.OtherLawCd4.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("OTHER_LAW_CD_5")}={recordbl.OtherLawCd5.ToSqlStr()},");
                            sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                            sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                            sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                            sb.Append($"where {Utility.ToStrSqlColumn("BL_ID")} = {blId} ");

                            _strSql = sb.ToString();
                            cmd.CommandText = _strSql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    { //既存データ無し
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = _conn;

                            var sb1 = new StringBuilder();
                            var sb2 = new StringBuilder();
                            sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                            sb2.Append($"{recordbl.BlNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                            sb2.Append($"{mstPortschedule.PortScheduleId},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                            sb2.Append($"'{Operator}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                            sb2.Append($"{mstPortschedule.VesselCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                            sb2.Append($"{mstPortschedule.ImpVoyageNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                            sb2.Append($"{mstPortschedule.ShippingCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                            sb2.Append($"{recordbl.Pod.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("POL")},");
                            sb2.Append($"{recordbl.Pol.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("FINAL_DESTINATION_CD")},");
                            sb2.Append($"{recordbl.FinalDestinationCd.Trim().ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_NM_ENG")},");
                            sb2.Append($"{mstPortschedule.CallSign.Trim().ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("CONSIGNEE_NM")},");
                            sb2.Append($"{recordbl.ConsigneeNm.Trim().ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("COMMODITY_NM_ENG")},");
                            sb2.Append($"{recordbl.CommodityNmEng.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("QUANTITY")},");
                            sb2.Append($"{recordbl.Quantity.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("PACKAGE_CD")},");
                            sb2.Append($"{recordbl.PackageCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                            sb2.Append($"{recordbl.GrossWeight},");
                            sb1.Append($"{Utility.ToStrSqlColumn("TEMP_DS_REASON_CD")},");
                            sb2.Append($"{recordbl.TempDsReasonCd.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("MARK_NO")},");
                            sb2.Append($"{recordbl.MarkNo.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OTHER_LAW_CD_1")},");
                            sb2.Append($"{recordbl.OtherLawCd1.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OTHER_LAW_CD_2")},");
                            sb2.Append($"{recordbl.OtherLawCd2.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OTHER_LAW_CD_3")},");
                            sb2.Append($"{recordbl.OtherLawCd3.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OTHER_LAW_CD_4")},");
                            sb2.Append($"{recordbl.OtherLawCd4.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("OTHER_LAW_CD_5")},");
                            sb2.Append($"{recordbl.OtherLawCd5.ToSqlStr()},");
                            sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                            sb2.Append($"0,");
                            sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                            sb2.Append($"'{UpdateUser}',");
                            sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                            sb2.Append($"{Sysdate}");

                            _strSql = $"insert into {Utility.ToStrSqlTable("MST_BL")} ({sb1.ToString()}) values ({sb2.ToString()})";
                            cmd.CommandText = _strSql;
                            cmd.ExecuteNonQuery();

                            //todo:このB/L Noと紐付いているがB/L情報が無いためBL_ID不明のコンテナと再紐付けする
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(_strSql);
                mstNacc.NaccsErrorCd = "-1";
                mstNacc.Message = ErrMsg.SysemException;
                mstNaccs.Add(mstNacc);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool MergeNaccsBlContainer(NaccsImiSas091 data, List<MstNacc> mstNaccs, string terminal, string shippingCd)
        {
            var mstNacc = new MstNacc(shippingCd);
            var ret = false;
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                var mstPortschedule = new MstPortschedule();
                mstPortschedule.CallSign = data.CallSign.Trim();
                mstPortschedule.ImpVoyageNo = data.VoyageNo.Trim();
                mstPortschedule.OperatorImpVoyageNo = data.VoyageNo.Trim();
                mstPortschedule.Eta = data.Eta.Trim().ToDate();
                mstPortschedule.PodBranchNo = data.PodBranchNo.Trim();

                //コールサインしか無いので本船IDを取得
                mstPortschedule.VesselCd = GetVesselCdByCallSign(mstPortschedule.CallSign, mstNacc);
                if (mstNacc.NaccsErrorCd.ToInt() != 0)
                {
                    mstNaccs.Add(mstNacc);
                    return ret;
                }

                //SCACしか無いので船社コードを取得
                mstPortschedule.ShippingCd = GetShippingCdByScac(data.ShippingCd.Trim(), mstNacc);
                if (mstNacc.NaccsErrorCd.ToInt() != 0)
                {
                    mstNaccs.Add(mstNacc);
                    return ret;
                }

                var msmShippingLines = new MsmShippingLine();
                msmShippingLines.DefaultReturnPlaceCd = GetDefaultReturnPlaceCodeByScac(data.ShippingCd.Trim(), mstNacc);
                if (mstNacc.NaccsErrorCd.ToInt() != 0)
                {
                    mstNaccs.Add(mstNacc);
                    return ret;
                }

                //入港予定取得
                var isExists = false;
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {mstPortschedule.VesselCd.ToSqlStr()} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")} = {mstPortschedule.OperatorImpVoyageNo.ToSqlStr()} ");
                    _strSql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = _strSql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isExists = true;
                            mstPortschedule.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                            mstPortschedule.ImpVoyageNo = reader["IMP_VOYAGE_NO"].ToString();
                        }
                        else
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotExistPortScheduleVoy, mstPortschedule.VesselCd, data.VoyageNo.Trim());
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistPortScheduleVoy;
                            mstNaccs.Add(mstNacc);
                            return false;
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(mstPortschedule.ImpVoyageNo))
                {
                    mstNacc.Message = string.Format(ErrMsg.NotExistPortScheduleVoy, mstPortschedule.VesselCd, data.VoyageNo.Trim());
                    mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistPortScheduleVoy;
                    if (mstNacc.NaccsErrorCd.ToInt() != 0)
                        mstNaccs.Add(mstNacc);
                    return ret;
                }

                if (isExists)
                { //既存データあり
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;
                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} set ");
                        if (mstPortschedule.Eta.HasValue)
                        {
                            sb.Append($"{Utility.ToStrSqlColumn("ETA")}={Utility.ToSqlStrDateTime(mstPortschedule.Eta)},");
                        }
                        sb.Append($"{Utility.ToStrSqlColumn("POD_BRANCH_NO")}={mstPortschedule.PodBranchNo.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("CALL_SIGN")}={mstPortschedule.CallSign.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {mstPortschedule.PortScheduleId} ");

                        _strSql = sb.ToString();
                        cmd.CommandText = _strSql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                { //既存データ無し
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();
                        sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                        sb2.Append($"{mstPortschedule.ShippingCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                        sb2.Append($"{mstPortschedule.VesselCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CALL_SIGN")},");
                        sb2.Append($"{mstPortschedule.CallSign.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("IMP_VOYAGE_NO")},");
                        sb2.Append($"{mstPortschedule.ImpVoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")},");
                        sb2.Append($"{mstPortschedule.OperatorImpVoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                        sb2.Append($"{mstPortschedule.OperatorCd.ToSqlStr()},");
                        if (mstPortschedule.Eta.HasValue)
                        {
                            sb1.Append($"{Utility.ToStrSqlColumn("ETA")},");
                            sb2.Append($"{Utility.ToSqlStrDateTime(mstPortschedule.Eta)},");
                        }
                        sb1.Append($"{Utility.ToStrSqlColumn("PORT_OF_CALL_CD")},");
                        sb2.Append($"{data.Pod.Trim().ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("YARD_BLOCK_ID")},");
                        sb2.Append($"{terminal.ToSqlStr()},");
                        sb2.Append($"{mstPortschedule.PodBranchNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("POD_BRANCH_NO")},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'{UpdateUser}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"{Sysdate}");

                        _strSql = $"insert into {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ({sb1.ToString()}) values ({sb2.ToString()})";
                        cmd.CommandText = _strSql;
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new NpgsqlCommand())
                    {
                        var sb = new StringBuilder();
                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                        sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {mstPortschedule.VesselCd.ToSqlStr()} ");
                        sb.Append($"and {Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")} = {mstPortschedule.OperatorImpVoyageNo.ToSqlStr()} ");
                        _strSql = sb.ToString();

                        cmd.Connection = _conn;
                        cmd.CommandText = _strSql;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                mstNacc.Message = string.Format(ErrMsg.FailRegistPortScheduleVesEdiImpVoy, mstPortschedule.VesselCd, mstPortschedule.OperatorImpVoyageNo);
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_FailRegistPortScheduleVesEdiImpVoy;
                                mstNaccs.Add(mstNacc);
                                return false;
                            }

                            mstPortschedule.PortScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                        }
                    }
                }

                //コンテナ、B/L情報登録
                foreach (var cntrInfo in data.Cntrs)
                {
                    MstContainer recordCntr = new MstContainer();
                    recordCntr.PortScheduleId = mstPortschedule.PortScheduleId;
                    recordCntr.VesselCd = mstPortschedule.VesselCd;
                    recordCntr.VoyageNo = mstPortschedule.ImpVoyageNo;
                    recordCntr.ShippingCd = mstPortschedule.ShippingCd;
                    recordCntr.Pod = data.Pod;
                    if (!string.IsNullOrWhiteSpace(shippingCd))
                    {
                        recordCntr.ShippingCd = shippingCd.Length > 3 ? shippingCd.Substring(0, 3) : shippingCd;
                    }
                    recordCntr.ContainerNo = cntrInfo.CntrNo.Trim();

                    //サイズタイプコード変換
                    var sizeType = GetSzTyCdByIsoCd(cntrInfo.CntrSize.Trim() + cntrInfo.CntrType.Trim(), mstNacc);
                    if (mstNacc.NaccsErrorCd.ToInt() != 0)
                    {
                        mstNaccs.Add(mstNacc);
                        mstNacc = new MstNacc(shippingCd);
                        continue;
                    }
                    recordCntr.ContainerSize = sizeType.ContainerSize.Trim();
                    recordCntr.ContainerType = sizeType.ContainerType.Trim();
                    recordCntr.ContainerHeight = sizeType.ContainerHeight.Trim();
                    //4:Empty、5:Full
                    recordCntr.FreightformCd = cntrInfo.FullEmpty.Trim() == "4" ? "E" : "F";
                    recordCntr.Seal1 = cntrInfo.SealNo.Trim();
                    recordCntr.Pod = data.Pod.Trim();

                    //コンテナマスタ 既存データチェック
                    if (!MergeContainerMaster(recordCntr, mstNacc))
                    {
                        mstNacc.Message = string.Format(ErrMsg.FailRegistContainerMaster, recordCntr.ContainerNo);
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_FailRegistContainerMaster;
                        mstNaccs.Add(mstNacc);
                        return false;
                    }

                    var blNos = new List<string>(cntrInfo.BlNos);
                    if (blNos.Count == 0)
                    {//空コンテナ対応 B/L Noが無ければダミーを振り出す
                        blNos.Add($"EMY_{data.CallSign.Trim()}_{data.ShippingCd.Trim()}_{DateTime.Now.ToString("yyMMdd")}");
                    }
                    foreach (var blNo in blNos)
                    {
                        //B/L 既存データチェック
                        isExists = false;
                        recordCntr.BlId = 0;
                        using (var cmd = new NpgsqlCommand())
                        {
                            var sb = new StringBuilder();
                            sb.Append($"select * from {Utility.ToStrSqlTable("MST_BL")} ");
                            sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {mstPortschedule.PortScheduleId} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("BL_NO")} = {blNo.Trim().ToSqlStr()} ");
                            _strSql = sb.ToString();

                            cmd.Connection = _conn;
                            cmd.CommandText = _strSql;

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    recordCntr.BlId = reader["BL_ID"].ToString().ToInt();
                                    isExists = true;
                                }
                            }
                        }
                        if (!isExists)
                        { //既存データ無し
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = _conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();
                                sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                sb2.Append($"{blNo.Trim().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                sb2.Append($"{mstPortschedule.PortScheduleId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"'{Operator}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{mstPortschedule.VesselCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                                sb2.Append($"{mstPortschedule.ImpVoyageNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                sb2.Append($"{recordCntr.ShippingCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                                sb2.Append($"{data.Pod.Trim().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'{UpdateUser}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"{Sysdate}");

                                _strSql = $"insert into {Utility.ToStrSqlTable("MST_BL")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }
                            using (var cmd = new NpgsqlCommand())
                            {
                                var sb = new StringBuilder();
                                sb.Append($"select * from {Utility.ToStrSqlTable("MST_BL")} ");
                                sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {mstPortschedule.PortScheduleId} ");
                                sb.Append($"and {Utility.ToStrSqlColumn("BL_NO")} = {blNo.ToSqlStr()} ");
                                _strSql = sb.ToString();

                                cmd.Connection = _conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        mstNacc.Message = string.Format(ErrMsg.FailRegistBlVesEdiImpVoy, blNo, mstPortschedule.VesselCd, mstPortschedule.OperatorImpVoyageNo);
                                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_FailRegistBlVesEdiImpVoy;
                                        mstNaccs.Add(mstNacc);
                                        mstNacc = new MstNacc(shippingCd);
                                        return false;
                                    }
                                    recordCntr.BlId = reader["BL_ID"].ToString().ToInt();
                                }
                            }
                        }

                        //todo: 別の本船に紐付いていて、同じステータス（IMRV）の場合は本船が切り替わった可能性あり、システムで勝手に変更するのはリスクがあるのでエラーとする
                        //todo: または重複警告をエラーに吐く
                        //コンテナ 既存データチェック
                        isExists = false;
                        using (var cmd = new NpgsqlCommand())
                        {
                            var sb = new StringBuilder();
                            sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                            sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                            //todo: ここでBL_IDを条件にしてはダメ
                            //todo: 1コンテナ2BL対応
                            sb.Append($"and {Utility.ToStrSqlColumn("BL_ID")} = {recordCntr.BlId} ");
                            sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                            _strSql = sb.ToString();

                            cmd.Connection = _conn;
                            cmd.CommandText = _strSql;

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    isExists = true;
                                    recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                                }
                            }
                        }

                        if (isExists)
                        { //既存データあり
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = _conn;
                                var sb = new StringBuilder();
                                sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} set ");
                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")}={recordCntr.ContainerNo.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")}={recordCntr.ContainerSize.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")}={recordCntr.ContainerType.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")}={recordCntr.ContainerHeight.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")}={recordCntr.FreightformCd.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")}={recordCntr.PortScheduleId},");
                                sb.Append($"{Utility.ToStrSqlColumn("BL_ID")}={recordCntr.BlId},");
                                sb.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")}=1,");
                                sb.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")}='{Operator}',");
                                sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")}={recordCntr.ShippingCd.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("SEAL1")}={recordCntr.Seal1.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("POD")}={recordCntr.Pod.ToSqlStr()},");

                                if (!string.IsNullOrWhiteSpace(recordCntr.FreightformCd) && recordCntr.FreightformCd == "F")
                                {
                                    sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}='{msmShippingLines.DefaultReturnPlaceCd}',");
                                }

                                sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                                sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                                sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {recordCntr.ContainerInfoId} ");

                                _strSql = sb.ToString();
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();

                                //todo: 1コンテナ2BL対応
                            }
                        }
                        else
                        { //既存データ無し
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = _conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                sb2.Append($"{recordCntr.ContainerNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                                sb2.Append($"{recordCntr.ContainerSize.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                                sb2.Append($"{recordCntr.ContainerType.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                                sb2.Append($"{recordCntr.ContainerHeight.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                                sb2.Append($"{recordCntr.FreightformCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                sb2.Append($"{recordCntr.PortScheduleId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BL_ID")},");
                                sb2.Append($"{recordCntr.BlId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                                sb2.Append($"1,");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"'{Operator}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{recordCntr.VesselCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                                sb2.Append($"{recordCntr.VoyageNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                sb2.Append($"{recordCntr.ShippingCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")},");
                                sb2.Append($"'IMRV',");
                                sb1.Append($"{Utility.ToStrSqlColumn("SEAL1")},");
                                sb2.Append($"{recordCntr.Seal1.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                                sb2.Append($"{recordCntr.Pod.ToSqlStr()},");

                                if (!string.IsNullOrWhiteSpace(recordCntr.FreightformCd) && recordCntr.FreightformCd == "F")
                                {
                                    sb1.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")},");
                                    sb2.Append($"'{msmShippingLines.DefaultReturnPlaceCd}',");
                                }

                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'{UpdateUser}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"{Sysdate}");

                                _strSql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }
                            InsertMstBlMstContainer(recordCntr.PortScheduleId, recordCntr.BlId, recordCntr.ContainerNo);
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(_strSql);
                mstNacc.NaccsErrorCd = "-1";
                mstNacc.Message = ErrMsg.SysemException;
                mstNaccs.Add(mstNacc);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool RegistCodecoResult(CodecoBase data, List<MstNacc> mstNaccs, string terminal, string dirShippingCd)
        {
            var ret = false;
            var sql = "";
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                foreach (var codecoMain in data.CMainList)
                {
                    var mstNacc = new MstNacc(dirShippingCd);
                    var shippingCd = "";
                    foreach (var group in codecoMain.CGroup2List)
                    {
                        if (group.NAD.PartyQualifier == "CA" || group.NAD.PartyQualifier == "CF")
                        {
                            mstNacc.NaccsErrorCd = "0";
                            shippingCd = GetShippingCdByScac(group.NAD.PartyIdIdentification, mstNacc);
                            if (mstNacc.NaccsErrorCd == "0")
                            {
                                break;
                            }
                        }
                    }

                    var setReeferUnit = 0;
                    var setReeferTemp = "";
                    foreach (var codecoCntr in codecoMain.CGroup3List)
                    {
                        foreach (var tmpItem in codecoCntr.TMPList)
                        {
                            if (tmpItem.MeasureUnitQualifier == "CEL")
                                setReeferUnit = 1;

                            setReeferTemp = tmpItem.TemperatureSetting;
                        }
                    }

                    if (mstNacc.NaccsErrorCd != "0")
                    {
                        mstNacc.NaccsErrorCd = "0";
                        shippingCd = GetShippingCdByScac(codecoMain.CGroup1.TDT.E3127, mstNacc);
                        if (mstNacc.NaccsErrorCd == "0")
                        {
                            mstNaccs.Add(mstNacc);
                            continue;
                        }
                    }
                    mstNacc = new MstNacc(shippingCd);
                    var voyageNo = codecoMain.CGroup1.TDT.E8028;
                    var vesselCd = "";
                    if (!string.IsNullOrWhiteSpace(codecoMain.CGroup1.TDT.E8213))
                    {
                        vesselCd = GetVesselCdByCallSign(codecoMain.CGroup1.TDT.E8213, mstNacc);
                        if (mstNacc.NaccsErrorCd != "0")
                        {
                            mstNaccs.Add(mstNacc);
                            continue;
                        }
                    }

                    var portScheduleId = 0;
                    if (!string.IsNullOrWhiteSpace(vesselCd))
                    {
                        //入港予定ID取得
                        using (var cmd = new NpgsqlCommand())
                        {
                            var sb = new StringBuilder();
                            sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                            sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                            sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {vesselCd.ToSqlStr()} ");
                            sb.Append($"and ({Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")} = {codecoMain.CGroup1.TDT.E8028.ToSqlStr()} ");
                            sb.Append($"or {Utility.ToStrSqlColumn("OPERATOR_EXP_VOYAGE_NO")} = {codecoMain.CGroup1.TDT.E8028.ToSqlStr()}) ");

                            sql = sb.ToString();

                            cmd.Connection = _conn;
                            cmd.CommandText = sql;

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    portScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                                }
                                else
                                {
                                    mstNacc.Message = string.Format(ErrMsg.NotExistPortScheduleVoy, vesselCd, codecoMain.CGroup1.TDT.E8028);
                                    mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistPortScheduleVoy;
                                    mstNaccs.Add(mstNacc);
                                    return false;
                                }
                            }
                        }
                    }

                    var recordWork = new YotWorkSchedule();
                    foreach (var codecoCntr in codecoMain.CGroup5List)
                    {
                        mstNacc = new MstNacc(shippingCd);
                        var recordCntr = GetSzTyCdByIsoCd(codecoCntr.EQD.C224.E8155, mstNacc);
                        recordCntr.ContainerNo = codecoCntr.EQD.C237.E8260;
                        if (mstNacc.NaccsErrorCd != "0")
                        {
                            mstNacc.Message += $"[コンテナNo.:{recordCntr.ContainerNo}]";
                            mstNaccs.Add(mstNacc);
                            continue;
                        }

                        recordCntr.ShippingCd = shippingCd;
                        recordCntr.VesselCd = vesselCd;
                        recordCntr.PortScheduleId = portScheduleId;
                        recordCntr.VoyageNo = voyageNo;
                        recordCntr.SetReeferTemp = setReeferTemp;
                        recordCntr.SetReeferUnit = setReeferUnit;

                        using (var cmd = new NpgsqlCommand())
                        {
                            var sb = new StringBuilder();
                            sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                            sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                            sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                            sb.Append($"order by {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} desc ");
                            sql = sb.ToString();

                            cmd.Connection = _conn;
                            cmd.CommandText = sql;

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                                    recordCntr.MovementPlaceCd = reader["MOVEMENT_PLACE_CD"].ToString();
                                    recordCntr.ImpOrExp = reader["IMP_OR_EXP"]?.ToString().ToInt();
                                    recordCntr.InventoryStatus = reader["INVENTORY_STATUS"].ToString();
                                }
                            }
                        }

                        var operationPort = codecoCntr.LOCList.FirstOrDefault().E3227;
                        var podPolValue = codecoCntr.LOCList.FirstOrDefault()?.E3225;

                        if (codecoCntr.EQD.E8249 == "3")
                        {//Import
                            recordCntr.ImpOrExp = 1;
                            var blNo = codecoCntr.RFFList?.FirstOrDefault().E1154;

                            recordWork.BlNo = GetBlNo(blNo);

                            if (string.IsNullOrWhiteSpace(recordWork.BlNo))
                            {
                                mstNacc.Message = string.Format(ErrMsg.NotExistBl, blNo.TrimEnd());
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExitBl;
                                mstNaccs.Add(mstNacc);
                                continue;
                            }
                        }
                        else if (codecoCntr.EQD.E8249 == "2")
                        {//Export
                            recordCntr.ImpOrExp = 2;
                            var bookingNo = codecoCntr.RFFList?.FirstOrDefault().E1154;

                            recordWork.BookingNo = GetBookingNo(bookingNo);

                            if (string.IsNullOrWhiteSpace(recordWork.BookingNo))
                            {
                                mstNacc.Message = string.Format(ErrMsg.NotExistBooking, bookingNo.TrimEnd());
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistBooking;
                                mstNaccs.Add(mstNacc);
                                continue;
                            }
                        }

                        else
                        {//Other
                            foreach (var frr in codecoCntr.RFFList)
                            {
                                if (frr.E1153 == "BM" || frr.E1153 == "BN")
                                {
                                    // 貨物管理番号（B/L No or Booking番号）
                                    var blBookingNo = frr.E1154;
                                    var queries = new[]
                                    {
                                        new { Table = "MST_BL", Column = "BL_NO", ImpOrExp = 1, IdField = "BL_ID", NoField = "BL_NO" },
                                        new { Table = "MST_BOOKING", Column = "BOOKING_NO", ImpOrExp = 2, IdField = "BOOKING_ID", NoField = "BOOKING_NO" }
                                    };

                                    foreach (var query in queries)
                                    {
                                        sql = new StringBuilder()
                                            .Append($"SELECT * FROM {Utility.ToStrSqlTable(query.Table)} ")
                                            .Append($"WHERE {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ")
                                            .Append($"AND {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} ")
                                            .Append($"AND {Utility.ToStrSqlColumn(query.Column)} = '{blBookingNo}' ")
                                            .ToString();

                                        using (var cmd = new NpgsqlCommand(sql, _conn))
                                        using (var reader = cmd.ExecuteReader())
                                        {
                                            if (reader.Read())
                                            {
                                                recordCntr.ImpOrExp = query.ImpOrExp;
                                                if (query.IdField == "BL_ID")
                                                {
                                                    recordCntr.BlId = reader[query.IdField].ToString().ToInt();
                                                    recordWork.BlNo = reader[query.NoField].ToString();
                                                }
                                                else
                                                {
                                                    recordCntr.BookingId = reader[query.IdField].ToString().ToInt();
                                                    recordWork.BookingNo = reader[query.NoField].ToString();
                                                }
                                            }
                                        }
                                    }
                                    if (!string.IsNullOrWhiteSpace(recordWork.BlNo) && !string.IsNullOrWhiteSpace(recordWork.BookingNo))
                                    {
                                        if (!SetImpOrExpByOperationPort(operationPort, podPolValue, recordCntr, mstNaccs, mstNacc))
                                            return false;
                                    }
                                }
                                else
                                {
                                    if (!CheckContainerDataInYotYard(recordCntr.ContainerInfoId, recordCntr.ImpOrExp, recordCntr.InventoryStatus, operationPort, podPolValue, recordCntr, mstNaccs, mstNacc))
                                        return false;
                                }
                            }
                        }

                        if (operationPort == "7")
                        {
                            recordCntr.Delivery = codecoCntr.LOCList.FirstOrDefault().E3225;
                        }

                        recordCntr.FreightformCd = codecoCntr.EQD.E8169 == "5" ? "F" : "E";

                        foreach (var mea in codecoCntr.MEAList)
                        {
                            recordCntr.GrossWeight = Convert.ToDecimal(mea.E6314);
                        }

                        foreach (var dim in codecoCntr.DIMList)
                        {
                            recordCntr.OverSizeFlg = 1;

                            double lengthDimension = dim.LengthDimension.ToInt();
                            double widthDimension = dim.WidthDimension.ToInt();
                            double heightDimension = dim.HeightDimension.ToInt();

                            if (dim.MeasureUnitQualifier == "INH")
                            {
                                lengthDimension = (2.54 * lengthDimension);
                                widthDimension = (2.54 * widthDimension);
                                heightDimension = (2.54 * heightDimension);
                            }

                            switch (dim.DimensionQualifier)
                            {
                                case "5":
                                    recordCntr.OverLengthFront = Convert.ToInt32(lengthDimension);
                                    break;
                                case "6":
                                    recordCntr.OverLengthAfter = Convert.ToInt32(lengthDimension);
                                    break;
                                case "7":
                                    recordCntr.OverWideRight = Convert.ToInt32(widthDimension);
                                    break;
                                case "8":
                                    recordCntr.OverWideLeft = Convert.ToInt32(widthDimension);
                                    break;
                                case "9":
                                    recordCntr.OverTop = Convert.ToInt32(heightDimension);
                                    break;
                            }
                        }

                        foreach (var ftx in codecoCntr.FTXList)
                        {
                            recordCntr.Remarks = ftx.FreeText1;
                        }

                        foreach (var dam in codecoCntr.CGroup6List)
                        {
                            if (!string.IsNullOrWhiteSpace(dam.DAM.E7493))
                                recordCntr.RankCd = "D";
                            else
                                recordCntr.RankCd = "S";
                        }

                        recordWork.VesselCd = vesselCd;
                        recordWork.ContainerNo = recordCntr.ContainerNo;
                        recordWork.ContainerSize = recordCntr.ContainerSize;
                        recordWork.ContainerType = recordCntr.ContainerType;
                        recordWork.ContainerHeight = recordCntr.ContainerHeight;
                        recordWork.FreightformCd = recordCntr.FreightformCd;
                        recordWork.ShippingCd = shippingCd;
                        recordWork.GrossWeight = recordCntr.GrossWeight;
                        recordWork.DamageSoundDiv = recordCntr.RankCd;

                        if (codecoMain.CHeader.BGM.E1001 == "34")
                        { //In
                            if (recordCntr.FreightformCd == "E")
                            {
                                if (recordCntr.MovementPlaceCd != "RC2")
                                    recordWork.OperationCd = "PI";
                                else
                                    recordWork.OperationCd = "VI";

                                if (recordWork.OperationCd == "VI")
                                { //空返却の場合、親船社に切り替え
                                    recordCntr.ShippingCd = GetMainShippingCdOrDefault(recordCntr.ShippingCd);
                                }
                            }
                            else
                            {
                                recordWork.OperationCd = "EI";
                            }
                            recordWork.InventoryStatusTo = InventoryStatus.GetStatusGateInWorkEnd(recordWork.OperationCd, recordWork.FreightformCd);
                            recordWork.DsVoyageNo = voyageNo;
                        }
                        else
                        { //Out
                            if (recordCntr.FreightformCd == "E")
                            {
                                if (recordCntr.MovementPlaceCd != "RC2")
                                    recordWork.OperationCd = "PO";
                                else
                                    recordWork.OperationCd = "VO";
                            }
                            else
                            {
                                recordWork.OperationCd = "IO";
                            }
                            recordWork.InventoryStatusTo = InventoryStatus.GetStatusGateOutWorkEnd(recordWork.OperationCd, recordWork.FreightformCd);
                            recordWork.LdVoyageNo = voyageNo;
                        }
                        recordWork.TerminalCd = terminal;
                        var tmp = codecoCntr.DTMList.FirstOrDefault().E2380;
                        recordWork.WorkEndDt = tmp.ToDate();
                        recordCntr.InventoryStatus = recordWork.InventoryStatusTo;

                        if (string.IsNullOrEmpty(recordWork.InventoryStatusTo))
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotSetInventryStatus, recordWork.ContainerNo);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotSetInventryStatus;
                            return false;
                        }

                        //コンテナマスタ登録
                        if (!MergeContainerMaster(recordCntr, mstNacc))
                        {
                            mstNacc.Message = string.Format(ErrMsg.FailRegistContainerMaster, recordCntr.ContainerNo);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_FailRegistContainerMaster;
                            mstNaccs.Add(mstNacc);
                            continue;
                        }

                        //コンテナ情報登録
                        bool isExitCntrInWork = true;
                        var isExists = false;
                        using (var cmd = new NpgsqlCommand())
                        {
                            var sb = new StringBuilder();
                            sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                            sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                            if (recordCntr.PortScheduleId > 0)
                            {
                                sb.Append($"and {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                            }
                            else
                            {
                                sb.Append($"and ({Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = 0 or {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} is null)");
                            }
                            sql = sb.ToString();

                            cmd.Connection = _conn;
                            cmd.CommandText = sql;

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    isExists = true;
                                    recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                                    recordWork.ContainerInfoId = recordCntr.ContainerInfoId;
                                    var bookingId = reader["BOOKING_ID"].ToString().ToInt();
                                    if (bookingId != 0)
                                    {
                                        recordCntr.BookingId = bookingId;
                                    }

                                    _conn.Close();
                                    if (HandleIsExistContainer(recordCntr.ContainerInfoId))
                                        isExitCntrInWork = false;
                                }
                            }
                        }
                        if (isExists && isExitCntrInWork)
                        { //既存データあり
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = _conn;
                                var sb = new StringBuilder();
                                sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} set ");
                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")}={recordCntr.ContainerNo.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")}={recordCntr.ContainerSize.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")}={recordCntr.ContainerType.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")}={recordCntr.ContainerHeight.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")}={recordCntr.FreightformCd.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")}={recordCntr.PortScheduleId.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("BL_ID")}={recordCntr.BlId.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")}={recordCntr.BookingId.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")}={recordCntr.ImpOrExp.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")}='{Operator}',");
                                sb.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")}={recordCntr.VesselCd.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")}={recordCntr.VoyageNo.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")}={recordCntr.ShippingCd.ToSqlStr()},");
                                //sb.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")}='IMRV',");
                                sb.Append($"{Utility.ToStrSqlColumn("POD")}={recordCntr.Pod.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("POL")}={recordCntr.Pol.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("DELIVERY")}={recordCntr.Delivery.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("RANK_CD")}={recordCntr.RankCd.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("IS_SOC")}={(recordCntr.IsSoc ?? false)},");
                                sb.Append($"{Utility.ToStrSqlColumn("SEAL1")}={recordCntr.Seal1.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")}={Utility.ToSqlStrNumeric(recordCntr.GrossWeight)},");
                                sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_FRONT")}={Utility.ToSqlStrNumeric(recordCntr.OverLengthFront)},");
                                sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_AFTER")}={Utility.ToSqlStrNumeric(recordCntr.OverLengthAfter)},");
                                sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_RIGHT")}={Utility.ToSqlStrNumeric(recordCntr.OverWideRight)},");
                                sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_LEFT")}={Utility.ToSqlStrNumeric(recordCntr.OverWideLeft)},");
                                sb.Append($"{Utility.ToStrSqlColumn("OVER_TOP")}={Utility.ToSqlStrNumeric(recordCntr.OverTop)},");
                                sb.Append($"{Utility.ToStrSqlColumn("OVER_SIZE_FLG")}={recordCntr.OverSizeFlg.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")}={recordCntr.SetReeferTemp.ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("REMARKS")}={recordCntr.Remarks.ToSqlStr()},");

                                sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                                sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                                sb.Append($"where  {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {recordCntr.ContainerInfoId} ");

                                sql = sb.ToString();
                                cmd.CommandText = sql;
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (!isExists)
                        { //既存データ無し
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = _conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                sb2.Append($"{recordCntr.ContainerNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                                sb2.Append($"{recordCntr.ContainerSize.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                                sb2.Append($"{recordCntr.ContainerType.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                                sb2.Append($"{recordCntr.ContainerHeight.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                                sb2.Append($"{recordCntr.FreightformCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                sb2.Append($"{recordCntr.PortScheduleId.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BL_ID")},");
                                sb2.Append($"{recordCntr.BlId.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")},");
                                sb2.Append($"{recordCntr.BookingId.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                                sb2.Append($"{recordCntr.ImpOrExp.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"'{Operator}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{recordCntr.VesselCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                                sb2.Append($"{recordCntr.VoyageNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                sb2.Append($"{recordCntr.ShippingCd.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")},");
                                //sb2.Append($"'IMRV',");
                                //sb1.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")},");
                                //sb2.Append($"{recordCntr.ReturnPlaceCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                                sb2.Append($"{recordCntr.Pod.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("POL")},");
                                sb2.Append($"{recordCntr.Pol.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DELIVERY")},");
                                sb2.Append($"{recordCntr.Delivery.ToSqlStr()},");

                                sb1.Append($"{Utility.ToStrSqlColumn("RANK_CD")},");
                                sb2.Append($"{recordCntr.RankCd.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("IS_SOC")},");
                                //sb2.Append($"{recordCntr.IsSoc},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("SEAL1")},");
                                //sb2.Append($"{recordCntr.Seal1.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.GrossWeight)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_FRONT")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverLengthFront)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_AFTER")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverLengthAfter)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_RIGHT")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverWideRight)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_LEFT")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverWideLeft)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OVER_TOP")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverTop)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OVER_SIZE_FLG")},");
                                sb2.Append($"{recordCntr.OverSizeFlg.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                                sb2.Append($"{recordCntr.SetReeferTemp.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("REMARKS")},");
                                sb2.Append($"{recordCntr.Remarks.ToSqlStr()},");

                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'{UpdateUser}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"{Sysdate}");

                                sql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = sql;
                                cmd.ExecuteNonQuery();
                            }
                            InsertMstBlMstContainer(recordCntr.PortScheduleId, recordCntr.BlId, recordCntr.ContainerNo);

                            using (var cmd = new NpgsqlCommand())
                            {
                                var sb = new StringBuilder();
                                sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                                sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                                sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                                sb.Append($"order by {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} desc ");
                                sql = sb.ToString();

                                cmd.Connection = _conn;
                                cmd.CommandText = sql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        mstNacc.Message = string.Format(ErrMsg.NotExistContainerInfoId, recordCntr.ContainerNo);
                                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistContainerInfoId;
                                        return false;
                                    }
                                    recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                                    recordWork.ContainerInfoId = recordCntr.ContainerInfoId;
                                }
                            }
                        }

                        var tmpWk = new YotWorkResult();
                        GetWorkResultNewest(tmpWk, recordCntr.ContainerNo);
                        //最新実績が同じであればスキップ
                        if (tmpWk.OperationCd != recordWork.OperationCd)
                        {
                            //作業予定登録
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = _conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                sb2.Append($"{recordWork.ContainerNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                                sb2.Append($"{recordWork.ContainerInfoId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                                sb2.Append($"{recordWork.ContainerSize.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                                sb2.Append($"{recordWork.ContainerType.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                                sb2.Append($"{recordWork.ContainerHeight.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordWork.GrossWeight)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                                sb2.Append($"{recordWork.FreightformCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_END_DT")},");
                                sb2.Append($"{Utility.ToSqlStrDateTime(recordWork.WorkEndDt)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("REQUESTING_AGENCY_CD")},");
                                sb2.Append($"'GT',");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATION_CD")},");
                                sb2.Append($"{recordWork.OperationCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"'{Operator}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{recordWork.VesselCd.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                                //sb2.Append($"{recordWork.BookingNo.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                //sb2.Append($"{recordWork.BlNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DS_VOYAGE_NO")},");
                                sb2.Append($"{recordWork.DsVoyageNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("LD_VOYAGE_NO")},");
                                sb2.Append($"{recordWork.LdVoyageNo.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                                //sb2.Append($"{recordWork.SetReeferTemp.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_STATE_CD")},");
                                sb2.Append($"9,");
                                sb1.Append($"{Utility.ToStrSqlColumn("CARGOHANDRING_ISSUE_CLASS")},");
                                sb2.Append($"3,");
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_ISSUED_DT")},");
                                sb2.Append($"{Utility.ToSqlStrDateTime(recordWork.WorkEndDt)},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("REMARKS")},");
                                //sb2.Append($"{recordWork.Remarks.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("TERMINAL_CD")},");
                                sb2.Append($"{recordWork.TerminalCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DAMAGE_SOUND_DIV")},");
                                sb2.Append($"{recordWork.DamageSoundDiv.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")},");
                                sb2.Append($"{recordWork.InventoryStatusTo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                sb2.Append($"{recordWork.ShippingCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                sb2.Append($"{recordWork.BlNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                                sb2.Append($"{recordWork.BookingNo.ToSqlStr()},");

                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'{UpdateUser}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"{Sysdate}");

                                sql = $"insert into {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = sql;
                                cmd.ExecuteNonQuery();
                            }
                            using (var cmd = new NpgsqlCommand())
                            { //作業予定ID取得
                                var sb = new StringBuilder();
                                sb.Append($"select * from {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ");
                                sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                                sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordWork.ContainerNo.ToSqlStr()} ");
                                sb.Append($"order by {Utility.ToStrSqlColumn("CREATE_DT")} desc, ");
                                sb.Append($"{Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")} desc ");
                                sql = sb.ToString();

                                cmd.Connection = _conn;
                                cmd.CommandText = sql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        mstNacc.Message = string.Format(ErrMsg.NotExistWorkScheduleId, recordCntr.ContainerNo);
                                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistWorkScheduleId;
                                        return false;
                                    }
                                    recordWork.WorkScheduleId = reader["WORK_SCHEDULE_ID"].ToString().ToInt();
                                }
                            }

                            //作業実績登録
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = _conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")},");
                                sb2.Append($"{recordWork.WorkScheduleId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                sb2.Append($"{recordWork.ContainerNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                                sb2.Append($"{recordWork.ContainerInfoId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                                sb2.Append($"{recordWork.ContainerSize.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                                sb2.Append($"{recordWork.ContainerType.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                                sb2.Append($"{recordWork.ContainerHeight.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordWork.GrossWeight)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                                sb2.Append($"{recordWork.FreightformCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_END_DT")},");
                                sb2.Append($"{Utility.ToSqlStrDateTime(recordWork.WorkEndDt)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("REQUESTING_AGENCY_CD")},");
                                sb2.Append($"'GT',");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATION_CD")},");
                                sb2.Append($"{recordWork.OperationCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"{recordWork.OperatorCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{recordWork.VesselCd.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                                //sb2.Append($"{recordWork.BookingNo.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                //sb2.Append($"{recordWork.BlNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DS_VOYAGE_NO")},");
                                sb2.Append($"{recordWork.DsVoyageNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("LD_VOYAGE_NO")},");
                                sb2.Append($"{recordWork.LdVoyageNo.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                                //sb2.Append($"{recordWork.SetReeferTemp.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_STATE_CD")},");
                                sb2.Append($"9,");
                                sb1.Append($"{Utility.ToStrSqlColumn("CARGOHANDRING_ISSUE_CLASS")},");
                                sb2.Append($"3,");
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_ISSUED_DT")},");
                                sb2.Append($"{Utility.ToSqlStrDateTime(recordWork.WorkEndDt)},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("REMARKS")},");
                                //sb2.Append($"{recordWork.Remarks.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("TERMINAL_CD")},");
                                sb2.Append($"{recordWork.TerminalCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DAMAGE_SOUND_DIV")},");
                                sb2.Append($"{recordWork.DamageSoundDiv.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")},");
                                sb2.Append($"{recordWork.InventoryStatusTo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                sb2.Append($"{recordWork.ShippingCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                sb2.Append($"{recordWork.BlNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                                sb2.Append($"{recordWork.BookingNo.ToSqlStr()},");

                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'{UpdateUser}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"{Sysdate}");

                                sql = $"insert into {Utility.ToStrSqlTable("YOT_WORK_RESULT")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = sql;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
                var mstNacc = new MstNacc(dirShippingCd);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_SysemException;
                mstNacc.Message = ErrMsg.SysemException;
                mstNaccs.Add(mstNacc);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        private bool CheckContainerDataInYotYard(int? containerInfoId, int? impOrExp, string inventoryStatus, string operationPort, string podPolValue, MstContainer recordCntr, List<MstNacc> mstNaccs, MstNacc mstNacc)
        {
            string query = $@"SELECT * FROM {Utility.ToStrSqlTable("YOT_YARD")} 
                                                  WHERE {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 
                                                  AND {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {containerInfoId} 
                                                  ORDER BY {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} DESC";

            using (var cmd = new NpgsqlCommand())
            {
                cmd.Connection = _conn;
                cmd.CommandText = query;

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read() || impOrExp == 0)
                    {
                        impOrExp = inventoryStatus == "IMRV" ? 1 : inventoryStatus == "EXRV" ? 2 : 0;
                        if (impOrExp == 0)
                        {
                            _conn.Close();
                            if (!CheckContainerDataInWorkResult(containerInfoId, impOrExp, operationPort, podPolValue, recordCntr, mstNaccs, mstNacc))
                                return false;
                        }
                    }
                }
            }
            return true;
        }

        private bool CheckContainerDataInWorkResult(int? containerInfoId, int? impOrExp, string operationPort, string podPolValue, MstContainer recordCntr, List<MstNacc> mstNaccs, MstNacc mstNacc)
        {
            string query = $@"SELECT * FROM {Utility.ToStrSqlTable("YOT_WORK_RESULT")} 
                                                  WHERE {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 
                                                  AND {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {containerInfoId} 
                                                  AND ({Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")} = 'IMRV' 
                                                  OR {Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")} = 'EXRV') 
                                                  ORDER BY {Utility.ToStrSqlColumn("WORK_END_DT")} DESC";

            using (var cmd = new NpgsqlCommand())
            {
                cmd.Connection = _conn;
                cmd.CommandText = query;

                _conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var inventoryStatusTo = reader["INVENTORY_STATUS_TO"]?.ToString();
                        impOrExp = inventoryStatusTo == "IMRV" ? 1 : inventoryStatusTo == "EXRV" ? 2 : 0;
                    }
                    else if (!reader.Read() || impOrExp == 0)
                    {
                        if (!SetImpOrExpByOperationPort(operationPort, podPolValue, recordCntr, mstNaccs, mstNacc))
                            return false;
                    }
                }
            }
            return true;
        }

        public bool SetImpOrExpByOperationPort(string operationPort, string podPolValue, MstContainer recordCntr, List<MstNacc> mstNaccs, MstNacc mstNacc)
        {
            var ret = true;

            if (operationPort == "11")
            {
                recordCntr.Pod = podPolValue;
                if (!string.IsNullOrEmpty(recordCntr.Pod) && recordCntr.Pod.StartsWith("JP", StringComparison.OrdinalIgnoreCase))
                    recordCntr.ImpOrExp = 1;
            }
            else if (operationPort == "9")
            {
                recordCntr.Pol = podPolValue;
                if (!string.IsNullOrEmpty(recordCntr.Pol) && recordCntr.Pol.StartsWith("JP", StringComparison.OrdinalIgnoreCase))
                    recordCntr.ImpOrExp = 2;
            }
            else
            {
                mstNacc.Message = string.Format(ErrMsg.NotClassifiedImportExportContainerNo, recordCntr.ContainerNo);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotClassifiedImportExportContainerNo;

                if (mstNacc.NaccsErrorCd.ToInt() != 0)
                {
                    mstNaccs.Add(mstNacc);
                    ret = false;
                }
            }
            return ret;
        }


        internal bool RegistCoarriResult(CoarriBase data, List<MstNacc> mstNaccs, string terminal, string dirShippingCd)
        {
            var ret = false;
            var sql = "";
            try
            {
                //更新系だがトランザクションは張らない
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                foreach (var codecoMain in data.CMainList)
                {
                    var mstNacc = new MstNacc(dirShippingCd);
                    var shippingCd = "";
                    foreach (var group in codecoMain.CGroup2List)
                    {
                        if (group.NAD.PartyQualifier == "CA" || group.NAD.PartyQualifier == "CF")
                        {
                            mstNacc.NaccsErrorCd = "0";
                            shippingCd = GetShippingCdByScac(group.NAD.PartyIdIdentification, mstNacc);
                            if (mstNacc.NaccsErrorCd == "0")
                            {
                                break;
                            }
                        }
                    }
                    if (mstNacc.NaccsErrorCd != "0")
                    {
                        mstNacc.NaccsErrorCd = "0";
                        shippingCd = GetShippingCdByScac(codecoMain.CGroup1.TDT.E3127, mstNacc);
                        if (mstNacc.NaccsErrorCd == "0")
                        {
                            mstNaccs.Add(mstNacc);
                            continue;
                        }
                    }

                    mstNacc = new MstNacc(shippingCd);

                    var voyageNo = codecoMain.CGroup1.TDT.E8028;

                    var vesselCd = "";
                    if (!string.IsNullOrWhiteSpace(codecoMain.CGroup1.TDT.E8178))
                    {
                        vesselCd = GetVesselCdByCallSign(codecoMain.CGroup1.TDT.E8178, mstNacc);
                        if (mstNacc.NaccsErrorCd != "0")
                        {
                            mstNaccs.Add(mstNacc);
                            continue;
                        }
                    }

                    var portScheduleId = 0;
                    if (!string.IsNullOrWhiteSpace(vesselCd))
                    {
                        //入港予定ID取得
                        using (var cmd = new NpgsqlCommand())
                        {
                            var sb = new StringBuilder();
                            sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                            sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                            sb.Append($"and {Utility.ToStrSqlColumn("VESSEL_CD")} = {vesselCd.ToSqlStr()} ");
                            sb.Append($"and ({Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")} = {codecoMain.CGroup1.TDT.E8028.ToSqlStr()} ");
                            sb.Append($"or {Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")} = {codecoMain.CGroup1.TDT.E8028.ToSqlStr()}) ");

                            sql = sb.ToString();

                            cmd.Connection = _conn;
                            cmd.CommandText = sql;

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    portScheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                                }
                            }
                        }
                    }

                    var recordWork = new YotWorkSchedule();
                    foreach (var codecoCntr in codecoMain.CGroup3List)
                    {
                        mstNacc = new MstNacc(shippingCd);
                        var recordCntr = GetSzTyCdByIsoCd(codecoCntr.EQD.C224.E8155, mstNacc);
                        recordCntr.ContainerNo = codecoCntr.EQD.C237.E8260;
                        if (mstNacc.NaccsErrorCd != "0")
                        {
                            mstNacc.Message += $"[コンテナNo.:{recordCntr.ContainerNo}]";
                            mstNaccs.Add(mstNacc);
                            continue;
                        }

                        recordCntr.ShippingCd = shippingCd;
                        recordCntr.VesselCd = vesselCd;
                        recordCntr.PortScheduleId = portScheduleId;
                        recordCntr.VoyageNo = voyageNo;

                        using (var cmd = new NpgsqlCommand())
                        {
                            var sb = new StringBuilder();
                            sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                            sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                            sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                            sb.Append($"order by {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} desc ");
                            sql = sb.ToString();

                            cmd.Connection = _conn;
                            cmd.CommandText = sql;

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                                    recordCntr.ImpOrExp = reader["IMP_OR_EXP"]?.ToString().ToInt();
                                    recordCntr.InventoryStatus = reader["INVENTORY_STATUS"].ToString();
                                }
                            }
                        }

                        var operationPort = codecoCntr.LOCList.FirstOrDefault().E3227;
                        var podPolValue = codecoCntr.LOCList.FirstOrDefault()?.E3225;

                        if (codecoCntr.EQD.E8249 == "3")
                        {//Import
                            recordCntr.ImpOrExp = 1;
                            var blNo = codecoCntr.RFFList?.FirstOrDefault().E1154;

                            recordWork.BlNo = GetBlNo(blNo);

                            if (string.IsNullOrWhiteSpace(recordWork.BlNo))
                            {
                                mstNacc.Message = string.Format(ErrMsg.NotExistBl, blNo.TrimEnd());
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExitBl;
                                mstNaccs.Add(mstNacc);
                                continue;
                            }
                        }
                        else if (codecoCntr.EQD.E8249 == "2")
                        {//Export
                            recordCntr.ImpOrExp = 2;
                            var bookingNo = codecoCntr.RFFList?.FirstOrDefault().E1154;

                            recordWork.BookingNo = GetBookingNo(bookingNo);

                            if (string.IsNullOrWhiteSpace(recordWork.BookingNo))
                            {
                                mstNacc.Message = string.Format(ErrMsg.NotExistBooking, bookingNo.TrimEnd());
                                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistBooking;
                                mstNaccs.Add(mstNacc);
                                continue;
                            }
                        }
                        else
                        {//Other
                            foreach (var frr in codecoCntr.RFFList)
                            {
                                if (frr.E1153 == "BM" || frr.E1153 == "BN")
                                {
                                    // 貨物管理番号（B/L No or Booking番号）
                                    var blBookingNo = frr.E1154;
                                    var queries = new[]
                                    {
                                        new { Table = "MST_BL", Column = "BL_NO", ImpOrExp = 1, IdField = "BL_ID", NoField = "BL_NO" },
                                        new { Table = "MST_BOOKING", Column = "BOOKING_NO", ImpOrExp = 2, IdField = "BOOKING_ID", NoField = "BOOKING_NO" }
                                    };

                                    foreach (var query in queries)
                                    {
                                        sql = new StringBuilder()
                                            .Append($"SELECT * FROM {Utility.ToStrSqlTable(query.Table)} ")
                                            .Append($"WHERE {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ")
                                            .Append($"AND {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} ")
                                            .Append($"AND {Utility.ToStrSqlColumn(query.Column)} = '{blBookingNo}' ")
                                            .ToString();

                                        using (var cmd = new NpgsqlCommand(sql, _conn))
                                        using (var reader = cmd.ExecuteReader())
                                        {
                                            if (reader.Read())
                                            {
                                                recordCntr.ImpOrExp = query.ImpOrExp;
                                                if (query.IdField == "BL_ID")
                                                {
                                                    recordCntr.BlId = reader[query.IdField].ToString().ToInt();
                                                    recordWork.BlNo = reader[query.NoField].ToString();
                                                }
                                                else
                                                {
                                                    recordCntr.BookingId = reader[query.IdField].ToString().ToInt();
                                                    recordWork.BookingNo = reader[query.NoField].ToString();
                                                }
                                            }
                                        }
                                    }
                                    if (!string.IsNullOrWhiteSpace(recordWork.BlNo) && !string.IsNullOrWhiteSpace(recordWork.BookingNo))
                                    {
                                        if (!SetImpOrExpByOperationPort(operationPort, podPolValue, recordCntr, mstNaccs, mstNacc))
                                            return false;
                                    }
                                }
                                else
                                {
                                    if (!CheckContainerDataInYotYard(recordCntr.ContainerInfoId, recordCntr.ImpOrExp, recordCntr.InventoryStatus, operationPort, podPolValue, recordCntr, mstNaccs, mstNacc))
                                        return false;
                                }
                            }
                        }

                        if (operationPort == "7")
                        {
                            recordCntr.Delivery = codecoCntr.LOCList.FirstOrDefault().E3225;
                        }

                        recordCntr.FreightformCd = codecoCntr.EQD.E8169 == "5" ? "F" : "E";

                        foreach (var dim in codecoCntr.DIMList)
                        {
                            recordCntr.OverSizeFlg = 1;

                            double lengthDimension = dim.LengthDimension.ToInt();
                            double widthDimension = dim.WidthDimension.ToInt();
                            double heightDimension = dim.HeightDimension.ToInt();

                            if (dim.MeasureUnitQualifier == "INH")
                            {
                                lengthDimension = (2.54 * lengthDimension);
                                widthDimension = (2.54 * widthDimension);
                                heightDimension = (2.54 * heightDimension);
                            }

                            switch (dim.DimensionQualifier)
                            {
                                case "5":
                                    recordCntr.OverLengthFront = Convert.ToInt32(lengthDimension);
                                    break;
                                case "6":
                                    recordCntr.OverLengthAfter = Convert.ToInt32(lengthDimension);
                                    break;
                                case "7":
                                    recordCntr.OverWideRight = Convert.ToInt32(widthDimension);
                                    break;
                                case "8":
                                    recordCntr.OverWideLeft = Convert.ToInt32(widthDimension);
                                    break;
                                case "9":
                                    recordCntr.OverTop = Convert.ToInt32(heightDimension);
                                    break;
                            }
                        }

                        foreach (var tmpItem in codecoCntr.TMPList)
                        {
                            if (tmpItem.MeasureUnitQualifier == "CEL")
                                recordCntr.SetReeferUnit = 0;
                            else
                                recordCntr.SetReeferUnit = 1;

                            recordCntr.SetReeferTemp = tmpItem.TemperatureSetting;
                        }

                        foreach (var sel in codecoCntr.SELList)
                        {
                            recordCntr.Seal1 = sel.SealNumber;
                        }

                        foreach (var ftx in codecoCntr.FTXList)
                        {
                            recordCntr.Remarks = ftx.FreeText1;
                        }

                        foreach (var dam in codecoCntr.CGroup4List)
                        {
                            if (!string.IsNullOrWhiteSpace(dam.DAM.E7493))
                                recordCntr.RankCd = "D";
                            else
                                recordCntr.RankCd = "S";
                        }

                        foreach (var mea in codecoCntr.MEAList)
                        {
                            recordCntr.GrossWeight = Convert.ToDecimal(mea.E6314);
                        }

                        recordWork.VesselCd = vesselCd;
                        recordWork.ContainerNo = recordCntr.ContainerNo;
                        recordWork.ContainerSize = recordCntr.ContainerSize;
                        recordWork.ContainerType = recordCntr.ContainerType;
                        recordWork.ContainerHeight = recordCntr.ContainerHeight;
                        recordWork.FreightformCd = recordCntr.FreightformCd;
                        recordWork.ShippingCd = shippingCd;
                        recordWork.GrossWeight = recordCntr.GrossWeight;
                        recordWork.DamageSoundDiv = recordCntr.RankCd;

                        if (codecoMain.CHeader.BGM.E1001 == "44" ||
                            codecoMain.CHeader.BGM.E1001 == "98" ||
                            codecoMain.CHeader.BGM.E1001 == "119")
                        { //In
                            recordWork.OperationCd = "DS";
                            recordWork.InventoryStatusTo = InventoryStatus.GetStatusGateInWorkEnd(recordWork.OperationCd, recordWork.FreightformCd);
                            recordWork.DsVoyageNo = voyageNo;
                        }
                        else
                        { //Out
                            recordWork.OperationCd = "LD";
                            recordWork.InventoryStatusTo = InventoryStatus.GetStatusGateOutWorkEnd(recordWork.OperationCd, recordWork.FreightformCd);
                            recordWork.LdVoyageNo = voyageNo;
                        }
                        recordWork.TerminalCd = terminal;
                        var tmp = codecoCntr.DTMList.FirstOrDefault().E2380;
                        recordWork.WorkEndDt = tmp.ToDate();
                        recordCntr.InventoryStatus = recordWork.InventoryStatusTo;

                        //コンテナマスタ登録
                        if (!MergeContainerMaster(recordCntr, mstNacc))
                        {
                            mstNacc.Message = string.Format(ErrMsg.FailRegistContainerMaster, recordCntr.ContainerNo);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_FailRegistContainerMaster;
                            mstNaccs.Add(mstNacc);
                            continue;
                        }

                        if (string.IsNullOrEmpty(recordWork.InventoryStatusTo))
                        {
                            mstNacc.Message = string.Format(ErrMsg.NotSetInventryStatus, recordWork.ContainerNo);
                            mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotSetInventryStatus;
                            return false;
                        }

                        //コンテナ情報登録
                        bool isExitCntrInWork = true;
                        var isExists = false;
                        using (var cmd = new NpgsqlCommand())
                        {
                            var sb = new StringBuilder();
                            sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                            sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                            if (recordCntr.PortScheduleId > 0)
                            {
                                sb.Append($"and {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {recordCntr.PortScheduleId} ");
                            }
                            sql = sb.ToString();

                            cmd.Connection = _conn;
                            cmd.CommandText = sql;

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    isExists = true;
                                    recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                                    recordWork.ContainerInfoId = recordCntr.ContainerInfoId;

                                    _conn.Close();
                                    if (HandleIsExistContainer(recordCntr.ContainerInfoId))
                                        isExitCntrInWork = false;
                                }
                            }
                        }
                        if (isExists && isExitCntrInWork)
                        { //既存データあり
                          //using (var cmd = new NpgsqlCommand())
                          //{
                          //    cmd.Connection = _conn;
                          //    var sb = new StringBuilder();
                          //    sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} set ");
                          //    sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")}={recordCntr.ContainerNo.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")}={recordCntr.ContainerSize.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")}={recordCntr.ContainerType.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")}={recordCntr.ContainerHeight.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")}={recordCntr.FreightformCd.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")}={recordCntr.PortScheduleId},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("BL_ID")}={recordCntr.BlId},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")}={recordCntr.ImpOrExp},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")}='{Operator}',");
                          //    sb.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")}={recordCntr.VesselCd.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")}={recordCntr.VoyageNo.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")}={recordCntr.ShippingCd.ToSqlStr()},");
                          //    //sb.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")}='IMRV',");
                          //    sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}={recordCntr.ReturnPlaceCd.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("POD")}={recordCntr.Pod.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("POL")}={recordCntr.Pol.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("DELIVERY")}={recordCntr.Delivery.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("RANK_CD")}={recordCntr.RankCd.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("IS_SOC")}={recordCntr.IsSoc},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("SEAL1")}={recordCntr.Seal1.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")}={Utility.ToSqlStrNumeric(recordCntr.GrossWeight)},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_FRONT")}={Utility.ToSqlStrNumeric(recordCntr.OverLengthFront)},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_AFTER")}={Utility.ToSqlStrNumeric(recordCntr.OverLengthAfter)},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_RIGHT")}={Utility.ToSqlStrNumeric(recordCntr.OverWideRight)},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_LEFT")}={Utility.ToSqlStrNumeric(recordCntr.OverWideLeft)},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("OVER_TOP")}={Utility.ToSqlStrNumeric(recordCntr.OverTop)},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("OVER_SIZE_FLG")}={recordCntr.OverSizeFlg},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")}={recordCntr.SetReeferTemp.ToSqlStr()},");
                          //    sb.Append($"{Utility.ToStrSqlColumn("REMARKS")}={recordCntr.Remarks.ToSqlStr()},");

                            //    sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                            //    sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                            //    sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                            //    sb.Append($"where  {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {recordCntr.ContainerInfoId} ");

                            //    sql = sb.ToString();
                            //    cmd.CommandText = sql;
                            //    cmd.ExecuteNonQuery();
                            //}
                        }
                        else if (!isExists)
                        { //既存データ無し
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = _conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                sb2.Append($"{recordCntr.ContainerNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                                sb2.Append($"{recordCntr.ContainerSize.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                                sb2.Append($"{recordCntr.ContainerType.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                                sb2.Append($"{recordCntr.ContainerHeight.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                                sb2.Append($"{recordCntr.FreightformCd.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                //sb2.Append($"{recordCntr.PortScheduleId},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("BL_ID")},");
                                //sb2.Append($"{recordCntr.BlId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                                sb2.Append($"{recordCntr.ImpOrExp.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"'{Operator}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{recordCntr.VesselCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                                sb2.Append($"{recordCntr.VoyageNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                sb2.Append($"{recordCntr.ShippingCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BL_ID")},");
                                sb2.Append($"{recordCntr.BlId.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")},");
                                sb2.Append($"{recordCntr.BookingId.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")},");
                                //sb2.Append($"'IMRV',");
                                sb1.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")},");
                                sb2.Append($"{recordCntr.ReturnPlaceCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                                sb2.Append($"{recordCntr.Pod.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("POL")},");
                                sb2.Append($"{recordCntr.Pol.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DELIVERY")},");
                                sb2.Append($"{recordCntr.Delivery.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("RANK_CD")},");
                                sb2.Append($"{recordCntr.RankCd.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("IS_SOC")},");
                                //sb2.Append($"{recordCntr.IsSoc},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SEAL1")},");
                                sb2.Append($"{recordCntr.Seal1.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.GrossWeight)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_FRONT")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverLengthFront)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_AFTER")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverLengthAfter)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_RIGHT")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverWideRight)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_LEFT")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverWideLeft)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OVER_TOP")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordCntr.OverTop)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OVER_SIZE_FLG")},");
                                sb2.Append($"{recordCntr.OverSizeFlg.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                                sb2.Append($"{recordCntr.SetReeferTemp.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("REMARKS")},");
                                sb2.Append($"{recordCntr.Remarks.ToSqlStr()},");

                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'{UpdateUser}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"{Sysdate}");

                                sql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = sql;
                                cmd.ExecuteNonQuery();
                            }

                            using (var cmd = new NpgsqlCommand())
                            {
                                var sb = new StringBuilder();
                                sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                                sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                                sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordCntr.ContainerNo.ToSqlStr()} ");
                                sb.Append($"order by {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} desc ");
                                sql = sb.ToString();

                                cmd.Connection = _conn;
                                cmd.CommandText = sql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        mstNacc.Message = string.Format(ErrMsg.NotExistContainerInfoId, recordCntr.ContainerNo);
                                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistContainerInfoId;
                                        return false;
                                    }
                                    recordCntr.ContainerInfoId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                                    recordWork.ContainerInfoId = recordCntr.ContainerInfoId;
                                }
                            }
                        }

                        var tmpWk = new YotWorkResult();
                        GetWorkResultNewest(tmpWk, recordCntr.ContainerNo);
                        //最新実績が同じであればスキップ
                        if (tmpWk.OperationCd != recordWork.OperationCd)
                        {

                            //作業予定登録
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = _conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                sb2.Append($"{recordWork.ContainerNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                                sb2.Append($"{recordWork.ContainerInfoId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                                sb2.Append($"{recordWork.ContainerSize.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                                sb2.Append($"{recordWork.ContainerType.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                                sb2.Append($"{recordWork.ContainerHeight.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordWork.GrossWeight)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                                sb2.Append($"{recordWork.FreightformCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_END_DT")},");
                                sb2.Append($"{Utility.ToSqlStrDateTime(recordWork.WorkEndDt)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("REQUESTING_AGENCY_CD")},");
                                sb2.Append($"'GT',");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATION_CD")},");
                                sb2.Append($"{recordWork.OperationCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"'{Operator}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{recordWork.VesselCd.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                                //sb2.Append($"{recordWork.BookingNo.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                //sb2.Append($"{recordWork.BlNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DS_VOYAGE_NO")},");
                                sb2.Append($"{recordWork.DsVoyageNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("LD_VOYAGE_NO")},");
                                sb2.Append($"{recordWork.LdVoyageNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                                sb2.Append($"{recordWork.SetReeferTemp.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_STATE_CD")},");
                                sb2.Append($"9,");
                                sb1.Append($"{Utility.ToStrSqlColumn("CARGOHANDRING_ISSUE_CLASS")},");
                                sb2.Append($"3,");
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_ISSUED_DT")},");
                                sb2.Append($"{Utility.ToSqlStrDateTime(recordWork.WorkEndDt)},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("REMARKS")},");
                                //sb2.Append($"{recordWork.Remarks.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("TERMINAL_CD")},");
                                sb2.Append($"{recordWork.TerminalCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                sb2.Append($"{recordWork.ShippingCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                sb2.Append($"{recordWork.BlNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                                sb2.Append($"{recordWork.BookingNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DAMAGE_SOUND_DIV")},");
                                sb2.Append($"{recordWork.DamageSoundDiv.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")},");
                                sb2.Append($"{recordWork.InventoryStatusTo.ToSqlStr()},");

                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'{UpdateUser}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"{Sysdate}");

                                sql = $"insert into {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = sql;
                                cmd.ExecuteNonQuery();
                            }
                            using (var cmd = new NpgsqlCommand())
                            { //作業予定ID取得
                                var sb = new StringBuilder();
                                sb.Append($"select * from {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ");
                                sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                                sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {recordWork.ContainerNo.ToSqlStr()} ");
                                sb.Append($"order by {Utility.ToStrSqlColumn("CREATE_DT")} desc, ");
                                sb.Append($"{Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")} desc ");
                                sql = sb.ToString();

                                cmd.Connection = _conn;
                                cmd.CommandText = sql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        mstNacc.Message = string.Format(ErrMsg.NotExistWorkScheduleId, recordCntr.ContainerNo);
                                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistWorkScheduleId;
                                        return false;
                                    }
                                    recordWork.WorkScheduleId = reader["WORK_SCHEDULE_ID"].ToString().ToInt();
                                }
                            }

                            //作業実績登録
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = _conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")},");
                                sb2.Append($"{recordWork.WorkScheduleId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                sb2.Append($"{recordWork.ContainerNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                                sb2.Append($"{recordWork.ContainerInfoId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                                sb2.Append($"{recordWork.ContainerSize.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                                sb2.Append($"{recordWork.ContainerType.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                                sb2.Append($"{recordWork.ContainerHeight.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                                sb2.Append($"{Utility.ToSqlStrNumeric(recordWork.GrossWeight)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                                sb2.Append($"{recordWork.FreightformCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_END_DT")},");
                                sb2.Append($"{Utility.ToSqlStrDateTime(recordWork.WorkEndDt)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("REQUESTING_AGENCY_CD")},");
                                sb2.Append($"'GT',");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATION_CD")},");
                                sb2.Append($"{recordWork.OperationCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"'{Operator}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{recordWork.VesselCd.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                                //sb2.Append($"{recordWork.BookingNo.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                //sb2.Append($"{recordWork.BlNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DS_VOYAGE_NO")},");
                                sb2.Append($"{recordWork.DsVoyageNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("LD_VOYAGE_NO")},");
                                sb2.Append($"{recordWork.LdVoyageNo.ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                                //sb2.Append($"{recordWork.SetReeferTemp.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_STATE_CD")},");
                                sb2.Append($"9,");
                                sb1.Append($"{Utility.ToStrSqlColumn("CARGOHANDRING_ISSUE_CLASS")},");
                                sb2.Append($"3,");
                                sb1.Append($"{Utility.ToStrSqlColumn("WORK_ISSUED_DT")},");
                                sb2.Append($"{Utility.ToSqlStrDateTime(recordWork.WorkEndDt)},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("REMARKS")},");
                                //sb2.Append($"{recordWork.Remarks.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("TERMINAL_CD")},");
                                sb2.Append($"{recordWork.TerminalCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DAMAGE_SOUND_DIV")},");
                                sb2.Append($"{recordWork.DamageSoundDiv.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")},");
                                sb2.Append($"{recordWork.InventoryStatusTo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                sb2.Append($"{recordWork.ShippingCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                sb2.Append($"{recordWork.BlNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                                sb2.Append($"{recordWork.BookingNo.ToSqlStr()},");

                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'{UpdateUser}',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"{Sysdate}");

                                sql = $"insert into {Utility.ToStrSqlTable("YOT_WORK_RESULT")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = sql;
                                cmd.ExecuteNonQuery();
                            }

                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
                var mstNacc = new MstNacc(dirShippingCd);
                mstNacc.NaccsErrorCd = ErrMsg.ErrNo_SysemException;
                mstNacc.Message = ErrMsg.SysemException;
                mstNaccs.Add(mstNacc);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        private string GetBookingNo(string bookingNo)
        {
            var booking_No = "";
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_BOOKING")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_NO")} = {booking_No.ToSqlStr()} ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ret = true;
                            booking_No = reader["BOOKING_NO"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return booking_No;
        }

        private string GetBlNo(string blNo)
        {
            var bl_No = "";
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_BL")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("BL_NO")} = {bl_No.ToSqlStr()} ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ret = true;
                            bl_No = reader["BL_NO"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return bl_No;
        }

        internal bool GetVessels(List<MsmVessel> vesselList)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_VESSELS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var tem = new MsmVessel();
                            ReadStringToDataClass(reader, tem);
                            vesselList.Add(tem);
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetContainer(MsmContainer item, string containerNo)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_CONTAINERS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_NO")} = '{containerNo}' ");
                    sb.Append($"and {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        ReadStringToDataClass(reader, item);
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetPermission(MstPermission item, int cntrInfoId)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PERMISSION")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {cntrInfoId} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        ReadStringToDataClass(reader, item);
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        private void ReadStringToDataClass(NpgsqlDataReader reader, MsmContainer item)
        {
            item.MarukanFlg = ReadString(reader, "MARUKAN_FLG").ToInt();
            item.TareWeight = ReadString(reader, "TARE_WEIGHT").ToInt();
        }

        private void ReadStringToDataClass(NpgsqlDataReader reader, MstPermission item)
        {
            item.DsListNo = ReadString(reader, "DS_LIST_NO").TrimEnd();
            item.DsListDate = ReadString(reader, "DS_LIST_DATE").ToDate();
        }

        internal bool GetShippingLines(List<MsmShippingLine> shippingList)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_SHIPPING_LINES")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var tem = new MsmShippingLine();
                            ReadStringToDataClass(reader, tem);
                            shippingList.Add(tem);
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool UpdateWorkResultSendEnd(YotWorkResult work)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = _conn;

                    var sb = new StringBuilder();
                    sb.Append($"update {Utility.ToStrSqlTable("YOT_WORK_RESULT")} set ");
                    sb.Append($"{Utility.ToStrSqlColumn("IS_REQUESTING_SENDING_EDIFACT")}=false,");
                    sb.Append($"{Utility.ToStrSqlColumn("SENT_EDIFACT_AT")}={Sysdate}, ");
                    sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                    sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}', ");
                    sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}={Sysdate} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("ORDER_ID")} = {work.OrderId} ");

                    sql = sb.ToString();
                    cmd.CommandText = sql;
                    cmd.ExecuteNonQuery();
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetContainerInfo(MstContainer cntr, int cntrInfoId)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {cntrInfoId} ");


                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        ReadStringToDataClass(reader, cntr);
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetWorkResultsIsSendRequest(YotWorkResultList works)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("YOT_WORK_RESULT")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("IS_REQUESTING_SENDING_EDIFACT")} = true ");
                    sb.Append($"order by {Utility.ToStrSqlColumn("ORDER_ID")} ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var work = new YotWorkResult();
                            ReadStringToDataClass(reader, work);
                            works.Add(work);
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetPortSchedule(MstPortschedule item, int portScheduleId)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} ");


                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        ReadStringToDataClass(reader, item);
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetBl(MstBl item, int blId)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_BL")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("BL_ID")} = {blId} ");


                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        ReadStringToDataClass(reader, item);
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetBooking(MstBooking item, int bookingId)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_BOOKING")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_ID")} = {bookingId} ");


                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        ReadStringToDataClass(reader, item);
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetIsoSzTpList(List<MsmCommonChange> lst)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_COMMON_CHANGES")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("COMMON_DIV")} = 'ST' ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var tem = new MsmCommonChange();
                            ReadStringToDataClass(reader, tem);
                            lst.Add(tem);
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetChangePortList(List<MsmCommonChange> lst, string shippingCd)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_COMMON_CHANGES")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("COMMON_DIV")} = 'PT' ");
                    sb.Append($"and {Utility.ToStrSqlColumn("VALUE1")} = {shippingCd.ToSqlStr()} ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var tem = new MsmCommonChange();
                            ReadStringToDataClass(reader, tem);
                            lst.Add(tem);
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetPortList(List<MsmPort> lst)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_PORTS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var tem = new MsmPort();
                            ReadStringToDataClass(reader, tem);
                            lst.Add(tem);
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetTerminalCdList(List<MsmOperatorYard> lst)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_OPERATOR_YARD")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var tem = new MsmOperatorYard();
                            ReadStringToDataClass(reader, tem);
                            lst.Add(tem);
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetNaccsListSendErrorFlag(List<MstNacc> lst)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_NACCS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and ({Utility.ToStrSqlColumn("SENDERROR_FLAG")} = 0 ");
                    sb.Append($"or {Utility.ToStrSqlColumn("SENDERROR_FLAG")} is NULL) ");
                    sb.Append($"and {Utility.ToStrSqlColumn("NACCS_ERROR_CD")} <> '0' ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var tem = new MstNacc();
                            ReadStringToDataClass(reader, tem);
                            lst.Add(tem);
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool UpdateNaccsSendErrorFlag(MstNacc item)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = _conn;

                    var sb = new StringBuilder();
                    sb.Append($"update {Utility.ToStrSqlTable("MST_NACCS")} set ");
                    sb.Append($"{Utility.ToStrSqlColumn("SENDERROR_FLAG")}=1,");
                    sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                    sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}', ");
                    sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}={Sysdate} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("NACCS_ID")} = {item.NaccsId} ");

                    sql = sb.ToString();
                    cmd.CommandText = sql;
                    cmd.ExecuteNonQuery();
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }
        internal bool UpdateNaccsSendErrorFinish(MstNacc item)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = _conn;

                    var sb = new StringBuilder();
                    sb.Append($"update {Utility.ToStrSqlTable("MST_NACCS")} set ");
                    sb.Append($"{Utility.ToStrSqlColumn("SENDERROR_FLAG")}=0,");
                    sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                    sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}', ");
                    sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}={Sysdate} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("NACCS_ID")} = {item.NaccsId} ");

                    sql = sb.ToString();
                    cmd.CommandText = sql;
                    cmd.ExecuteNonQuery();
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }


        internal bool GetNotificationSettings(List<MsmNotificationSetting> lst, string terminalCd, string fileType, string shippingCd)
        {
            var ret = false;
            var sql = "";
            try
            {
                //todo: メール送信は今はダミーアカウントを使う
                terminalCd = "RC2";
                fileType = "IMI";
                shippingCd = "WHL";
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_NOTIFICATION_SETTINGS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("TERMINAL_CD")} = {terminalCd.ToSqlStr()} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("NOTIFICATION_TYPE")} = {fileType.ToSqlStr()} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("SHIPPING_CD")} = {shippingCd.ToSqlStr()} ");

                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new MsmNotificationSetting();
                            ReadStringToDataClass(reader, item);
                            lst.Add(item);
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        internal bool GetWorkResultNewest(YotWorkResult wk, string containerNo)
        {
            var ret = false;
            var sql = "";
            try
            {
                DbStart(false, MethodBase.GetCurrentMethod().Name);

                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("YOT_WORK_RESULT")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {containerNo.ToSqlStr()} ");
                    sb.Append($"order by {Utility.ToStrSqlColumn("WORK_END_DT")} desc, ");
                    sb.Append($"{Utility.ToStrSqlColumn("CREATE_DT")} desc ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        ReadStringToDataClass(reader, wk);
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            finally
            {
                DbEnd(ret);
            }
            return ret;
        }

        #endregion

        #region -- Private Methods --

        #region -- Readerからデータテーブルに変換する共通関数 --

        private void ReadStringToDataClass(NpgsqlDataReader reader, MsmPort item)
        {
            item.PortCd = ReadString(reader, "PORT_CD").TrimEnd();
            item.PortNm = ReadString(reader, "PORT_NM").TrimEnd();
            item.UnLocode = ReadString(reader, "UN_LOCODE").TrimEnd();
            item.BackColor = ReadString(reader, "BACK_COLOR").TrimEnd();
            item.TextColor = ReadString(reader, "TEXT_COLOR").TrimEnd();
            item.PortOfCallFlg = ReadString(reader, "PORT_OF_CALL_FLG").ToInt();
            item.DeleteFlg = ReadString(reader, "DELETE_FLG").ToInt();
            item.LastUpdatedByCd = ReadString(reader, "LAST_UPDATED_BY_CD").TrimEnd();
            item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
        }

        private void ReadStringToDataClass(NpgsqlDataReader reader, MsmShippingLine item)
        {
            item.ShippingCd = ReadString(reader, "SHIPPING_CD").TrimEnd();
            item.ShippingNmEng = ReadString(reader, "SHIPPING_NM_ENG").TrimEnd();
            item.ShippingNmJpn = ReadString(reader, "SHIPPING_NM_JPN").TrimEnd();
            item.NaccsCd = ReadString(reader, "NACCS_CD").TrimEnd();
            item.BackColor = ReadString(reader, "BACK_COLOR").TrimEnd();
            item.TextColor = ReadString(reader, "TEXT_COLOR").TrimEnd();
            item.AdminAddress = ReadString(reader, "ADMIN_ADDRESS").TrimEnd();
            item.NmOfRepresentative = ReadString(reader, "NM_OF_REPRESENTATIVE").TrimEnd();
            item.ParentCompany = ReadString(reader, "PARENT_COMPANY").TrimEnd();
            item.DmFreetimeReckoningDateDivF = ReadString(reader, "DM_FREETIME_RECKONING_DATE_DIV_F").ToInt();
            item.DmFreetimeNumberOfDaysF = ReadString(reader, "DM_FREETIME_NUMBER_OF_DAYS_F").ToInt();
            item.DmNotHolidayFlgF = ReadString(reader, "DM_NOT_HOLIDAY_FLG_F").ToInt();
            item.DmNotSaturdayFlgF = ReadString(reader, "DM_NOT_SATURDAY_FLG_F").ToInt();
            item.DmNotSundayFlgF = ReadString(reader, "DM_NOT_SUNDAY_FLG_F").ToInt();
            item.DmFreetimeReckoningDateDivR = ReadString(reader, "DM_FREETIME_RECKONING_DATE_DIV_R").ToInt();
            item.DmFreetimeNumberOfDaysR = ReadString(reader, "DM_FREETIME_NUMBER_OF_DAYS_R").ToInt();
            item.DmNotHolidayFlgR = ReadString(reader, "DM_NOT_HOLIDAY_FLG_R").ToInt();
            item.DmNotSaturdayFlgR = ReadString(reader, "DM_NOT_SATURDAY_FLG_R").ToInt();
            item.DmNotSundayFlgR = ReadString(reader, "DM_NOT_SUNDAY_FLG_R").ToInt();
            item.DmFreetimeReckoningDateDivE = ReadString(reader, "DM_FREETIME_RECKONING_DATE_DIV_E").ToInt();
            item.DmFreetimeNumberOfDaysE = ReadString(reader, "DM_FREETIME_NUMBER_OF_DAYS_E").ToInt();
            item.DmNotHolidayFlgE = ReadString(reader, "DM_NOT_HOLIDAY_FLG_E").ToInt();
            item.DmNotSaturdayFlgE = ReadString(reader, "DM_NOT_SATURDAY_FLG_E").ToInt();
            item.DmNotSundayFlgE = ReadString(reader, "DM_NOT_SUNDAY_FLG_E").ToInt();
            item.DtFreetimeReckoningDateDivF = ReadString(reader, "DT_FREETIME_RECKONING_DATE_DIV_F").ToInt();
            item.DtFreetimeNumberOfDaysF = ReadString(reader, "DT_FREETIME_NUMBER_OF_DAYS_F").ToInt();
            item.DtNotHolidayFlgF = ReadString(reader, "DT_NOT_HOLIDAY_FLG_F").ToInt();
            item.DtNotSaturdayFlgF = ReadString(reader, "DT_NOT_SATURDAY_FLG_F").ToInt();
            item.DtNotSundayFlgF = ReadString(reader, "DT_NOT_SUNDAY_FLG_F").ToInt();
            item.DtFreetimeReckoningDateDivR = ReadString(reader, "DT_FREETIME_RECKONING_DATE_DIV_R").ToInt();
            item.DtFreetimeNumberOfDaysR = ReadString(reader, "DT_FREETIME_NUMBER_OF_DAYS_R").ToInt();
            item.DtNotHolidayFlgR = ReadString(reader, "DT_NOT_HOLIDAY_FLG_R").ToInt();
            item.DtNotSaturdayFlgR = ReadString(reader, "DT_NOT_SATURDAY_FLG_R").ToInt();
            item.DtNotSundayFlgR = ReadString(reader, "DT_NOT_SUNDAY_FLG_R").ToInt();
            item.DtFreetimeReckoningDateDivE = ReadString(reader, "DT_FREETIME_RECKONING_DATE_DIV_E").ToInt();
            item.DtFreetimeNumberOfDaysE = ReadString(reader, "DT_FREETIME_NUMBER_OF_DAYS_E").ToInt();
            item.DtNotHolidayFlgE = ReadString(reader, "DT_NOT_HOLIDAY_FLG_E").ToInt();
            item.DtNotSaturdayFlgE = ReadString(reader, "DT_NOT_SATURDAY_FLG_E").ToInt();
            item.DtNotSundayFlgE = ReadString(reader, "DT_NOT_SUNDAY_FLG_E").ToInt();
            item.IsRequiredOutputEdiWithoutScacCode = ReadString(reader, "IS_REQUIRED_OUTPUT_EDI_WITHOUT_SCAC_CODE").TrimEnd().ToLower() == "true";
            item.IsRequiredAutoCodecoSending = ReadString(reader, "IS_REQUIRED_AUTO_CODECO_SENDING").TrimEnd().ToLower() == "true";
            item.AutoCodecoSendingInterval = ReadString(reader, "AUTO_CODECO_SENDING_INTERVAL").ToInt();
            item.OutputCodecoFormat = ReadString(reader, "OUTPUT_CODECO_FORMAT").ToInt();
            item.IsRequiredAutoCoarriSending = ReadString(reader, "IS_REQUIRED_AUTO_COARRI_SENDING").TrimEnd().ToLower() == "true";
            item.AutoCoarriSendingInterval = ReadString(reader, "AUTO_COARRI_SENDING_INTERVAL").ToInt();
            item.DeleteFlg = ReadString(reader, "DELETE_FLG").ToInt();
            item.LastUpdatedByCd = ReadString(reader, "LAST_UPDATED_BY_CD").TrimEnd();
            item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
        }
        private void ReadStringToDataClass(NpgsqlDataReader reader, MsmVessel item)
        {
            item.VesselCd = ReadString(reader, "VESSEL_CD").TrimEnd();
            item.VesselNmEng = ReadString(reader, "VESSEL_NM_ENG").TrimEnd();
            item.VesselNmJpn = ReadString(reader, "VESSEL_NM_JPN").TrimEnd();
            item.VesselRnEng = ReadString(reader, "VESSEL_RN_ENG").TrimEnd();
            item.CallSign = ReadString(reader, "CALL_SIGN").TrimEnd();
            item.ImoNo = ReadString(reader, "IMO_NO").TrimEnd();
            item.Nationality = ReadString(reader, "NATIONALITY").TrimEnd();
            item.ShippingCd = ReadString(reader, "SHIPPING_CD").TrimEnd();
            item.BackColor = ReadString(reader, "BACK_COLOR").TrimEnd();
            item.TextColor = ReadString(reader, "TEXT_COLOR").TrimEnd();
            item.Length = ReadString(reader, "LENGTH").ToInt();
            item.BowToBridge = ReadString(reader, "BOW_TO_BRIDGE").ToInt();
            item.GrossTonnage = ReadString(reader, "GROSS_TONNAGE").ToInt();
            item.PureTonnage = ReadString(reader, "PURE_TONNAGE").ToInt();
            item.InnerFlg = ReadString(reader, "INNER_FLG").ToInt();
            item.DeleteFlg = ReadString(reader, "DELETE_FLG").ToInt();
            item.LastUpdatedByCd = ReadString(reader, "LAST_UPDATED_BY_CD").TrimEnd();
            item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
        }

        private void ReadStringToDataClass(NpgsqlDataReader reader, MsmCommonChange item)
        {
            item.CommonDiv = ReadString(reader, "COMMON_DIV").TrimEnd();
            item.CommonCd = ReadString(reader, "COMMON_CD").TrimEnd();
            item.Value1 = ReadString(reader, "VALUE1").TrimEnd();
            item.Value2 = ReadString(reader, "VALUE2").TrimEnd();
            item.Value3 = ReadString(reader, "VALUE3").TrimEnd();
            item.Value4 = ReadString(reader, "VALUE4").TrimEnd();
            item.Value5 = ReadString(reader, "VALUE5").TrimEnd();
            item.DeleteFlg = ReadString(reader, "DELETE_FLG").ToInt();
            item.LastUpdatedByCd = ReadString(reader, "LAST_UPDATED_BY_CD").TrimEnd();
            item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
        }

        private void ReadStringToDataClass(NpgsqlDataReader reader, MsmOperatorYard item)
        {
            item.ShippingCd = ReadString(reader, "SHIPPING_CD").TrimEnd();
            item.TerminalCd = ReadString(reader, "TERMINAL_CD").TrimEnd();
            item.ShippingTerminalCd = ReadString(reader, "SHIPPING_TERMINAL_CD").TrimEnd();
            item.DeleteFlg = ReadString(reader, "DELETE_FLG").ToInt();
            item.LastUpdatedByCd = ReadString(reader, "LAST_UPDATED_BY_CD").TrimEnd();
            item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
        }

        private void ReadStringToDataClass(NpgsqlDataReader reader, MsmNotificationSetting item)
        {
            item.Id = ReadString(reader, "ID").ToInt();
            item.TerminalCd = ReadString(reader, "TERMINAL_CD").TrimEnd();
            item.NotificationType = ReadString(reader, "NOTIFICATION_TYPE").TrimEnd();
            item.ShippingCd = ReadString(reader, "SHIPPING_CD").TrimEnd();
            item.SendingAddress = ReadString(reader, "SENDING_ADDRESS").TrimEnd();
            item.SendingMessage = ReadString(reader, "SENDING_MESSAGE").TrimEnd();
            item.DeleteFlg = ReadString(reader, "DELETE_FLG").ToInt();
            item.LastUpdatedByCd = ReadString(reader, "LAST_UPDATED_BY_CD").TrimEnd();
            item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
        }

        private void ReadStringToDataClass(NpgsqlDataReader reader, MstBl item)
        {
            item.BlId = ReadString(reader, "BL_ID").ToInt();
            item.BlNo = ReadString(reader, "BL_NO").TrimEnd();
            item.PortScheduleId = ReadString(reader, "PORT_SCHEDULE_ID").ToInt();
            item.OperatorCd = ReadString(reader, "OPERATOR_CD").TrimEnd();
            item.OperatorNmJpn = ReadString(reader, "OPERATOR_NM_JPN").TrimEnd();
            item.ShippingCd = ReadString(reader, "SHIPPING_CD").TrimEnd();
            item.ShippingNmJpn = ReadString(reader, "SHIPPING_NM_JPN").TrimEnd();
            item.ShippingNmEng = ReadString(reader, "SHIPPING_NM_ENG").TrimEnd();
            item.VesselCd = ReadString(reader, "VESSEL_CD").TrimEnd();
            item.VesselNmJpn = ReadString(reader, "VESSEL_NM_JPN").TrimEnd();
            item.VesselNmEng = ReadString(reader, "VESSEL_NM_ENG").TrimEnd();
            item.VoyageNo = ReadString(reader, "VOYAGE_NO").TrimEnd();
            item.BlType = ReadString(reader, "BL_TYPE").TrimEnd();
            item.ReceiveType = ReadString(reader, "RECEIVE_TYPE").TrimEnd();
            item.DeliveryType = ReadString(reader, "DELIVERY_TYPE").TrimEnd();
            item.Por = ReadString(reader, "POR").TrimEnd();
            item.Pot = ReadString(reader, "POT").TrimEnd();
            item.Pol = ReadString(reader, "POL").TrimEnd();
            item.Pod = ReadString(reader, "POD").TrimEnd();
            item.FinalDestinationCd = ReadString(reader, "FINAL_DESTINATION_CD").TrimEnd();
            item.ShipperNm = ReadString(reader, "SHIPPER_NM").TrimEnd();
            item.ShipperAddr = ReadString(reader, "SHIPPER_ADDR").TrimEnd();
            item.ConsigneeNm = ReadString(reader, "CONSIGNEE_NM").TrimEnd();
            item.ConsigneeAddr = ReadString(reader, "CONSIGNEE_ADDR").TrimEnd();
            item.NotifyPartyNm = ReadString(reader, "NOTIFY_PARTY_NM").TrimEnd();
            item.NotifyPartyAddr = ReadString(reader, "NOTIFY_PARTY_ADDR").TrimEnd();
            item.Marks = ReadString(reader, "MARKS").TrimEnd();
            item.CommodityNmEng = ReadString(reader, "COMMODITY_NM_ENG").TrimEnd();
            item.CommodityNmJpn = ReadString(reader, "COMMODITY_NM_JPN").TrimEnd();
            item.DangerImdg1 = ReadString(reader, "DANGER_IMDG1").TrimEnd();
            item.DangerImdg2 = ReadString(reader, "DANGER_IMDG2").TrimEnd();
            item.DangerImdg3 = ReadString(reader, "DANGER_IMDG3").TrimEnd();
            item.DangerImdg4 = ReadString(reader, "DANGER_IMDG4").TrimEnd();
            item.DangerImdg5 = ReadString(reader, "DANGER_IMDG5").TrimEnd();
            item.DangerUn1 = ReadString(reader, "DANGER_UN1").TrimEnd();
            item.DangerUn2 = ReadString(reader, "DANGER_UN2").TrimEnd();
            item.DangerUn3 = ReadString(reader, "DANGER_UN3").TrimEnd();
            item.DangerUn4 = ReadString(reader, "DANGER_UN4").TrimEnd();
            item.DangerUn5 = ReadString(reader, "DANGER_UN5").TrimEnd();
            item.HsCd = ReadString(reader, "HS_CD").TrimEnd();
            item.Quantity = ReadString(reader, "QUANTITY").ToInt();
            item.PackageCd = ReadString(reader, "PACKAGE_CD").TrimEnd();
            item.CargoWeight = ReadString(reader, "CARGO_WEIGHT").ToInt();
            item.Measurement = ReadString(reader, "MEASUREMENT").ToInt();
            item.SetTemperature = ReadString(reader, "SET_TEMPERATURE").TrimEnd();
            item.TemperatureUnit = ReadString(reader, "TEMPERATURE_UNIT").TrimEnd();
            item.DsServiceCd = ReadString(reader, "DS_SERVICE_CD").TrimEnd();
            item.LdServiceCd = ReadString(reader, "LD_SERVICE_CD").TrimEnd();
            item.ForwarderCd = ReadString(reader, "FORWARDER_CD").TrimEnd();
            item.ForwarderNm = ReadString(reader, "FORWARDER_NM").TrimEnd();
            item.ForwarderAddress = ReadString(reader, "FORWARDER_ADDRESS").TrimEnd();
            item.FreightformCd = ReadString(reader, "FREIGHTFORM_CD").TrimEnd();
            item.DsService = ReadString(reader, "DS_SERVICE").TrimEnd();
            item.GrossWeight = ReadString(reader, "GROSS_WEIGHT").ToInt();
            item.PermissionInYard = ReadString(reader, "PERMISSION_IN_YARD").TrimEnd();
            item.CoastalTransportFlg = ReadString(reader, "COASTAL_TRANSPORT_FLG").ToInt();
            item.SpecialRemarksCd = ReadString(reader, "SPECIAL_REMARKS_CD").TrimEnd();
            item.Remarks = ReadString(reader, "REMARKS").TrimEnd();
            item.RemarksAdd = ReadString(reader, "REMARKS_ADD").TrimEnd();
            item.SpecialDetensionFreetimeDays = ReadString(reader, "SPECIAL_DETENSION_FREETIME_DAYS").ToInt();
            item.MarkNo = ReadString(reader, "MARK_NO").TrimEnd();
            item.TempDsReasonCd = ReadString(reader, "TEMP_DS_REASON_CD").TrimEnd();
            item.TempDsFrom = ReadString(reader, "TEMP_DS_FROM").ToInt();
            item.TempDsTo = ReadString(reader, "TEMP_DS_TO").ToInt();
            item.TransportCd = ReadString(reader, "TRANSPORT_CD").TrimEnd();
            item.TransportFrom = ReadString(reader, "TRANSPORT_FROM").ToDate();
            item.TransportTo = ReadString(reader, "TRANSPORT_TO").ToDate();
            item.PlaceOfArrivalCd = ReadString(reader, "PLACE_OF_ARRIVAL_CD").TrimEnd();
            item.PlaceOfArrivalNm = ReadString(reader, "PLACE_OF_ARRIVAL_NM").TrimEnd();
            item.ReturnPlaceCd = ReadString(reader, "RETURN_PLACE_CD").TrimEnd();
            item.OtherLawCd1 = ReadString(reader, "OTHER_LAW_CD_1").TrimEnd();
            item.OtherLawCd2 = ReadString(reader, "OTHER_LAW_CD_2").TrimEnd();
            item.OtherLawCd3 = ReadString(reader, "OTHER_LAW_CD_3").TrimEnd();
            item.OtherLawCd4 = ReadString(reader, "OTHER_LAW_CD_4").TrimEnd();
            item.OtherLawCd5 = ReadString(reader, "OTHER_LAW_CD_5").TrimEnd();
            item.Article = ReadString(reader, "ARTICLE").TrimEnd();
            item.DeleteFlg = ReadString(reader, "DELETE_FLG").ToInt();
            item.LastUpdatedByCd = ReadString(reader, "LAST_UPDATED_BY_CD").TrimEnd();
            item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
        }
        private void ReadStringToDataClass(NpgsqlDataReader reader, MstBooking item)
        {
            item.BookingId = ReadString(reader, "BOOKING_ID").ToInt();
            item.BookingNo = ReadString(reader, "BOOKING_NO").TrimEnd();
            item.PortScheduleId = ReadString(reader, "PORT_SCHEDULE_ID").ToInt();
            item.OperatorCd = ReadString(reader, "OPERATOR_CD").TrimEnd();
            item.OperatorNmJpn = ReadString(reader, "OPERATOR_NM_JPN").TrimEnd();
            item.ShippingCd = ReadString(reader, "SHIPPING_CD").TrimEnd();
            item.ShippingNmJpn = ReadString(reader, "SHIPPING_NM_JPN").TrimEnd();
            item.ShippingNmEng = ReadString(reader, "SHIPPING_NM_ENG").TrimEnd();
            item.ShippingAddr = ReadString(reader, "SHIPPING_ADDR").TrimEnd();
            item.VesselCd = ReadString(reader, "VESSEL_CD").TrimEnd();
            item.VesselNmJpn = ReadString(reader, "VESSEL_NM_JPN").TrimEnd();
            item.VesselNmEng = ReadString(reader, "VESSEL_NM_ENG").TrimEnd();
            item.VoyageNo = ReadString(reader, "VOYAGE_NO").TrimEnd();
            item.BookingType = ReadString(reader, "BOOKING_TYPE").TrimEnd();
            item.ReceiveType = ReadString(reader, "RECEIVE_TYPE").TrimEnd();
            item.DeliveryType = ReadString(reader, "DELIVERY_TYPE").TrimEnd();
            item.Por = ReadString(reader, "POR").TrimEnd();
            item.Pot = ReadString(reader, "POT").TrimEnd();
            item.Pol = ReadString(reader, "POL").TrimEnd();
            item.Pod = ReadString(reader, "POD").TrimEnd();
            item.FinalDestinationCd = ReadString(reader, "FINAL_DESTINATION_CD").TrimEnd();
            item.ConsigneeNm = ReadString(reader, "CONSIGNEE_NM").TrimEnd();
            item.ConsigneeAddr = ReadString(reader, "CONSIGNEE_ADDR").TrimEnd();
            item.CommodityNmEng = ReadString(reader, "COMMODITY_NM_ENG").TrimEnd();
            item.CommodityNmJpn = ReadString(reader, "COMMODITY_NM_JPN").TrimEnd();
            item.DangerImdg1 = ReadString(reader, "DANGER_IMDG1").TrimEnd();
            item.DangerImdg2 = ReadString(reader, "DANGER_IMDG2").TrimEnd();
            item.DangerImdg3 = ReadString(reader, "DANGER_IMDG3").TrimEnd();
            item.DangerImdg4 = ReadString(reader, "DANGER_IMDG4").TrimEnd();
            item.DangerImdg5 = ReadString(reader, "DANGER_IMDG5").TrimEnd();
            item.DangerUn1 = ReadString(reader, "DANGER_UN1").TrimEnd();
            item.DangerUn2 = ReadString(reader, "DANGER_UN2").TrimEnd();
            item.DangerUn3 = ReadString(reader, "DANGER_UN3").TrimEnd();
            item.DangerUn4 = ReadString(reader, "DANGER_UN4").TrimEnd();
            item.DangerUn5 = ReadString(reader, "DANGER_UN5").TrimEnd();
            item.HsCd = ReadString(reader, "HS_CD").TrimEnd();
            item.Quantity = ReadString(reader, "QUANTITY").ToInt();
            item.PackageCd = ReadString(reader, "PACKAGE_CD").TrimEnd();
            item.GrossWeight = ReadString(reader, "GROSS_WEIGHT").ToInt();
            item.GrossWeightUnit = ReadString(reader, "GROSS_WEIGHT_UNIT").TrimEnd();
            item.CargoWeight = ReadString(reader, "CARGO_WEIGHT").ToInt();
            item.CargoWeightUnit = ReadString(reader, "CARGO_WEIGHT_UNIT").TrimEnd();
            item.Measurement = ReadString(reader, "MEASUREMENT").ToInt();
            item.SetTemperature = ReadString(reader, "SET_TEMPERATURE").TrimEnd();
            item.TemperatureUnit = ReadString(reader, "TEMPERATURE_UNIT").TrimEnd();
            item.DeliveryTerm = ReadString(reader, "DELIVERY_TERM").ToDate();
            item.DsServiceCd = ReadString(reader, "DS_SERVICE_CD").TrimEnd();
            item.LdServiceCd = ReadString(reader, "LD_SERVICE_CD").TrimEnd();
            item.ForwarderCd = ReadString(reader, "FORWARDER_CD").TrimEnd();
            item.ForwarderNm = ReadString(reader, "FORWARDER_NM").TrimEnd();
            item.ForwarderAddress = ReadString(reader, "FORWARDER_ADDRESS").TrimEnd();
            item.FreightformCd = ReadString(reader, "FREIGHTFORM_CD").TrimEnd();
            item.CyoOrCyaFlg = ReadString(reader, "CYO_OR_CYA_FLG").ToInt();
            item.OnceLandFlg = ReadString(reader, "ONCE_LAND_FLG").ToInt();
            item.CoastalTransportFlg = ReadString(reader, "COASTAL_TRANSPORT_FLG").ToInt();
            item.SpecialRemarksCd = ReadString(reader, "SPECIAL_REMARKS_CD").TrimEnd();
            item.PermissionInYard = ReadString(reader, "PERMISSION_IN_YARD").TrimEnd();
            item.Remarks = ReadString(reader, "REMARKS").TrimEnd();
            item.RemarksAdd = ReadString(reader, "REMARKS_ADD").TrimEnd();
            item.ReceiptPlaceCd = ReadString(reader, "RECEIPT_PLACE_CD").TrimEnd();
            item.DeleteFlg = ReadString(reader, "DELETE_FLG").ToInt();
            item.LastUpdatedByCd = ReadString(reader, "LAST_UPDATED_BY_CD").TrimEnd();
            item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
        }
        private void ReadStringToDataClass(NpgsqlDataReader reader, MstContainer item)
        {
            item.ContainerInfoId = ReadString(reader, "CONTAINER_INFO_ID").ToInt();
            item.ContainerNo = ReadString(reader, "CONTAINER_NO").TrimEnd();
            item.ContainerSize = ReadString(reader, "CONTAINER_SIZE").TrimEnd();
            item.ContainerType = ReadString(reader, "CONTAINER_TYPE").TrimEnd();
            item.ContainerHeight = ReadString(reader, "CONTAINER_HEIGHT").TrimEnd();
            item.PortScheduleId = ReadString(reader, "PORT_SCHEDULE_ID").ToInt();
            item.BlId = ReadString(reader, "BL_ID").ToInt();
            item.BookingId = ReadString(reader, "BOOKING_ID").ToInt();
            item.ForwardingId = ReadString(reader, "FORWARDING_ID").ToInt();
            item.InspectionId = ReadString(reader, "INSPECTION_ID").ToInt();
            item.ClearanceId = ReadString(reader, "CLEARANCE_ID").ToInt();
            item.FreightformCd = ReadString(reader, "FREIGHTFORM_CD").TrimEnd();
            item.GrossWeight = ReadString(reader, "GROSS_WEIGHT").ToInt();
            item.CargoWeight = ReadString(reader, "CARGO_WEIGHT").ToInt();
            item.Class = ReadString(reader, "CLASS").TrimEnd();
            item.ImpOrExp = ReadString(reader, "IMP_OR_EXP").ToInt();
            item.VoyageNo = ReadString(reader, "VOYAGE_NO").TrimEnd();
            item.RoutesCd = ReadString(reader, "ROUTES_CD").TrimEnd();
            item.Departure = ReadString(reader, "DEPARTURE").TrimEnd();
            item.Pot = ReadString(reader, "POT").TrimEnd();
            item.Pol = ReadString(reader, "POL").TrimEnd();
            item.Pod = ReadString(reader, "POD").TrimEnd();
            item.PlacardNo = ReadString(reader, "PLACARD_NO").ToInt();
            item.OperatorCd = ReadString(reader, "OPERATOR_CD").TrimEnd();
            item.OperatorNmJpn = ReadString(reader, "OPERATOR_NM_JPN").TrimEnd();
            item.ShippingCd = ReadString(reader, "SHIPPING_CD").TrimEnd();
            item.ShippingNmJpn = ReadString(reader, "SHIPPING_NM_JPN").TrimEnd();
            item.VesselCd = ReadString(reader, "VESSEL_CD").TrimEnd();
            item.VesselNmJpn = ReadString(reader, "VESSEL_NM_JPN").TrimEnd();
            item.CarrierJp = ReadString(reader, "CARRIER_JP").TrimEnd();
            item.Movement = ReadString(reader, "MOVEMENT").TrimEnd();
            item.TransportationDestination = ReadString(reader, "TRANSPORTATION_DESTINATION").TrimEnd();
            item.YardLocation = ReadString(reader, "YARD_LOCATION").TrimEnd();
            item.ReturnPlaceCd = ReadString(reader, "RETURN_PLACE_CD").TrimEnd();
            item.ReturnPreplace = ReadString(reader, "RETURN_PREPLACE").TrimEnd();
            item.FinalDestinationCd = ReadString(reader, "FINAL_DESTINATION_CD").TrimEnd();
            item.DestNm = ReadString(reader, "DEST_NM").TrimEnd();
            item.MovementPlaceCd = ReadString(reader, "MOVEMENT_PLACE_CD").TrimEnd();
            item.LdCy = ReadString(reader, "LD_CY").TrimEnd();
            item.BerthCd = ReadString(reader, "BERTH_CD").TrimEnd();
            item.ManagementFlg = ReadString(reader, "MANAGEMENT_FLG").ToInt();
            item.PackageCd = ReadString(reader, "PACKAGE_CD").TrimEnd();
            item.PackageNm = ReadString(reader, "PACKAGE_NM").TrimEnd();
            item.OverWideLeft = ReadString(reader, "OVER_WIDE_LEFT").ToInt();
            item.OverWideRight = ReadString(reader, "OVER_WIDE_RIGHT").ToInt();
            item.OverLengthFront = ReadString(reader, "OVER_LENGTH_FRONT").ToInt();
            item.OverLengthAfter = ReadString(reader, "OVER_LENGTH_AFTER").ToInt();
            item.OverTop = ReadString(reader, "OVER_TOP").ToInt();
            item.OverSizeFlg = ReadString(reader, "OVER_SIZE_FLG").ToInt();
            item.RefFlg = ReadString(reader, "REF_FLG").ToInt();
            item.SetReeferTemp = ReadString(reader, "SET_REEFER_TEMP").TrimEnd();
            item.SetReeferUnit = ReadString(reader, "SET_REEFER_UNIT").ToInt();
            item.CurrentReeferTemp = ReadString(reader, "CURRENT_REEFER_TEMP").TrimEnd();
            item.CurrentReeferUnit = ReadString(reader, "CURRENT_REEFER_UNIT").ToInt();
            item.PowerPlug = ReadString(reader, "POWER_PLUG").ToInt();
            item.PackunitId = ReadString(reader, "PACKUNIT_ID").ToInt();
            item.SpVanFlg = ReadString(reader, "SP_VAN_FLG").ToInt();
            item.AsDryFlg = ReadString(reader, "AS_DRY_FLG").ToInt();
            item.IsSoc = ReadString(reader, "IS_SOC").TrimEnd().ToLower() == "true";
            item.IdnotifyNo = ReadString(reader, "IDNOTIFY_NO").TrimEnd();
            item.FtdFlg = ReadString(reader, "FTD_FLG").ToInt();
            item.FtdSeal = ReadString(reader, "FTD_SEAL").TrimEnd();
            item.PtiDate = ReadString(reader, "PTI_DATE").ToDate();
            item.PlugRmk = ReadString(reader, "PLUG_RMK").TrimEnd();
            item.PlugTime = ReadString(reader, "PLUG_TIME").ToDate();
            item.LclFcl = ReadString(reader, "LCL_FCL").TrimEnd();
            item.Remarks = ReadString(reader, "REMARKS").TrimEnd();
            item.Pti = ReadString(reader, "PTI").TrimEnd();
            item.GateRemark = ReadString(reader, "GATE_REMARK").TrimEnd();
            item.ContainerRemark = ReadString(reader, "CONTAINER_REMARK").TrimEnd();
            item.ChartFlg = ReadString(reader, "CHART_FLG").ToInt();
            item.ChartTakeoff = ReadString(reader, "CHART_TAKEOFF").ToInt();
            item.VentilatorOpeningDiv = ReadString(reader, "VENTILATOR_OPENING_DIV").TrimEnd();
            item.VentOpenRate = ReadString(reader, "VENT_OPEN_RATE").ToInt();
            item.AmountOfVentilation = ReadString(reader, "AMOUNT_OF_VENTILATION").TrimEnd();
            item.RankCd = ReadString(reader, "RANK_CD").TrimEnd();
            item.SpecialRemarksCd = ReadString(reader, "SPECIAL_REMARKS_CD").TrimEnd();
            item.Precool = ReadString(reader, "PRECOOL").ToInt();
            item.VanFlg = ReadString(reader, "VAN_FLG").ToInt();
            item.HsCd = ReadString(reader, "HS_CD").TrimEnd();
            item.BlDivision = ReadString(reader, "BL_DIVISION").ToInt();
            item.DangerFlg = ReadString(reader, "DANGER_FLG").ToInt();
            item.DangerImdg1 = ReadString(reader, "DANGER_IMDG1").TrimEnd();
            item.DangerImdg2 = ReadString(reader, "DANGER_IMDG2").TrimEnd();
            item.DangerImdg3 = ReadString(reader, "DANGER_IMDG3").TrimEnd();
            item.DangerImdg4 = ReadString(reader, "DANGER_IMDG4").TrimEnd();
            item.DangerImdg5 = ReadString(reader, "DANGER_IMDG5").TrimEnd();
            item.DangerUn1 = ReadString(reader, "DANGER_UN1").TrimEnd();
            item.DangerUn2 = ReadString(reader, "DANGER_UN2").TrimEnd();
            item.DangerUn3 = ReadString(reader, "DANGER_UN3").TrimEnd();
            item.DangerUn4 = ReadString(reader, "DANGER_UN4").TrimEnd();
            item.DangerUn5 = ReadString(reader, "DANGER_UN5").TrimEnd();
            item.SealModifyFlg = ReadString(reader, "SEAL_MODIFY_FLG").ToInt();
            item.Seal1 = ReadString(reader, "SEAL1").TrimEnd();
            item.Seal2 = ReadString(reader, "SEAL2").TrimEnd();
            item.Seal3 = ReadString(reader, "SEAL3").TrimEnd();
            item.Seal4 = ReadString(reader, "SEAL4").TrimEnd();
            item.Seal5 = ReadString(reader, "SEAL5").TrimEnd();
            item.Seal6 = ReadString(reader, "SEAL6").TrimEnd();
            item.Reseal1 = ReadString(reader, "RESEAL1").TrimEnd();
            item.Reseal2 = ReadString(reader, "RESEAL2").TrimEnd();
            item.Reseal3 = ReadString(reader, "RESEAL3").TrimEnd();
            item.Reseal4 = ReadString(reader, "RESEAL4").TrimEnd();
            item.Reseal5 = ReadString(reader, "RESEAL5").TrimEnd();
            item.Reseal6 = ReadString(reader, "RESEAL6").TrimEnd();
            item.ResealReason1 = ReadString(reader, "RESEAL_REASON1").TrimEnd();
            item.ResealReason2 = ReadString(reader, "RESEAL_REASON2").TrimEnd();
            item.ResealReason3 = ReadString(reader, "RESEAL_REASON3").TrimEnd();
            item.ResealReason4 = ReadString(reader, "RESEAL_REASON4").TrimEnd();
            item.ResealReason5 = ReadString(reader, "RESEAL_REASON5").TrimEnd();
            item.ResealReason6 = ReadString(reader, "RESEAL_REASON6").TrimEnd();
            item.HandOverSealNo1 = ReadString(reader, "HAND_OVER_SEAL_NO1").TrimEnd();
            item.HandOverSealNo2 = ReadString(reader, "HAND_OVER_SEAL_NO2").TrimEnd();
            item.HandOverSealNo3 = ReadString(reader, "HAND_OVER_SEAL_NO3").TrimEnd();
            item.AdministratorChange = ReadString(reader, "ADMINISTRATOR_CHANGE").ToInt();
            item.ReexportPermissionDate = ReadString(reader, "REEXPORT_PERMISSION_DATE").ToDate();
            item.ReexportPermissionNo = ReadString(reader, "REEXPORT_PERMISSION_NO").TrimEnd();
            item.ReexportPermissionOperatorCd = ReadString(reader, "REEXPORT_PERMISSION_OPERATOR_CD").TrimEnd();
            item.FactsOfDomesticTransportExists = ReadString(reader, "FACTS_OF_DOMESTIC_TRANSPORT_EXISTS").TrimEnd().ToLower() == "true";
            item.InventoryStatus = ReadString(reader, "INVENTORY_STATUS").TrimEnd();
            item.PickupPlaceCd = ReadString(reader, "PICKUP_PLACE_CD").TrimEnd();
            item.PreEmplacementDate = ReadString(reader, "PRE_EMPLACEMENT_DATE").ToDate();
            item.ListNo = ReadString(reader, "LIST_NO").TrimEnd();
            item.DeleteFlg = ReadString(reader, "DELETE_FLG").ToInt();
            item.LastUpdatedByCd = ReadString(reader, "LAST_UPDATED_BY_CD").TrimEnd();
            item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
            item.Delivery = ReadString(reader, "DELIVERY").TrimEnd();
        }

        private void ReadStringToDataClass(NpgsqlDataReader reader, MstNacc item)
        {
            item.NaccsId = ReadString(reader, "NACCS_ID").ToInt();
            item.NaccsType = ReadString(reader, "NACCS_TYPE").ToInt();
            item.NaccsFolder = ReadString(reader, "NACCS_FOLDER").TrimEnd();
            item.NaccsSendFile = ReadString(reader, "NACCS_SEND_FILE").TrimEnd();
            item.NaccsReceiveFile = ReadString(reader, "NACCS_RECEIVE_FILE").TrimEnd();
            item.NaccsErrorCd = ReadString(reader, "NACCS_ERROR_CD").TrimEnd();
            item.Message = ReadString(reader, "MESSAGE").TrimEnd();
            item.SendrequestFlag = ReadString(reader, "SENDREQUEST_FLAG").ToInt();
            item.PortScheduleId = ReadString(reader, "PORT_SCHEDULE_ID").ToInt();
            item.ContainerInfoId = ReadString(reader, "CONTAINER_INFO_ID").ToInt();
            item.ContainerNo = ReadString(reader, "CONTAINER_NO").TrimEnd();
            item.BlId = ReadString(reader, "BL_ID").ToInt();
            item.BlNo = ReadString(reader, "BL_NO").TrimEnd();
            item.BookingId = ReadString(reader, "BOOKING_ID").ToInt();
            item.BookingNo = ReadString(reader, "BL_NO").TrimEnd();
            item.ShippingCd = ReadString(reader, "SHIPPING_CD").TrimEnd();
            item.WorkScheduleId = ReadString(reader, "WORK_SCHEDULE_ID").ToInt();
            item.ProcessTime = ReadString(reader, "PROCESS_TIME").ToDate();
            item.SendErrorFlag = ReadString(reader, "SENDERROR_FLAG").ToInt();
            item.DeleteFlg = ReadString(reader, "DELETE_FLG").ToInt();
            item.LastUpdatedByCd = ReadString(reader, "LAST_UPDATED_BY_CD").TrimEnd();
            item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
        }
        private void ReadStringToDataClass(NpgsqlDataReader reader, MstPortschedule item)
        {
            item.PortScheduleId = ReadString(reader, "PORT_SCHEDULE_ID").ToInt();
            item.ShippingCd = ReadString(reader, "SHIPPING_CD").TrimEnd();
            item.VesselCd = ReadString(reader, "VESSEL_CD").TrimEnd();
            item.CallSign = ReadString(reader, "CALL_SIGN").TrimEnd();
            item.ImpVoyageNo = ReadString(reader, "IMP_VOYAGE_NO").TrimEnd();
            item.OperatorImpVoyageNo = ReadString(reader, "OPERATOR_IMP_VOYAGE_NO").TrimEnd();
            item.BackColorImp = ReadString(reader, "BACK_COLOR_IMP").TrimEnd();
            item.TextColorImp = ReadString(reader, "TEXT_COLOR_IMP").TrimEnd();
            item.ExpVoyageNo = ReadString(reader, "EXP_VOYAGE_NO").TrimEnd();
            item.OperatorExpVoyageNo = ReadString(reader, "OPERATOR_EXP_VOYAGE_NO").TrimEnd();
            item.BackColorExp = ReadString(reader, "BACK_COLOR_EXP").TrimEnd();
            item.TextColorExp = ReadString(reader, "TEXT_COLOR_EXP").TrimEnd();
            item.OperatorCd = ReadString(reader, "OPERATOR_CD").TrimEnd();
            item.PortOfCallCd = ReadString(reader, "PORT_OF_CALL_CD").TrimEnd();
            item.RoutesCd = ReadString(reader, "ROUTES_CD").TrimEnd();
            item.PriorPortCd = ReadString(reader, "PRIOR_PORT_CD").TrimEnd();
            item.NextPortCd = ReadString(reader, "NEXT_PORT_CD").TrimEnd();
            item.InnerFlg = ReadString(reader, "INNER_FLG").ToInt();
            item.IsOffDock = ReadString(reader, "IS_OFF_DOCK").TrimEnd().ToLower() == "true";
            item.MasterCooperationPortScheduleId = ReadString(reader, "MASTER_COOPERATION_PORT_SCHEDULE_ID").ToInt();
            item.YardBlockId = ReadString(reader, "YARD_BLOCK_ID").TrimEnd();
            item.BerthCd = ReadString(reader, "BERTH_CD").TrimEnd();
            item.BitNo = ReadString(reader, "BIT_NO").ToInt();
            item.Eta = ReadString(reader, "ETA").ToDate();
            item.Etb = ReadString(reader, "ETB").ToDate();
            item.WorkStartDt = ReadString(reader, "WORK_START_DT").ToDate();
            item.WorkEndDt = ReadString(reader, "WORK_END_DT").ToDate();
            item.Etd = ReadString(reader, "ETD").ToDate();
            item.BerthingDirection = ReadString(reader, "BERTHING_DIRECTION").ToInt();
            item.StartBit = ReadString(reader, "START_BIT").ToInt();
            item.EndBit = ReadString(reader, "END_BIT").ToInt();
            item.Gc1 = ReadString(reader, "GC1").TrimEnd();
            item.Gc2 = ReadString(reader, "GC2").TrimEnd();
            item.Gc3 = ReadString(reader, "GC3").TrimEnd();
            item.CyCutDate = ReadString(reader, "CY_CUT_DATE").ToDate();
            item.CyOpenDate = ReadString(reader, "CY_OPEN_DATE").ToDate();
            item.WorkFinishDate = ReadString(reader, "WORK_FINISH_DATE").ToDate();
            item.PodBranchNo = ReadString(reader, "POD_BRANCH_NO").TrimEnd();
            item.PodBranchNm = ReadString(reader, "POD_BRANCH_NM").TrimEnd();
            item.Remarks = ReadString(reader, "REMARKS").TrimEnd();
            item.NaccsProcessFlg = ReadString(reader, "NACCS_PROCESS_FLG").ToInt();
            item.FinishedFlg = ReadString(reader, "FINISHED_FLG").ToInt();
            item.DeleteFlg = ReadString(reader, "DELETE_FLG").ToInt();
            item.LastUpdatedByCd = ReadString(reader, "LAST_UPDATED_BY_CD").TrimEnd();
            item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
        }
        private void ReadStringToDataClass(NpgsqlDataReader reader, YotWorkResult item)
        {
            item.OrderId = ReadString(reader, "ORDER_ID").ToInt();
            item.WorkScheduleId = ReadString(reader, "WORK_SCHEDULE_ID").ToInt();
            item.ContainerNo = ReadString(reader, "CONTAINER_NO").TrimEnd();
            item.ContainerInfoId = ReadString(reader, "CONTAINER_INFO_ID").ToInt();
            item.ContainerSize = ReadString(reader, "CONTAINER_SIZE").TrimEnd();
            item.ContainerType = ReadString(reader, "CONTAINER_TYPE").TrimEnd();
            item.ContainerHeight = ReadString(reader, "CONTAINER_HEIGHT").TrimEnd();
            item.GrossWeight = (decimal)ReadString(reader, "GROSS_WEIGHT").ToDbl();
            item.FreightformCd = ReadString(reader, "FREIGHTFORM_CD").TrimEnd();
            item.WorkStartDt = ReadString(reader, "WORK_START_DT").ToDate();
            item.WorkEndDt = ReadString(reader, "WORK_END_DT").ToDate();
            item.RequestingAgencyCd = ReadString(reader, "REQUESTING_AGENCY_CD").TrimEnd();
            item.OperationCd = ReadString(reader, "OPERATION_CD").TrimEnd();
            item.WorkPriority = ReadString(reader, "WORK_PRIORITY").TrimEnd();
            item.LocationFrom = ReadString(reader, "LOCATION_FROM").TrimEnd();
            item.LocationTo = ReadString(reader, "LOCATION_TO").TrimEnd();
            item.ChassisAllocateCd = ReadString(reader, "CHASSIS_ALLOCATE_CD").TrimEnd();
            item.BerthCd = ReadString(reader, "BERTH_CD").TrimEnd();
            item.OperatorCd = ReadString(reader, "OPERATOR_CD").TrimEnd();
            item.SpecialRemarksCd = ReadString(reader, "SPECIAL_REMARKS_CD").TrimEnd();
            item.PlacardNo = ReadString(reader, "PLACARD_NO").ToInt();
            item.VesselCd = ReadString(reader, "VESSEL_CD").TrimEnd();
            item.BookingNo = ReadString(reader, "BOOKING_NO").TrimEnd();
            item.BlNo = ReadString(reader, "BL_NO").TrimEnd();
            item.Pod = ReadString(reader, "POD").TrimEnd();
            item.DsVoyageNo = ReadString(reader, "DS_VOYAGE_NO").TrimEnd();
            item.LdVoyageNo = ReadString(reader, "LD_VOYAGE_NO").TrimEnd();
            item.VehicleIdFrom = ReadString(reader, "VEHICLE_ID_FROM").TrimEnd();
            item.VehicleIdTo = ReadString(reader, "VEHICLE_ID_TO").TrimEnd();
            item.SetReeferTemp = ReadString(reader, "SET_REEFER_TEMP").TrimEnd();
            item.PowersupplyFromSw = ReadString(reader, "POWERSUPPLY_FROM_SW").ToInt();
            item.PowersupplyToSw = ReadString(reader, "POWERSUPPLY_TO_SW").ToInt();
            item.OvertimeSw = ReadString(reader, "OVERTIME_SW").ToInt();
            item.WashInFlg = ReadString(reader, "WASH_IN_FLG").ToInt();
            item.InspectionId = ReadString(reader, "INSPECTION_ID").ToInt();
            item.FfContainreNo = ReadString(reader, "FF_CONTAINRE_NO").TrimEnd();
            item.RepairFlg = ReadString(reader, "REPAIR_FLG").ToInt();
            item.WorkStateCd = ReadString(reader, "WORK_STATE_CD").TrimEnd();
            item.CargohandringIssueClass = ReadString(reader, "CARGOHANDRING_ISSUE_CLASS").TrimEnd();
            item.WorkIssuedDt = ReadString(reader, "WORK_ISSUED_DT").ToDate();
            item.EirNo = ReadString(reader, "EIR_NO").TrimEnd();
            item.Remarks = ReadString(reader, "REMARKS").TrimEnd();
            item.ForwardingNo = ReadString(reader, "FORWARDING_NO").TrimEnd();
            item.IsRequestingSendingEdifact = ReadString(reader, "IS_REQUESTING_SENDING_EDIFACT").TrimEnd().ToLower() == "true";
            item.SentEdifactAt = ReadString(reader, "SENT_EDIFACT_AT").ToDate();
            item.DeleteFlg = ReadString(reader, "DELETE_FLG").ToInt();
            item.LastUpdatedByCd = ReadString(reader, "LAST_UPDATED_BY_CD").TrimEnd();
            item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
            item.TerminalCd = ReadString(reader, "TERMINAL_CD").TrimEnd();
            item.InventoryStatusFrom = ReadString(reader, "INVENTORY_STATUS_FROM").TrimEnd();
            item.InventoryStatusTo = ReadString(reader, "INVENTORY_STATUS_TO").TrimEnd();
            item.DamageSoundDiv = ReadString(reader, "DAMAGE_SOUND_DIV").TrimEnd();
            item.PreviousTerminalCd = ReadString(reader, "PREVIOUS_TERMINAL_CD").TrimEnd();
            item.NextTerminalCd = ReadString(reader, "NEXT_TERMINAL_CD").TrimEnd();

        }
        #endregion

        private string GetVesselCdByCallSign(string callSign, MstNacc mstNacc)
        {
            var ret = "";
            using (var cmd = new NpgsqlCommand())
            {
                var sb = new StringBuilder();
                sb.Append($"select * from {Utility.ToStrSqlTable("MSM_VESSELS")} ");
                sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                sb.Append($"and {Utility.ToStrSqlColumn("CALL_SIGN")} = {callSign.ToSqlStr()} ");
                _strSql = sb.ToString();

                cmd.Connection = _conn;
                cmd.CommandText = _strSql;

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        mstNacc.Message = string.Format(ErrMsg.NotExistCallSign, callSign);
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistCallSign;
                        return ret;
                    }
                    ret = reader["VESSEL_CD"].ToString();
                }
            }
            return ret;
        }

        private string GetShippingCdByScac(string scac, MstNacc mstNacc)
        {
            var ret = "";
            using (var cmd = new NpgsqlCommand())
            {
                var sb = new StringBuilder();
                sb.Append($"select * from {Utility.ToStrSqlTable("MSM_SHIPPING_LINES")} ");
                sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                sb.Append($"and {Utility.ToStrSqlColumn("NACCS_CD")} = {scac.ToSqlStr()} ");
                _strSql = sb.ToString();

                cmd.Connection = _conn;
                cmd.CommandText = _strSql;

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        mstNacc.Message = string.Format(ErrMsg.NotExistScac, scac);
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistScac;
                        return ret;
                    }
                    ret = reader["SHIPPING_CD"].ToString();
                }
            }
            return ret;
        }

        private string GetDefaultReturnPlaceCodeByScac(string scac, MstNacc mstNacc)
        {
            var ret = "";
            using (var cmd = new NpgsqlCommand())
            {
                var sb = new StringBuilder();
                sb.Append($"select * from {Utility.ToStrSqlTable("MSM_SHIPPING_LINES")} ");
                sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                sb.Append($"and {Utility.ToStrSqlColumn("NACCS_CD")} = {scac.ToSqlStr()} ");
                _strSql = sb.ToString();

                cmd.Connection = _conn;
                cmd.CommandText = _strSql;

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        mstNacc.Message = string.Format(ErrMsg.NotExistScac, scac);
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistScac;
                        return ret;
                    }
                    ret = reader["DEFAULT_RETURN_PLACE_CD"].ToString();
                }
            }
            return ret;
        }

        private MstContainer GetSzTyCdByIsoCd(string isoSzTyCd, MstNacc mstNacc)
        {
            var ret = new MstContainer();
            using (var cmd = new NpgsqlCommand())
            {
                var sb = new StringBuilder();
                sb.Append($"select * from {Utility.ToStrSqlTable("MSM_COMMON_CHANGES")} ");
                sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                sb.Append($"and {Utility.ToStrSqlColumn("COMMON_DIV")} ='ST' ");
                sb.Append($"and {Utility.ToStrSqlColumn("COMMON_CD")} = {isoSzTyCd.ToSqlStr()} ");
                _strSql = sb.ToString();

                cmd.Connection = _conn;
                cmd.CommandText = _strSql;

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        mstNacc.Message = string.Format(ErrMsg.NotExistIsoCode, isoSzTyCd);
                        mstNacc.NaccsErrorCd = ErrMsg.ErrNo_NotExistIsoCode;
                        return ret;
                    }
                    ret.ContainerSize = reader["VALUE1"].ToString();
                    ret.ContainerType = reader["VALUE2"].ToString();
                    ret.ContainerHeight = reader["VALUE3"].ToString();
                }
            }
            return ret;
        }

        private bool RegistBookingReserve(ImbExbSnd data, MstNacc mstNacc, MstBooking book)
        {
            var ret = false;
            var sql = "";
            try
            {
                var cntrCnt = 0;
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select ");
                    //sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")}, ");
                    //sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")}, ");
                    //sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")}, ");
                    sb.Append($"COUNT('x') cnt ");
                    sb.Append($"from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_ID")} = {book.BookingId} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_SIZE")} = {data.ContainerSize.ToSqlStr()} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_TYPE")} = {data.ContainerType.ToSqlStr()} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_HEIGHT")} = {data.ContainerHeight.ToSqlStr()} ");
                    //sb.Append($"group by ");
                    //sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")}, ");
                    //sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")}, ");
                    //sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        cntrCnt = ReadString(reader, "cnt").ToInt();
                    }
                }

                var needCnt = data.ExportRreserveCount.ToInt() - cntrCnt;
                if (needCnt <= 0) return true;

                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = _conn;

                    var sb1 = new StringBuilder();
                    var sb2 = new StringBuilder();
                    sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                    sb2.Append($"{data.ContainerSize.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                    sb2.Append($"{data.ContainerType.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                    sb2.Append($"{data.ContainerHeight.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                    sb2.Append($"{book.FreightformCd.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                    sb2.Append($"{book.PortScheduleId},");
                    sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")},");
                    sb2.Append($"{book.BookingId},");
                    sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                    sb2.Append($"2,");
                    sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                    sb2.Append($"'{Operator}',");
                    sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                    sb2.Append($"{book.VesselCd.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                    sb2.Append($"{book.VoyageNo.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                    sb2.Append($"{book.ShippingCd.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")},");
                    sb2.Append($"'EXRV',");
                    sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                    sb2.Append($"{book.Pod.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("POL")},");
                    sb2.Append($"{book.Pol.ToSqlStr()},");
                    sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                    sb2.Append($"0,");
                    sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                    sb2.Append($"'{UpdateUser}',");
                    sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                    sb2.Append($"{Sysdate}");

                    sql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                    cmd.CommandText = sql;

                    for (var i = 0; i < needCnt; i++)
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            return ret;
        }

        private bool InsertOrUpdateBl(MstNacc mstNacc, MstBl data)
        {
            var ret = false;
            var sql = "";
            try
            {
                if (data.BlId > 0)
                { //既存データあり
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;
                        var sb = new StringBuilder();
                        sb.Append($"update {Utility.ToStrSqlTable("MST_BL")} set ");
                        sb.Append($"{Utility.ToStrSqlColumn("POR")}={data.Por.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("POL")}={data.Pol.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("POD")}={data.Pod.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("FINAL_DESTINATION_CD")}={data.FinalDestinationCd.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("CONSIGNEE_NM")}={data.ConsigneeNm.ToSqlStr()},");
                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='{UpdateUser}',");
                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}='{Sysdate}' ");
                        sb.Append($"where {Utility.ToStrSqlColumn("BL_ID")} = {data.BlId} ");

                        sql = sb.ToString();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                { //既存データ無し
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = _conn;

                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();
                        sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                        sb2.Append($"{data.BlNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                        sb2.Append($"{data.PortScheduleId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                        sb2.Append($"'{Operator}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                        sb2.Append($"{data.VesselCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                        sb2.Append($"{data.VoyageNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                        sb2.Append($"{data.ShippingCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("POR")},");
                        sb2.Append($"{data.Por.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("POL")},");
                        sb2.Append($"{data.Pol.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                        sb2.Append($"{data.Pod.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("FINAL_DESTINATION_CD")},");
                        sb2.Append($"{data.FinalDestinationCd.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'{UpdateUser}',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"{Sysdate}");

                        sql = $"insert into {Utility.ToStrSqlTable("MST_BL")} ({sb1.ToString()}) values ({sb2.ToString()})";
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }

                    //データ再取得
                    GetBl(mstNacc, data, data.PortScheduleId ?? 0, data.BlNo);
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            return ret;
        }

        private bool GetBl(MstNacc mstNacc, MstBl item, int portScheduleId, string blNo)
        {
            var ret = false;
            var sql = "";

            try
            {
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_BL")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} ");
                    sb.Append($"and {Utility.ToStrSqlColumn("BL_NO")} = {blNo.ToSqlStr()} ");
                    sql = sb.ToString();

                    cmd.Connection = _conn;
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            //B/Lが登録されていない
                            return false;
                        }
                        ReadStringToDataClass(reader, item);
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _log.Error(sql);
            }
            return ret;
        }

        #region ▼ ログ出力用
        public System.Diagnostics.Stopwatch _watch = new System.Diagnostics.Stopwatch();
        public void OutPreTestLog(string sqlNo, string sql, string funcName)
        {
            _log.Debug("----------ContainerImageRecord：SQL NO." + sqlNo + "：Start----------");
            _log.Debug("SQL       ：" + sql);
            _log.Debug("メソッド名：" + funcName);
            _log.Debug("------------------------------");
            _watch.Start();
        }

        public void OutTestLog(string sqlNo, string funcName)
        {
            _watch.Stop();
            _log.Debug("----------ContainerImageRecord：SQL NO." + sqlNo + " : End----------");
            _log.Debug("処理時間  ：" + _watch.Elapsed.ToString());
            _log.Debug("メソッド名：" + funcName);
            _log.Debug("------------------------------");
            _watch.Reset();
        }
        #endregion

        #region ▼ DB操作用

        #endregion

        #endregion
    }
}
