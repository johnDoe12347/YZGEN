using System.Data;
using System.Data.OleDb;
using System.Text;
using Npgsql;

namespace ExInvDataConvertTool
{
    public partial class Form1 : Form
    {

        private string _strSql = "";
        private List<MsmShippingLine> _shippingList = new List<MsmShippingLine>();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Utility.WriteLog($"データ取り込み開始");
                label1.Text = "実行中";
                this.Refresh();

                ConvertDb();
                label1.Text = "完了";
                Utility.WriteLog($"データ取り込み終了");

                //MSM_OPERATORに「ROKKO」追加
                //MsWebUsersのAspNetUserClaimsの ClaimType = 'OperatorCode' で一致するClaimValueを「ROKKO」に変更
            }
            catch (Exception ex)
            {
                label1.Text = "エラー終了";
                Utility.WriteErrLog(ex, _strSql);
                MessageBox.Show(ex.Message + Environment.NewLine + ex.StackTrace);
            }
        }


        private void ConvertDb()
        {
            string ConnectionString = GetConnectionString();

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                label1.Text = "実行中... (全データ削除)";
                this.Refresh();
                AllDeleteDb(conn, 1);

                //船社マスタの取り込み処理は不要になったためコメントする
                //if (chkShippingLine.Checked)
                //{
                //    label1.Text = "実行中... (船社マスタ)";
                //    this.Refresh();
                //    ImportMsmShippingLines(conn);
                //}
                if (!GetShippingLines(conn, _shippingList))
                {
                    _shippingList.Clear();
                }
                if (chkVessel.Checked)
                {
                    label1.Text = "実行中... (本船マスタ)";
                    this.Refresh();
                    ImportMsmVessels(conn);
                }
                if (chkImpExpInfo.Checked)
                {
                    label1.Text = "実行中... (入港予定)";
                    Utility.WriteLog(label1.Text);
                    this.Refresh();
                    ImportMstPortschedule(conn, "Rokko.accdb");
                    //label1.Text = "実行中... (入港予定 他社分)";
                    //this.Refresh();
                    //ImportMstPortschedule(conn, "OtherRokko_20231027.accdb");
                    label1.Text = "実行中... (Booking情報)";
                    Utility.WriteLog(label1.Text);
                    this.Refresh();
                    ImportMstBooking(conn);
                    label1.Text = "実行中... (Bookingコンテナ情報)";
                    Utility.WriteLog(label1.Text);
                    this.Refresh();
                    ImportBookingContainer(conn);
                    label1.Text = "実行中... (B/L情報)";
                    Utility.WriteLog(label1.Text);
                    this.Refresh();
                    ImportMstBl(conn);
                    label1.Text = "実行中... (B/Lコンテナ情報)";
                    Utility.WriteLog(label1.Text);
                    this.Refresh();
                    ImportBlContainer(conn);
                    //label1.Text = "実行中... (コンテナマスタ情報)";
                    //Utility.WriteLog(label1.Text);
                    //this.Refresh();
                    //ImportMsmContainer(conn);
                }
                if (chkWorkResult.Checked)
                {
                    label1.Text = "実行中... (作業予定)";
                    Utility.WriteLog(label1.Text);
                    this.Refresh();
                    ImportYotWorkSchedule(conn, "Rokko.accdb");
                    //label1.Text = "実行中... (作業予定 他社分)";
                    //this.Refresh();
                    //ImportYotWorkSchedule(conn, "OtherRokko_20231027.accdb");
                    label1.Text = "実行中... (作業実績予定)";
                    Utility.WriteLog(label1.Text);
                    this.Refresh();
                    ImportYotWorkResult(conn);
                }
                if (chkYardStock.Checked)
                {
                    label1.Text = "実行中... (在庫情報)";
                    Utility.WriteLog(label1.Text);
                    this.Refresh();
                    ImportYotYard(conn, "Rokko.accdb");
                    //label1.Text = "実行中... (在庫情報 他社分)";
                    //this.Refresh();
                    //ImportYotYard(conn, "OtherRokko_20231027.accdb");
                }
                if (chkImpExpInfo.Checked)
                {
                    label1.Text = "実行中... (Booking情報)";
                    Utility.WriteLog(label1.Text);
                    this.Refresh();
                    ImportMstBookingReserve(conn);
                    label1.Text = "実行中... (コンテナマスタ情報)";
                    Utility.WriteLog(label1.Text);
                    this.Refresh();
                    ImportMsmContainer(conn);
                }

                conn.Close();
            }
        }

        private void DeleteDb()
        {
            string ConnectionString = GetConnectionString();

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                label1.Text = "実行中... (全データ削除)";
                this.Refresh();
                AllDeleteDb(conn);

                conn.Close();
            }
        }

        private string GetConnectionString()
        {
            string ConnectionString;
            if (radioButton3.Checked)
            {
                //本番環境
                ConnectionString =
                    "Server=exc-rds.cluster-cjxve6drftv0.ap-northeast-1.rds.amazonaws.com;"
                    + "Port=5432;"
                    + "Database=ExINV;"
                    + "User ID=postgres;"
                    + "Password=YG!r5sdeDh-B;";
            }
            else if (radioButton2.Checked)
            {
                //テスト環境
                ConnectionString =
                    "Server=dev-excer.cluster-cp5a2hnrckog.ap-northeast-1.rds.amazonaws.com;"
                    + "Port=5432;"
                    + "Database=ExINV;"
                    + "User ID=postgres;"
                    + "Password=postgres;";
            }
            else if (radioButton4.Checked)
            {
                //社内検証環境
                ConnectionString =
                    "Server=192.168.11.44;"
                    + "Port=5432;"
                    + "Database=ExINV;"
                    + "User ID=postgres;"
                    + "Password=password;";
            }
            else
            {
                //ローカル環境
                ConnectionString =
                    "Server=localhost;"
                    + "Port=5432;"
                    + "Database=ExINV;"
                    + "User ID=postgres;"
                    + "Password=postgres;";
            }
            return ConnectionString;
        }
        private void AllDeleteDb(NpgsqlConnection conn, int mode = 0)
        {
            using (var cmd = new NpgsqlCommand())
            {
                cmd.Connection = conn;
                if (chkYardStock.Checked)
                {
                    AllDeleteDbTable(cmd, "YOT_YARD");
                }
                if (chkWorkResult.Checked)
                {
                    AllDeleteDbTable(cmd, "YOT_WORK_SCHEDULE");
                    AllDeleteDbTable(cmd, "YOT_WORK_RESULT");
                    AllDeleteDbTable(cmd, "YOT_PLACARD");
                    AllDeleteDbTable(cmd, "YOT_EIR");
                }
                if (chkImpExpInfo.Checked)
                {
                    AllDeleteDbTable(cmd, "MST_SHIPPING_CHANGE_CNTR");
                    AllDeleteDbTable(cmd, "MST_SHIPPING_CHANGE");
                    AllDeleteDbTable(cmd, "MST_NACCS");
                    AllDeleteDbTable(cmd, "MST_PERMISSION");
                    AllDeleteDbTable(cmd, "MST_INSPECTION");
                    AllDeleteDbTable(cmd, "MST_FORWARDING");
                    AllDeleteDbTable(cmd, "MST_DAMAGE");
                    AllDeleteDbTable(cmd, "MST_CONTAINER");
                    AllDeleteDbTable(cmd, "MSM_CONTAINERS");
                    AllDeleteDbTable(cmd, "MST_BL");
                    AllDeleteDbTable(cmd, "MST_BOOKING");
                    AllDeleteDbTable(cmd, "MST_PORTSCHEDULE");
                }
                if (chkVessel.Checked && mode == 0)
                {
                    AllDeleteDbTable(cmd, "MSM_VESSELS");
                }
                if (chkShippingLine.Checked && mode == 0)
                {
                    AllDeleteDbTable(cmd, "MSM_SHIPPING_LINE_GROUPS");
                    AllDeleteDbTable(cmd, "MSM_SHIPPING_LINES");
                }
            }
        }

        private void AllDeleteDbTable(NpgsqlCommand cmd, string tableNm)
        {
            //_strSql = $"delete from public.\"{tableNm}\"";
            _strSql = $"truncate table public.\"MstBlMstContainer\", public.\"{tableNm}\" restart identity";
            cmd.CommandText = _strSql;
            cmd.ExecuteNonQuery();
        }

        private void ImportMsmShippingLines(NpgsqlConnection conn)
        {
            var dispLabel = label1.Text;
            //var ShippingLines = new List<string>();

            //var fileNm = "Inventory.mdb";
            //var fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            //string filePath = Path.Combine(fileDir, fileNm);
            //if (!File.Exists(filePath))
            //{
            //    MessageBox.Show($"{filePath}''は存在しません。");
            //    return;
            //}

            //string ConnectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            //using (var mdbConn = new OleDbConnection(ConnectionString))
            //{
            //    mdbConn.Open();
            //    using (var mdbCmd = new OleDbCommand())
            //    {
            //        mdbCmd.Connection = mdbConn;

            //        _strSql = $"select CTNOPE from TBINVENTORY where CTNOPE is not null group by CTNOPE";
            //        mdbCmd.CommandText = _strSql;
            //        mdbCmd.Parameters.Clear();

            //        using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
            //        {
            //            var dataTable = new DataTable();
            //            // 実行
            //            dataAdapter.Fill(dataTable);

            //            // 取得結果表示
            //            foreach (DataRow dr in dataTable.Rows)
            //            {
            //                string opeCd = dr.ItemArray[0].ToString();
            //                if (!ShippingLines.Contains(opeCd))
            //                {
            //                    ShippingLines.Add(opeCd);
            //                }
            //            }
            //        }
            //    }
            //    mdbConn.Close();
            //}

            //fileNm = "OtherRokko.accdb";
            //filePath = Path.Combine(fileDir, fileNm);
            //if (!File.Exists(filePath))
            //{
            //    MessageBox.Show($"{filePath}''は存在しません。");
            //    return;
            //}
            //ConnectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            //using (var mdbConn = new OleDbConnection(ConnectionString))
            //{
            //    mdbConn.Open();
            //    using (var mdbCmd = new OleDbCommand())
            //    {
            //        mdbCmd.Connection = mdbConn;

            //        _strSql = $"select CTNOPE from TBINVENTORY where CTNOPE is not null group by CTNOPE";
            //        mdbCmd.CommandText = _strSql;
            //        mdbCmd.Parameters.Clear();

            //        using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
            //        {
            //            var dataTable = new DataTable();
            //            // 実行
            //            dataAdapter.Fill(dataTable);

            //            // 取得結果表示
            //            foreach (DataRow dr in dataTable.Rows)
            //            {
            //                string opeCd = dr.ItemArray[0].ToString();
            //                if (!ShippingLines.Contains(opeCd))
            //                {
            //                    ShippingLines.Add(opeCd);
            //                }
            //            }
            //        }
            //    }
            //    mdbConn.Close();
            //}

            //fileNm = "Msdb2Ves.mdb";
            //filePath = Path.Combine(fileDir, fileNm);
            //if (!File.Exists(filePath))
            //{
            //    MessageBox.Show($"{filePath}''は存在しません。");
            //    return;
            //}
            //ConnectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            //using (var mdbConn = new OleDbConnection(ConnectionString))
            //{
            //    mdbConn.Open();
            //    using (var mdbCmd = new OleDbCommand())
            //    {
            //        mdbCmd.Connection = mdbConn;

            //        _strSql = $"select VOPECD from TBVESSEL where VOPECD <> '' and VOPECD is not null group by VOPECD";
            //        mdbCmd.CommandText = _strSql;
            //        mdbCmd.Parameters.Clear();

            //        using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
            //        {
            //            var dataTable = new DataTable();
            //            // 実行
            //            dataAdapter.Fill(dataTable);

            //            // 取得結果表示
            //            foreach (DataRow dr in dataTable.Rows)
            //            {
            //                string opeCd = dr.ItemArray[0].ToString();
            //                if (!ShippingLines.Contains(opeCd))
            //                {
            //                    ShippingLines.Add(opeCd);
            //                }
            //            }
            //        }
            //    }
            //    mdbConn.Close();
            //}

            //fileNm = "ImportDoc.mdb";
            //filePath = Path.Combine(fileDir, fileNm);
            //if (!File.Exists(filePath))
            //{
            //    MessageBox.Show($"{filePath}''は存在しません。");
            //    return;
            //}
            //ConnectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            //using (var mdbConn = new OleDbConnection(ConnectionString))
            //{
            //    mdbConn.Open();
            //    using (var mdbCmd = new OleDbCommand())
            //    {
            //        mdbCmd.Connection = mdbConn;

            //        _strSql = $"select CRGCOPE from TBTIMPBLDATA where CRGCOPE <> '' and CRGCOPE is not null group by CRGCOPE";
            //        mdbCmd.CommandText = _strSql;
            //        mdbCmd.Parameters.Clear();

            //        using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
            //        {
            //            var dataTable = new DataTable();
            //            // 実行
            //            dataAdapter.Fill(dataTable);

            //            // 取得結果表示
            //            foreach (DataRow dr in dataTable.Rows)
            //            {
            //                string opeCd = dr.ItemArray[0].ToString();
            //                if (!ShippingLines.Contains(opeCd))
            //                {
            //                    ShippingLines.Add(opeCd);
            //                }
            //            }
            //        }
            //    }
            //    mdbConn.Close();
            //}

            //fileNm = "ExpDoc.mdb";
            //filePath = Path.Combine(fileDir, fileNm);
            //if (!File.Exists(filePath))
            //{
            //    MessageBox.Show($"{filePath}''は存在しません。");
            //    return;
            //}
            //ConnectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            //using (var mdbConn = new OleDbConnection(ConnectionString))
            //{
            //    mdbConn.Open();
            //    using (var mdbCmd = new OleDbCommand())
            //    {
            //        mdbCmd.Connection = mdbConn;

            //        _strSql = $"select CRGCOPE from TBTBKDATA where CRGCOPE <> '' and CRGCOPE is not null group by CRGCOPE";
            //        mdbCmd.CommandText = _strSql;
            //        mdbCmd.Parameters.Clear();

            //        using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
            //        {
            //            var dataTable = new DataTable();
            //            // 実行
            //            dataAdapter.Fill(dataTable);

            //            // 取得結果表示
            //            foreach (DataRow dr in dataTable.Rows)
            //            {
            //                string opeCd = dr.ItemArray[0].ToString();
            //                if (!ShippingLines.Contains(opeCd))
            //                {
            //                    ShippingLines.Add(opeCd);
            //                }
            //            }
            //        }
            //    }
            //    mdbConn.Close();
            //}

            var fileNm = "TBTVESSEL.accdb";
            var fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            var filePath = Path.Combine(fileDir, fileNm);
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"{filePath}''は存在しません。");
                return;
            }
            var ConnectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            using (var mdbConn = new OleDbConnection(ConnectionString))
            {
                mdbConn.Open();
                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    _strSql = $"select * from POWERT_TBOPERATOR1 where ETRMCD = 'ROKKO' order by TOPECD";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var dataTable = new DataTable();
                        // 実行
                        dataAdapter.Fill(dataTable);

                        // 取得結果表示
                        foreach (DataRow dr in dataTable.Rows)
                        {
                            string opeCd = dr["TOPECD"].ToString();
                            //if (!ShippingLines.Contains(opeCd))
                            //{
                            //    continue;
                            //}
                            if (opeCd.Length > 5)
                            {
                                continue;
                            }

                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();

                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                sb2.Append($"{opeCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_NM_ENG")},");
                                sb2.Append($"{dr["TOPENM"].ToString().ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_NM_JPN")},");
                                //sb2.Append($"{dr["OPEKN"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("NACCS_CD")},");
                                sb2.Append($"{dr["OPECD"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'ConvertTool',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"NOW()");

                                _strSql = $"insert into {Utility.ToStrSqlTable("MSM_SHIPPING_LINES")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }

                        }
                    }
                }
                mdbConn.Close();
            }

        }

        private string GetShippingCdByNaccsCd(NpgsqlConnection conn, string naccsOpeCd)
        {
            var opeCd = "";
            using (var cmd = new NpgsqlCommand())
            {
                _strSql = $"select * from {Utility.ToStrSqlTable("MSM_SHIPPING_LINES")} where {Utility.ToStrSqlColumn("NACCS_CD")} = {naccsOpeCd.ToSqlStr()}";
                cmd.Connection = conn;
                cmd.CommandText = _strSql;
                //_ = cmd.ExecuteNonQuery();

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return "";
                    opeCd = reader["SHIPPING_CD"].ToString();
                }
            }
            return opeCd;
        }

        private void ImportMsmVessels(NpgsqlConnection conn)
        {
            var dispLabel = label1.Text;
            var fileNm = "TBTVSLMASTER.accdb";
            var fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            string filePath = Path.Combine(fileDir, fileNm);
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"{filePath}''は存在しません。");
                return;
            }

            var connectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            using (var mdbConn = new OleDbConnection(connectionString))
            {
                mdbConn.Open();
                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    _strSql = $"select * from TBTVSLMASTER1 where VSLCD <> '' and VSLCD is not null and  TVSLCD <> '' and TVSLCD is not null order by TVSLCD, VSLCD";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    try
                    {
                        using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                        {
                            var dataTable = new DataTable();
                            // 実行
                            dataAdapter.Fill(dataTable);
                            var tvslCd_bk = "";
                            var cnt = 0;
                            var ttlCnt = dataTable.Rows.Count;
                            var per = 0;
                            // 取得結果表示
                            foreach (DataRow dr in dataTable.Rows)
                            {
                                cnt++;
                                var tvslCd = dr["TVSLCD"].ToString();
                                if (tvslCd == tvslCd_bk)
                                    continue;
                                tvslCd_bk = tvslCd;
                                var vslCd = dr["VSLCD"].ToString();

                                using (var cmd = new NpgsqlCommand())
                                {
                                    _strSql = $"select * from {Utility.ToStrSqlTable("MSM_VESSELS")} where {Utility.ToStrSqlColumn("VESSEL_CD")} = {tvslCd.ToSqlStr()}";
                                    cmd.Connection = conn;
                                    cmd.CommandText = _strSql;
                                    //_ = cmd.ExecuteNonQuery();

                                    using (var reader = cmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            //この本船は登録済み
                                            continue;
                                        }
                                    }
                                }

                                using (var cmd = new NpgsqlCommand())
                                {
                                    cmd.Connection = conn;

                                    var sb1 = new StringBuilder();
                                    var sb2 = new StringBuilder();

                                    sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                    sb2.Append($"{tvslCd.ToSqlStr()},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("IMO_NO")},");
                                    sb2.Append($"{vslCd.ToSqlStr()},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                    sb2.Append($"{dr["TVOPECD"].ToString().ToSqlStr()},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                    sb2.Append($"0,");
                                    sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                    sb2.Append($"'ConvertTool',");
                                    sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                    sb2.Append($"NOW()");

                                    _strSql = $"insert into {Utility.ToStrSqlTable("MSM_VESSELS")} ({sb1.ToString()}) values ({sb2.ToString()})";


                                    cmd.CommandText = _strSql;
                                    cmd.ExecuteNonQuery();
                                }

                                var nowPer = (cnt * 100) / ttlCnt;
                                if (per != nowPer)
                                {
                                    per = nowPer;
                                    label1.Text = $"{dispLabel}[1/2] {per}%";
                                    this.Refresh();
                                }
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        Utility.WriteErrLog(ex);
                    }

                }
                mdbConn.Close();
            }

            label1.Text = $"{dispLabel}[1/2] 0%";
            this.Refresh();

            dispLabel = label1.Text;
            fileNm = "TBTVESSEL.accdb";
            fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            filePath = Path.Combine(fileDir, fileNm);
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"{filePath}''は存在しません。");
                return;
            }

            connectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            using (var mdbConn = new OleDbConnection(connectionString))
            {
                mdbConn.Open();
                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    _strSql = $"select * from POWERT_TBVESSEL1 where VSLCD <> '' and VSLCD is not null order by VSLCD";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    try
                    {
                        using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                        {
                            var dataTable = new DataTable();
                            // 実行
                            dataAdapter.Fill(dataTable);

                            var cnt = 0;
                            var ttlCnt = dataTable.Rows.Count;
                            var per = 0;
                            // 取得結果表示
                            foreach (DataRow dr in dataTable.Rows)
                            {
                                cnt++;
                                var vslCd = dr["VSLCD"].ToString();
                                var naccsOpeCd = dr["VOPECD"].ToString();
                                //【Redmine3605】Input_データ移行_TBTVESSELにて、移行不備カラムため追加
                                var vlength = (int)(decimal)dr["VLENGTH"];
                                var btb = (int)(decimal)dr["BTB"];
                                var vintertwt = (int)(decimal)dr["VINTERTWT"];
                                if (naccsOpeCd.Length > 5)
                                {
                                    naccsOpeCd = naccsOpeCd.SubStr(0, 5);
                                }
                                var opeCd = GetShippingCdByNaccsCd(conn, naccsOpeCd);

                                using (var cmd = new NpgsqlCommand())
                                {
                                    cmd.Connection = conn;

                                    var sb = new StringBuilder();

                                    sb.Append($"update {Utility.ToStrSqlTable("MSM_VESSELS")} set ");
                                    sb.Append($"{Utility.ToStrSqlColumn("VESSEL_NM_ENG")} = {dr["VSLNM"].ToString().ToSqlStr()},");
                                    sb.Append($"{Utility.ToStrSqlColumn("VESSEL_NM_JPN")} = {dr["VSLNM"].ToString().ToSqlStr()},");
                                    sb.Append($"{Utility.ToStrSqlColumn("VESSEL_RN_ENG")} = {dr["VSLRN"].ToString().ToSqlStr()},");
                                    //【Redmine3605】Input_データ移行_TBTVESSELにて、移行不備カラムため追加（NATIONALITY,LENGTH,BOW_TO_BRIDGE,GROSS_TONNAGE)
                                    sb.Append($"{Utility.ToStrSqlColumn("NATIONALITY")} = {dr["NATIONAL"].ToString().ToSqlStr()},");
                                    sb.Append($"{Utility.ToStrSqlColumn("LENGTH")} = {vlength},");
                                    sb.Append($"{Utility.ToStrSqlColumn("BOW_TO_BRIDGE")} = {btb},");
                                    sb.Append($"{Utility.ToStrSqlColumn("GROSS_TONNAGE")} = {vintertwt},");
                                    if (!string.IsNullOrEmpty(opeCd))
                                    {
                                        sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")} ={opeCd.ToSqlStr()},");
                                    }
                                    sb.Append($"{Utility.ToStrSqlColumn("CALL_SIGN")} = {dr["CALLSIGN"].ToString().ToSqlStr()} ");
                                    sb.Append($"where ");
                                    sb.Append($"{Utility.ToStrSqlColumn("IMO_NO")} = {vslCd.ToSqlStr()}");

                                    _strSql = sb.ToString();

                                    cmd.CommandText = _strSql;
                                    cmd.ExecuteNonQuery();
                                }

                                var nowPer = (cnt * 100) / ttlCnt;
                                if (per != nowPer)
                                {
                                    per = nowPer;
                                    label1.Text = $"{dispLabel}[2/2] {per}%";
                                    this.Refresh();
                                }
                            }


                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb = new StringBuilder();

                                sb.Append($"delete from {Utility.ToStrSqlTable("MSM_VESSELS")} ");
                                sb.Append($"where ");
                                sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")} IS NULL");

                                _strSql = sb.ToString();

                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        Utility.WriteErrLog(ex);
                    }
                }
                mdbConn.Close();
            }
        }

        private bool IsNullOrEmptyChar(string str)
        {
            if (string.IsNullOrWhiteSpace(str)) return true;
            else if (str == "\0") return true;

            return false;
        }

        private void ImportMstPortschedule(NpgsqlConnection conn, string fileNm)
        {
            var dispLabel = label1.Text;
            var fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            string filePath = Path.Combine(fileDir, fileNm);
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"{filePath}''は存在しません。");
                return;
            }

            var connectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            using (var mdbConn = new OleDbConnection(connectionString))
            {
                mdbConn.Open();
                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    _strSql = $"select * from TBTVSLSCHEDULE1 where CALLPORTCD = 'JPUKB' and ETA <> '' and ETA is not null order by TVSLCD, NIVOYNO, NXVOYNO, ETA";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var dataTable = new DataTable();
                        // 実行
                        dataAdapter.Fill(dataTable);

                        var tvslCd_bk = "";
                        var tImpVoy_bk = "";
                        var tExpVoy_bk = "";
                        //var nImpVoy_bk = "";
                        //var nExpVoy_bk = "";

                        // 取得結果表示
                        foreach (DataRow dr in dataTable.Rows)
                        {
                            var opeCd = "";
                            var tvslCd = dr["TVSLCD"].ToString();
                            //var vslCd = "";
                            var callSign = "";
                            var nImpVoy = dr["NIVOYNO"].ToString();
                            var nExpVoy = dr["NXVOYNO"].ToString();
                            var tImpVoy = dr["IVOYNO"].ToString();
                            var tExpVoy = dr["XVOYNO"].ToString();
                            var tVoy = dr["TVOYNO"].ToString();
                            var berthNm = dr["BERTHNM"].ToString();
                            var vsltpcd = dr["VSLTPCD"].ToString();
                            if (IsNullOrEmptyChar(tvslCd)) continue;
                            //if (IsNullOrEmptyChar(nImpVoy) && IsNullOrEmptyChar(nExpVoy)) continue;
                            if (IsNullOrEmptyChar(tImpVoy) && IsNullOrEmptyChar(tExpVoy)) continue;
                            if (tvslCd == tvslCd_bk && tImpVoy == tImpVoy_bk && tExpVoy == tExpVoy_bk) continue;
                            //if (tvslCd == tvslCd_bk && nImpVoy == nImpVoy_bk && nExpVoy == nExpVoy_bk) continue;
                            tvslCd_bk = tvslCd;
                            tImpVoy_bk = tImpVoy;
                            tExpVoy_bk = tExpVoy;

                            //既存データチェック
                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} where {Utility.ToStrSqlColumn("VESSEL_CD")} = {tvslCd.ToSqlStr()} and {Utility.ToStrSqlColumn("IMP_VOYAGE_NO")} = {tImpVoy.ToSqlStr()} and {Utility.ToStrSqlColumn("EXP_VOYAGE_NO")} = {tExpVoy.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                        continue;
                                }
                            }

                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MSM_VESSELS")} where {Utility.ToStrSqlColumn("VESSEL_CD")} = {tvslCd.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;
                                //_ = cmd.ExecuteNonQuery();

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        //MessageBox.Show($"本船[{tvslCd}]が登録されていません");
                                        Utility.WriteLog($"本船[{tvslCd}]が登録されていません");
                                        continue;
                                    }
                                    //vslCd = reader["VESSEL_CD"].ToString();
                                    callSign = reader["CALL_SIGN"].ToString();
                                    opeCd = reader["SHIPPING_CD"].ToString();
                                }
                            }
                            //if (IsNullOrEmptyChar(vslCd)) continue;

                            var terminalNm = "";
                            if (berthNm.Contains("RC-2")) { terminalNm = "RC2"; }
                            else if (berthNm.Contains("RC-4")) { terminalNm = "RC4"; }
                            else if (berthNm.Contains("RC-6")) { terminalNm = "RC6"; }
                            else if (berthNm.Contains("PC-13")) { terminalNm = "C13"; }
                            else if (berthNm.Contains("PC-16")) { terminalNm = "C16"; }
                            else if (berthNm.Contains("PC-17")) { terminalNm = "C17"; }
                            else if (berthNm.Contains("PC-18")) { terminalNm = "C18"; }
                            else if (berthNm.Contains("IHA")) { terminalNm = "Y01"; }
                            if (string.IsNullOrEmpty(terminalNm))
                            {
                                if (vsltpcd.Contains("RC02")) { terminalNm = "RC2"; }
                                else if (vsltpcd.Contains("RC-4")) { terminalNm = "RC4"; }
                                else if (vsltpcd.Contains("RC6")) { terminalNm = "RC6"; }
                                else if (vsltpcd.Contains("C13")) { terminalNm = "C13"; }
                                else if (vsltpcd.Contains("C14")) { terminalNm = "C16"; } //移行を機にC14をC16に変更
                                else if (vsltpcd.Contains("C17")) { terminalNm = "C17"; }
                                else if (vsltpcd.Contains("C18")) { terminalNm = "C18"; }
                                else if (vsltpcd.Contains("IHA")) { terminalNm = "Y01"; }
                            }
                            if (berthNm.Length > 5) { berthNm = berthNm.Substring(0, 5); }

                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();

                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                sb2.Append($"{opeCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{tvslCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CALL_SIGN")},");
                                sb2.Append($"{callSign.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("IMP_VOYAGE_NO")},");
                                sb2.Append($"{tImpVoy.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("EXP_VOYAGE_NO")},");
                                sb2.Append($"{tExpVoy.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"{dr["OPETRMCD"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("PORT_OF_CALL_CD")},");
                                sb2.Append($"{dr["CALLPORTCD"].ToString().ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("ROUTES_CD")},");
                                //sb2.Append($"{dr["ROUTES_CD"].ToString().ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("PRIOR_PORT_CD")},");
                                //sb2.Append($"{dr["PRIOR_PORT_CD"].ToString().ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("NEXT_PORT_CD")},");
                                //sb2.Append($"{dr["NEXT_PORT_CD"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("INNER_FLG")},");
                                sb2.Append($"{dr["INLVSLCD"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("IS_OFF_DOCK")},");
                                var onOffFlg = dr["ONOFFFLG"].ToString();
                                if (onOffFlg == "1")
                                {
                                    sb2.Append($"true,");
                                }
                                else
                                {
                                    sb2.Append($"false,");
                                }
                                sb1.Append($"{Utility.ToStrSqlColumn("YARD_BLOCK_ID")},");
                                sb2.Append($"{terminalNm.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BERTH_CD")},");
                                sb2.Append($"{terminalNm.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("ETA")},");
                                var tmp = dr["ETA"].ToString();
                                sb2.Append($"{tmp.ToSqlStrDateTime()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("ETB")},");
                                tmp = dr["ETB"].ToString();
                                sb2.Append($"{tmp.ToSqlStrDateTime()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("ETD")},");
                                tmp = dr["ETD"].ToString();
                                sb2.Append($"{tmp.ToSqlStrDateTime()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_IMP_VOYAGE_NO")},");
                                sb2.Append($"{nImpVoy.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_EXP_VOYAGE_NO")},");
                                sb2.Append($"{nExpVoy.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("REMARKS")},");
                                sb2.Append($"{tVoy.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'ConvertTool',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"NOW()");

                                _strSql = $"insert into {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
                mdbConn.Close();
            }

            fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            filePath = Path.Combine(fileDir, "TBTVSLMASTER.accdb");
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"{filePath}''は存在しません。");
                return;
            }
            connectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            using (var mdbConn = new OleDbConnection(connectionString))
            {
                mdbConn.Open();
                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    _strSql = $"select * from TBTVSLMASTER1";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var dataTable = new DataTable();
                        // 実行
                        dataAdapter.Fill(dataTable);

                        var tvslCd_bk = "";
                        var nImpVoy_bk = "";
                        var nExpVoy_bk = "";

                        // 取得結果表示
                        foreach (DataRow dr in dataTable.Rows)
                        {
                            var portScheduleId = "";
                            //var opeCd = "";
                            var tvslCd = dr["TVSLCD"].ToString();
                            var tVoy = dr["TVOYNO"].ToString();
                            //var vslCd = "";
                            //var callSign = "";
                            //var nImpVoy = dr["NIVOYNO"].ToString();
                            //var nExpVoy = dr["NXVOYNO"].ToString();
                            //var tImpVoy = dr["IVOYNO"].ToString();
                            //var tExpVoy = dr["XVOYNO"].ToString();
                            //var berthNm = dr["BERTHNM"].ToString();
                            if (IsNullOrEmptyChar(tvslCd)) continue;
                            if (IsNullOrEmptyChar(tVoy)) continue;

                            //既存データチェック
                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} where {Utility.ToStrSqlColumn("VESSEL_CD")} = {tvslCd.ToSqlStr()} and {Utility.ToStrSqlColumn("REMARKS")} = {tVoy.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                        continue;

                                    portScheduleId = reader["PORT_SCHEDULE_ID"].ToString();
                                }
                            }

                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb = new StringBuilder();
                                var sbWhere = new StringBuilder();

                                sb.Append($"{Utility.ToStrSqlColumn("ROUTES_CD")}={dr["LINECD"].ToString().ToSqlStr()},");

                                sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='ConvertTool',");
                                sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}=NOW()");

                                sbWhere.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId}");

                                _strSql = $"update {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} set {sb.ToString()} where {sbWhere.ToString()}";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
                mdbConn.Close();
            }

        }

        //private string GetVesselCdByTvslCd(NpgsqlConnection conn, string tvslCd)
        //{
        //    var vslCd = "";
        //    using (var cmd = new NpgsqlCommand())
        //    {
        //        _strSql = $"select * from {Utility.ToStrSqlTable("MSM_VESSELS")} where {Utility.ToStrSqlColumn("VESSEL_RN_ENG")} = {tvslCd.ToSqlStr()}";
        //        cmd.Connection = conn;
        //        cmd.CommandText = _strSql;
        //        //_ = cmd.ExecuteNonQuery();

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (!reader.Read()) return "";
        //            vslCd = reader["VESSEL_CD"].ToString();
        //        }
        //    }
        //    return vslCd;
        //}

        private bool GetVoyageByTvoy(NpgsqlConnection conn, string tvslCd, string tVoy, out string portScheduleId, out string impVoy, out string expVoy)
        {
            portScheduleId = "";
            impVoy = "";
            expVoy = "";

            using (var cmd = new NpgsqlCommand())
            {
                _strSql = $"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} where {Utility.ToStrSqlColumn("VESSEL_CD")} = {tvslCd.ToSqlStr()} and  {Utility.ToStrSqlColumn("REMARKS")} = {tVoy.ToSqlStr()}";
                cmd.Connection = conn;
                cmd.CommandText = _strSql;
                //_ = cmd.ExecuteNonQuery();

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return false;
                    portScheduleId = reader["PORT_SCHEDULE_ID"].ToString();
                    impVoy = reader["IMP_VOYAGE_NO"].ToString();
                    expVoy = reader["EXP_VOYAGE_NO"].ToString();
                }
            }
            return !IsNullOrEmptyChar(portScheduleId);
        }

        private void ImportMstBooking(NpgsqlConnection conn)
        {
            var dispLabel = label1.Text;
            var fileNm = "Rokko.accdb";
            var fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            string filePath = Path.Combine(fileDir, fileNm);
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"{filePath}''は存在しません。");
                return;
            }

            var connectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            using (var mdbConn = new OleDbConnection(connectionString))
            {
                mdbConn.Open();
                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    _strSql = $"select * from BKDATA1 where ETRMCD = 'ROKKO' and BOOKNO <> '' and BOOKNO is not null ";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var dataTable = new DataTable();
                        // 実行
                        dataAdapter.Fill(dataTable);

                        var cnt = 0;
                        var ttlCnt = dataTable.Rows.Count;
                        var per = 0;
                        // 取得結果表示
                        foreach (DataRow dr in dataTable.Rows)
                        {
                            cnt++;
                            var tvslCd = dr["TVSLCD"].ToString();
                            //var vslCd = GetVesselCdByTvslCd(conn, tvslCd);
                            //if (IsNullOrEmptyChar(vslCd)) continue;

                            var tVoy = dr["TVOYNO"].ToString();
                            if (IsNullOrEmptyChar(tVoy)) continue;

                            var booking = dr["BOOKNO"].ToString();
                            //if (booking.StartsWith("AAAA"))
                            //{
                            //    var a = 0;
                            //}
                            var portScheduleId = "";
                            var impVoy = "";
                            var expVoy = "";

                            if (!GetVoyageByTvoy(conn, tvslCd, tVoy, out portScheduleId, out impVoy, out expVoy))
                            {
                                continue;
                            }

                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();

                                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                                sb2.Append($"{booking.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                sb2.Append($"{portScheduleId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"'ROKKO',");
                                //OPERATOR_NM_JPN
                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                sb2.Append($"{dr["CRGCOPE"].ToString().ToSqlStr()},");
                                //SHIPPING_NM_JPN
                                //SHIPPING_NM_ENG
                                //SHIPPING_ADDR
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{tvslCd.ToSqlStr()},");
                                //VESSEL_NM_JPN
                                //VESSEL_NM_ENG
                                sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                                sb2.Append($"{expVoy.ToSqlStr()},");
                                //BOOKING_TYPE
                                //RECEIVE_TYPE
                                //DELIVERY_TYPE
                                sb1.Append($"{Utility.ToStrSqlColumn("POR")},");
                                sb2.Append($"{dr["POR"].ToString().ToSqlStr()},");
                                //POT
                                sb1.Append($"{Utility.ToStrSqlColumn("POL")},");
                                sb2.Append($"{dr["POL"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                                sb2.Append($"{dr["POD"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("FINAL_DESTINATION_CD")},");
                                sb2.Append($"{dr["DEL"].ToString().ToSqlStr()},");
                                //【RedmineNO4379】カラム移行不足_TBTBKDATA.TSP ⇒ MST_BOOKING.POTため追加
                                sb1.Append($"{Utility.ToStrSqlColumn("POT")},");
                                sb2.Append($"{dr["TSP"].ToString().ToSqlStr()},");
                                //CONSIGNEE_NM
                                //CONSIGNEE_ADDR
                                sb1.Append($"{Utility.ToStrSqlColumn("COMMODITY_NM_ENG")},");
                                sb2.Append($"{dr["COMMODITY"].ToString().ToSqlStr()},");
                                //COMMODITY_NM_JPN
                                sb1.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG1")},");
                                sb2.Append($"{dr["IMDGCLS1"].ToString().ToSqlStr(3)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG2")},");
                                sb2.Append($"{dr["IMDGCLS2"].ToString().ToSqlStr(3)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG3")},");
                                sb2.Append($"{dr["IMDGCLS3"].ToString().ToSqlStr(3)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG4")},");
                                sb2.Append($"{dr["IMDGCLS4"].ToString().ToSqlStr(3)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG5")},");
                                sb2.Append($"{dr["IMDGCLS5"].ToString().ToSqlStr(3)},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DANGER_UN1")},");
                                sb2.Append($"{dr["UNNO1"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DANGER_UN2")},");
                                sb2.Append($"{dr["UNNO2"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DANGER_UN3")},");
                                sb2.Append($"{dr["UNNO3"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DANGER_UN4")},");
                                sb2.Append($"{dr["UNNO4"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DANGER_UN5")},");
                                sb2.Append($"{dr["UNNO5"].ToString().ToSqlStr()},");
                                //HS_CD
                                //QUANTITY
                                //PACKAGE_CD
                                //CARGO_WEIGHT
                                //MEASUREMENT
                                var buff = dr["SETTEMP"].ToString();
                                //C+02等
                                if (!buff.IsNullOrWhiteSpaceMdb())
                                {
                                    sb1.Append($"{Utility.ToStrSqlColumn("SET_TEMPERATURE")},");
                                    sb2.Append($"{buff.SubStr(1).TrimStart('+').ToSqlStr()},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("TEMPERATURE_UNIT")},");
                                    sb2.Append($"{buff.SubStr(0, 1).ToSqlStr()},");
                                }

                                //DELIVERY_TERM
                                //DS_SERVICE_CD
                                //LD_SERVICE_CD
                                //FORWARDER_CD
                                sb1.Append($"{Utility.ToStrSqlColumn("FORWARDER_NM")},");
                                sb2.Append($"{dr["FOWARDNM"].ToString().ToSqlStr()},");
                                //sb1.Append($"{Utility.ToStrSqlColumn("FORWARDER_ADDRESS")},");
                                //sb2.Append($"{dr["FORWARDPNM"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                                sb2.Append($"{dr["FE"].ToString().ToSqlStr()},");
                                //CYO_OR_CYA_FLG
                                //ONCE_LAND_FLG
                                //COASTAL_TRANSPORT_FLG
                                //SPECIAL_REMARKS_CD
                                //PERMISSION_IN_YARD
                                //REMARKS
                                //REMARKS_ADD
                                //GROSS_WEIGHT
                                //GROSS_WEIGHT_UNIT
                                //CARGO_WEIGHT_UNIT
                                sb1.Append($"{Utility.ToStrSqlColumn("RECEIPT_PLACE_CD")},");
                                sb2.Append($"{dr["RETPCD"].ToString().ToSqlStr()},");

                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'ConvertTool',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"NOW()");

                                _strSql = $"insert into {Utility.ToStrSqlTable("MST_BOOKING")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }

                            var nowPer = (cnt * 100) / ttlCnt;
                            if (per != nowPer)
                            {
                                per = nowPer;
                                label1.Text = $"{dispLabel} {per}%";
                                this.Refresh();
                            }
                        }
                    }

                }
                mdbConn.Close();
            }
        }

        private void ImportMstBookingReserve(NpgsqlConnection conn)
        {
            var dispLabel = label1.Text;
            var fileNm = "Rokko.accdb";
            var fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            string filePath = Path.Combine(fileDir, fileNm);
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"{filePath}''は存在しません。");
                return;
            }

            var connectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            using (var mdbConn = new OleDbConnection(connectionString))
            {
                mdbConn.Open();
                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    //Bookingの枠だけ作る
                    _strSql = $"select * from BKVOL1 where ETRMCD = 'ROKKO' and BOOKNO <> '' and BOOKNO is not null ";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var dataTable = new DataTable();
                        // 実行
                        dataAdapter.Fill(dataTable);

                        var cnt = 0;
                        var ttlCnt = dataTable.Rows.Count;
                        var per = 0;
                        // 取得結果表示
                        foreach (DataRow dr in dataTable.Rows)
                        {
                            cnt++;
                            var tvslCd = dr["TVSLCD"].ToString();

                            var tVoy = dr["TVOYNO"].ToString();
                            if (IsNullOrEmptyChar(tVoy)) continue;
                            var portScheduleId = "";
                            var impVoy = "";
                            var expVoy = "";

                            if (!GetVoyageByTvoy(conn, tvslCd, tVoy, out portScheduleId, out impVoy, out expVoy))
                            {
                                continue;
                            }

                            var bookingid = "";
                            var bookingNo = dr["BOOKNO"].ToString();

                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MST_BOOKING")} where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} and  {Utility.ToStrSqlColumn("BOOKING_NO")} = {bookingNo.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) continue;
                                    bookingid = reader["BOOKING_ID"].ToString();
                                }
                            }

                            var bookNum = dr["BOOKED"].ToString().ToInt();
                            var cntrSize = dr["SIZECD"].ToString();
                            var cntrType = dr["TYPECD"].ToString();
                            var cntrHeight = dr["HEIGHTCD"].ToString();

                            if (!string.IsNullOrEmpty(bookingid))
                            {
                                using (var cmd = new NpgsqlCommand())
                                {
                                    var sb = new StringBuilder();
                                    sb.Append($"select count('x') BK_CNT from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                                    sb.Append($"where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} ");
                                    sb.Append($"and  {Utility.ToStrSqlColumn("BOOKING_ID")} = {bookingid} ");
                                    sb.Append($"and  {Utility.ToStrSqlColumn("CONTAINER_SIZE")} = {cntrSize.ToSqlStr()} ");
                                    sb.Append($"and  {Utility.ToStrSqlColumn("CONTAINER_TYPE")} = {cntrType.ToSqlStr()} ");
                                    sb.Append($"and  {Utility.ToStrSqlColumn("CONTAINER_HEIGHT")} = {cntrHeight.ToSqlStr()} ");

                                    _strSql = sb.ToString();
                                    cmd.Connection = conn;
                                    cmd.CommandText = _strSql;

                                    using (var reader = cmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            var bkCnt = reader["BK_CNT"].ToString();
                                            bookNum -= bkCnt.ToInt();
                                        }
                                    }
                                }
                            }

                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();

                                sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")},");
                                sb2.Append($"'EXRV',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                                sb2.Append($"{cntrSize.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                                sb2.Append($"{cntrType.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                                sb2.Append($"{cntrHeight.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                sb2.Append($"{portScheduleId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")},");
                                sb2.Append($"{bookingid},");
                                sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                                sb2.Append($"2,");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"'ROKKO',");
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{tvslCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                                sb2.Append($"{expVoy.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'ConvertTool',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"NOW()");

                                _strSql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = _strSql;

                                for (var i = 0; i < bookNum; i++)
                                {
                                    //必要本数Booking枠を作る
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            var nowPer = (cnt * 100) / ttlCnt;
                            if (per != nowPer)
                            {
                                per = nowPer;
                                label1.Text = $"{dispLabel} {per}%";
                                this.Refresh();
                            }
                        }
                    }
                }
                mdbConn.Close();
            }
        }

        private void ImportMstBl(NpgsqlConnection conn)
        {
            var dispLabel = label1.Text;
            var fileNm = "Rokko.accdb";
            var fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            string filePath = Path.Combine(fileDir, fileNm);
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"{filePath}''は存在しません。");
                return;
            }

            var connectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            using (var mdbConn = new OleDbConnection(connectionString))
            {
                mdbConn.Open();
                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    _strSql = $"select * from BLDATA1 where ETRMCD = 'ROKKO' and BLNO <> '' and BLNO is not null ";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var dataTable = new DataTable();
                        // 実行
                        dataAdapter.Fill(dataTable);

                        var cnt = 0;
                        var ttlCnt = dataTable.Rows.Count;
                        var per = 0;
                        // 取得結果表示
                        foreach (DataRow dr in dataTable.Rows)
                        {
                            cnt++;
                            var tvslCd = dr["TVSLCD"].ToString();
                            //var vslCd = GetVesselCdByTvslCd(conn, tvslCd);
                            //if (IsNullOrEmptyChar(vslCd)) continue;
                            var tVoy = dr["TVOYNO"].ToString();
                            if (IsNullOrEmptyChar(tVoy)) continue;

                            var portScheduleId = "";
                            var impVoy = "";
                            var expVoy = "";

                            if (!GetVoyageByTvoy(conn, tvslCd, tVoy, out portScheduleId, out impVoy, out expVoy))
                            {
                                continue;
                            }

                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();

                                sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                sb2.Append($"{ConvertBlShipper(dr["BLNO"].ToString(), dr["CRGCOPE"].ToString()).ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                sb2.Append($"{portScheduleId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"'ROKKO',");
                                //OPERATOR_NM_JPN
                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                sb2.Append($"{dr["CRGCOPE"].ToString().ToSqlStr()},");
                                //SHIPPING_NM_JPN
                                //SHIPPING_NM_ENG
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{tvslCd.ToSqlStr()},");
                                //VESSEL_NM_JPN
                                //VESSEL_NM_ENG
                                sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                                sb2.Append($"{impVoy.ToSqlStr()},");
                                //BL_TYPE
                                //RECEIVE_TYPE
                                //DELIVERY_TYPE
                                sb1.Append($"{Utility.ToStrSqlColumn("POR")},");
                                sb2.Append($"{dr["POR"].ToString().ToSqlStr()},");
                                //【RedmineNO4373】移行プログラム不具合_BLDATA1.TSP ⇒ MST_BL.POTのため追加
                                sb1.Append($"{Utility.ToStrSqlColumn("POT")},");
                                sb2.Append($"{dr["TSP"].ToString().ToSqlStr()},");
                                //POT
                                sb1.Append($"{Utility.ToStrSqlColumn("POL")},");
                                sb2.Append($"{dr["POL"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                                sb2.Append($"{dr["POD"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("FINAL_DESTINATION_CD")},");
                                sb2.Append($"{dr["DEST"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPER_NM")},");
                                sb2.Append($"{dr["SHIPPER"].ToString().ToSqlStr()},");
                                //SHIPPER_ADDR
                                sb1.Append($"{Utility.ToStrSqlColumn("CONSIGNEE_NM")},");
                                sb2.Append($"{dr["CON"].ToString().Replace("/r/n", "").ToSqlStr(50)},");
                                //CONSIGNEE_ADDR
                                //NOTIFY_PARTY_NM
                                //NOTIFY_PARTY_ADDR
                                //MARKS
                                //COMMODITY_NM_ENG
                                //COMMODITY_NM_JPN
                                //DANGER_IMDG1
                                //DANGER_IMDG2
                                //DANGER_IMDG3
                                //DANGER_IMDG4
                                //DANGER_IMDG5
                                //DANGER_UN1
                                //DANGER_UN2
                                //DANGER_UN3
                                //DANGER_UN4
                                //DANGER_UN5
                                //HS_CD
                                //QUANTITY
                                //PACKAGE_CD
                                //CARGO_WEIGHT
                                //MEASUREMENT
                                //SET_TEMPERATURE
                                //TEMPERATURE_UNIT
                                //DS_SERVICE_CD
                                //LD_SERVICE_CD
                                //FORWARDER_CD
                                //FORWARDER_NM
                                //FORWARDER_ADDRESS
                                //FREIGHTFORM_CD
                                //DS_SERVICE
                                //GROSS_WEIGHT
                                //PERMISSION_IN_YARD
                                //COASTAL_TRANSPORT_FLG
                                //SPECIAL_REMARKS_CD
                                //REMARKS
                                //REMARKS_ADD
                                //MARK_NO
                                //TEMP_DS_REASON_CD
                                //TEMP_DS_FROM
                                //TEMP_DS_TO
                                //TRANSPORT_CD
                                //TRANSPORT_FROM
                                //TRANSPORT_TO
                                //PLACE_OF_ARRIVAL_CD
                                //PLACE_OF_ARRIVAL_NM
                                //OTHER_LAW_CD_1
                                //OTHER_LAW_CD_2
                                //OTHER_LAW_CD_3
                                //OTHER_LAW_CD_4
                                //OTHER_LAW_CD_5
                                //ARTICLE
                                //SPECIAL_DETENSION_FREETIME_DAYS
                                //RETURN_PLACE_CD

                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'ConvertTool',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"NOW()");

                                _strSql = $"insert into {Utility.ToStrSqlTable("MST_BL")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }

                            var nowPer = (cnt * 100) / ttlCnt;
                            if (per != nowPer)
                            {
                                per = nowPer;
                                label1.Text = $"{dispLabel} {per}%";
                                this.Refresh();
                            }
                        }
                    }
                }
                mdbConn.Close();
            }
        }

        private void ImportBookingContainer(NpgsqlConnection conn)
        {
            var dispLabel = label1.Text;
            var fileNm = "Rokko.accdb";
            var fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            string filePath = Path.Combine(fileDir, fileNm);
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"{filePath}''は存在しません。");
                return;
            }

            var connectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            using (var mdbConn = new OleDbConnection(connectionString))
            {
                mdbConn.Open();
                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    _strSql = $"select * from BKCONT1 where ETRMCD = 'ROKKO' and BOOKNO <> '' and BOOKNO is not null ";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var dataTable = new DataTable();
                        // 実行
                        dataAdapter.Fill(dataTable);

                        var cnt = 0;
                        var ttlCnt = dataTable.Rows.Count;
                        var per = 0;
                        // 取得結果表示
                        foreach (DataRow dr in dataTable.Rows)
                        {
                            cnt++;
                            var tvslCd = dr["TVSLCD"].ToString();
                            //var vslCd = GetVesselCdByTvslCd(conn, tvslCd);
                            //if (IsNullOrEmptyChar(vslCd)) continue;

                            var tVoy = dr["TVOYNO"].ToString();
                            if (IsNullOrEmptyChar(tVoy)) continue;
                            var portScheduleId = "";
                            var impVoy = "";
                            var expVoy = "";

                            if (!GetVoyageByTvoy(conn, tvslCd, tVoy, out portScheduleId, out impVoy, out expVoy))
                            {
                                continue;
                            }
                            var bookingid = "";
                            var bookingNo = dr["BOOKNO"].ToString();

                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MST_BOOKING")} where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} and  {Utility.ToStrSqlColumn("BOOKING_NO")} = {bookingNo.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) continue;
                                    bookingid = reader["BOOKING_ID"].ToString();
                                }
                            }

                            var cntrNo = dr["VANNO"].ToString();
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();

                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                sb2.Append($"{cntrNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                sb2.Append($"{portScheduleId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")},");
                                sb2.Append($"{bookingid},");
                                sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                                sb2.Append($"2,");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"'ROKKO',");
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{tvslCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                                sb2.Append($"{expVoy.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'ConvertTool',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"NOW()");

                                _strSql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }

                            var cntrId = 0;
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;
                                var sb = new StringBuilder();

                                sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                                sb.Append($"where ");
                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")} = {cntrNo.ToSqlStr()} ");
                                sb.Append($"and {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} ");
                                sb.Append($"and {Utility.ToStrSqlColumn("BOOKING_ID")} = {bookingid} ");
                                sb.Append($"order by {Utility.ToStrSqlColumn("CREATE_DT")} desc");

                                _strSql = sb.ToString();
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        cntrId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                                    }
                                }
                            }
                            if (cntrId > 0)
                            {
                                using (var cmd = new NpgsqlCommand())
                                {
                                    cmd.Connection = conn;

                                    var sb1 = new StringBuilder();
                                    var sb2 = new StringBuilder();

                                    sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                    sb2.Append($"{portScheduleId},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                                    sb2.Append($"{cntrId},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                    sb2.Append($"{cntrNo.ToSqlStr()},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")},");
                                    sb2.Append($"{bookingid},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                                    sb2.Append($"{bookingNo.ToSqlStr()},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                                    sb2.Append($"{2},");

                                    sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                    sb2.Append($"0,");
                                    sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                    sb2.Append($"'ConvertTool',");
                                    sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                    sb2.Append($"NOW()");

                                    _strSql = $"insert into {Utility.ToStrSqlTable("MST_PERMISSION")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                    cmd.CommandText = _strSql;
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            var nowPer = (cnt * 100) / ttlCnt;
                            if (per != nowPer)
                            {
                                per = nowPer;
                                label1.Text = $"{dispLabel}[1/3] {per}%";
                                this.Refresh();
                            }
                        }
                    }

                    label1.Text = $"{dispLabel}[2/3] 0%";
                    _strSql = $"select * from BKDATA1 where ETRMCD = 'ROKKO' and BOOKNO <> '' and BOOKNO is not null ";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var dataTable = new DataTable();
                        // 実行
                        dataAdapter.Fill(dataTable);

                        var cnt = 0;
                        var ttlCnt = dataTable.Rows.Count;
                        var per = 0;
                        // 取得結果表示
                        foreach (DataRow dr in dataTable.Rows)
                        {
                            cnt++;
                            var tvslCd = dr["TVSLCD"].ToString();
                            //var vslCd = GetVesselCdByTvslCd(conn, tvslCd);
                            //if (IsNullOrEmptyChar(vslCd)) continue;

                            var tVoy = dr["TVOYNO"].ToString();
                            if (IsNullOrEmptyChar(tVoy)) continue;
                            var portScheduleId = "";
                            var impVoy = "";
                            var expVoy = "";

                            if (!GetVoyageByTvoy(conn, tvslCd, tVoy, out portScheduleId, out impVoy, out expVoy))
                            {
                                continue;
                            }

                            var bookingid = "";
                            var bookingNo = dr["BOOKNO"].ToString();

                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} where {Utility.ToStrSqlColumn("VESSEL_CD")} = {tvslCd.ToSqlStr()} and  {Utility.ToStrSqlColumn("REMARKS")} = {tVoy.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) continue;
                                    portScheduleId = reader["PORT_SCHEDULE_ID"].ToString();
                                    expVoy = reader["EXP_VOYAGE_NO"].ToString();
                                }
                            }
                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MST_BOOKING")} where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} and  {Utility.ToStrSqlColumn("BOOKING_NO")} = {bookingNo.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) continue;
                                    bookingid = reader["BOOKING_ID"].ToString();
                                }
                            }

                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb = new StringBuilder();
                                var sbWhere = new StringBuilder();

                                sb.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")}={dr["FE"].ToString().ToSqlStr()},");

                                //ONTAINER_SIZE
                                //CONTAINER_TYPE
                                //CONTAINER_HEIGHT

                                //ROUTES_CD
                                //DEPARTURE
                                //POT
                                sb.Append($"{Utility.ToStrSqlColumn("POL")}={dr["POL"].ToString().ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("POD")}={dr["POD"].ToString().ToSqlStr()},");
                                //PLACARD_NO
                                var shippingCd = dr["CRGCOPE"].ToString();
                                sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")}={shippingCd.ToSqlStr()},");
                                //OPERATOR_NM_JPN
                                //SHIPPING_CD
                                //SHIPPING_NM_JPN
                                //CARRIER_JP
                                //MOVEMENT
                                sb.Append($"{Utility.ToStrSqlColumn("TRANSPORTATION_DESTINATION")}={dr["FDESTCD"].ToString().ToSqlStr()},");
                                //YARD_LOCATION
                                sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}={dr["RETPCD"].ToString().ToSqlStr()},");
                                //RETURN_PREPLACE
                                //FINAL_DESTINATION_CD
                                //DEST_NM
                                //MOVEMENT_PLACE_CD
                                //LD_CY
                                //BERTH_CD
                                //MANAGEMENT_FLG
                                //PACKAGE_CD
                                //PACKAGE_NM
                                //OVER_WIDE_LEFT
                                //OVER_WIDE_RIGHT
                                //OVER_LENGTH_FRONT
                                //OVER_LENGTH_AFTER
                                //OVER_TOP
                                //OVER_SIZE_FLG
                                //REF_FLG
                                //SET_REEFER_TEMP
                                //SET_REEFER_UNIT
                                var buff = dr["SETTEMP"].ToString();
                                //C+02等
                                if (!buff.IsNullOrWhiteSpaceMdb())
                                {
                                    sb.Append($"{Utility.ToStrSqlColumn("REF_FLG")}=1,");
                                    sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")}={buff.SubStr(1).TrimStart('+').ToSqlStr()},");
                                    if (buff.SubStr(0, 1) == "F")
                                    {
                                        sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_UNIT")}=1,");
                                    }
                                    else
                                    {
                                        sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_UNIT")}=0,");
                                    }
                                    if (shippingCd == "YML")
                                    {
                                        //PTI_DATE
                                        sb.Append($"{Utility.ToStrSqlColumn("PTI")}='1',");
                                        sb.Append($"{Utility.ToStrSqlColumn("PRECOOL")}=1,");
                                    }
                                }
                                //CURRENT_REEFER_TEMP
                                //CURRENT_REEFER_UNIT
                                //POWER_PLUG
                                //PACKUNIT_ID
                                //SP_VAN_FLG
                                //AS_DRY_FLG
                                //IDNOTIFY_NO
                                //FTD_FLG
                                //FTD_SEAL
                                //PLUG_RMK
                                //PLUG_TIME
                                //LCL_FCL
                                //REMARKS
                                //GATE_REMARK
                                //CONTAINER_REMARK
                                //CHART_FLG
                                //CHART_TAKEOFF
                                //VENTILATOR_OPENING_DIV
                                //AMOUNT_OF_VENTILATION
                                //RANK_CD
                                //SPECIAL_REMARKS_CD
                                //VAN_FLG
                                //HS_CD
                                //BL_DIVISION
                                var imdg = dr["IMDGCLS1"].ToString();
                                var isDg = !imdg.IsNullOrWhiteSpaceMdb();
                                sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG1")}={imdg.ToSqlStr(3)},");
                                imdg = dr["IMDGCLS2"].ToString();
                                isDg = isDg || !imdg.IsNullOrWhiteSpaceMdb();
                                sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG2")}={imdg.ToSqlStr(3)},");
                                imdg = dr["IMDGCLS3"].ToString();
                                isDg = isDg || !imdg.IsNullOrWhiteSpaceMdb();
                                sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG3")}={imdg.ToSqlStr(3)},");
                                imdg = dr["IMDGCLS4"].ToString();
                                isDg = isDg || !imdg.IsNullOrWhiteSpaceMdb();
                                sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG4")}={imdg.ToSqlStr(3)},");
                                imdg = dr["IMDGCLS5"].ToString();
                                isDg = isDg || !imdg.IsNullOrWhiteSpaceMdb();
                                sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG5")}={imdg.ToSqlStr(3)},");
                                if (isDg)
                                {
                                    sb.Append($"{Utility.ToStrSqlColumn("DANGER_FLG")}=1,");
                                }
                                sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN1")}={dr["UNNO1"].ToString().ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN2")}={dr["UNNO2"].ToString().ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN3")}={dr["UNNO3"].ToString().ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN4")}={dr["UNNO4"].ToString().ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN5")}={dr["UNNO5"].ToString().ToSqlStr()},");
                                //SEAL_MODIFY_FLG
                                //SEAL1
                                //SEAL2
                                //SEAL3
                                //SEAL4
                                //SEAL5
                                //SEAL6
                                //RESEAL1
                                //RESEAL2
                                //RESEAL3
                                //RESEAL4
                                //RESEAL5
                                //RESEAL6
                                //RESEAL_REASON1
                                //RESEAL_REASON2
                                //RESEAL_REASON3
                                //RESEAL_REASON4
                                //RESEAL_REASON5
                                //RESEAL_REASON6
                                //HAND_OVER_SEAL_NO1
                                //HAND_OVER_SEAL_NO2
                                //HAND_OVER_SEAL_NO3
                                //ADMINISTRATOR_CHANGE
                                //INVENTORY_STATUS
                                //PICKUP_PLACE_CD
                                //PRE_EMPLACEMENT_DATE
                                //VENT_OPEN_RATE
                                //REEXPORT_PERMISSION_DATE
                                //REEXPORT_PERMISSION_NO
                                //REEXPORT_PERMISSION_OPERATOR_CD
                                //FACTS_OF_DOMESTIC_TRANSPORT_EXISTS
                                //LIST_NO
                                //IS_SOC

                                sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='ConvertTool',");
                                sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}=NOW()");

                                sbWhere.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId}");
                                sbWhere.Append($" and {Utility.ToStrSqlColumn("BOOKING_ID")} = {bookingid}");

                                _strSql = $"update {Utility.ToStrSqlTable("MST_CONTAINER")} set {sb.ToString()} where {sbWhere.ToString()}";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }

                            var nowPer = (cnt * 100) / ttlCnt;
                            if (per != nowPer)
                            {
                                per = nowPer;
                                label1.Text = $"{dispLabel}[2/3] {per}%";
                                this.Refresh();
                            }
                        }
                    }

                    label1.Text = $"{dispLabel}[3/3] 0%";
                    _strSql = $"select * from BKVOL1 where ETRMCD = 'ROKKO' and BOOKNO <> '' and BOOKNO is not null ";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var dataTable = new DataTable();
                        // 実行
                        dataAdapter.Fill(dataTable);

                        var cnt = 0;
                        var ttlCnt = dataTable.Rows.Count;
                        var per = 0;
                        // 取得結果表示
                        foreach (DataRow dr in dataTable.Rows)
                        {
                            cnt++;
                            var tvslCd = dr["TVSLCD"].ToString();
                            //var vslCd = GetVesselCdByTvslCd(conn, tvslCd);
                            //if (IsNullOrEmptyChar(vslCd)) continue;

                            var tVoy = dr["TVOYNO"].ToString();
                            if (IsNullOrEmptyChar(tVoy)) continue;
                            var portScheduleId = "";
                            var impVoy = "";
                            var expVoy = "";

                            if (!GetVoyageByTvoy(conn, tvslCd, tVoy, out portScheduleId, out impVoy, out expVoy))
                            {
                                continue;
                            }

                            var bookingid = "";
                            var bookingNo = dr["BOOKNO"].ToString();

                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} where {Utility.ToStrSqlColumn("VESSEL_CD")} = {tvslCd.ToSqlStr()} and  {Utility.ToStrSqlColumn("REMARKS")} = {tVoy.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) continue;
                                    portScheduleId = reader["PORT_SCHEDULE_ID"].ToString();
                                    expVoy = reader["EXP_VOYAGE_NO"].ToString();
                                }
                            }
                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MST_BOOKING")} where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} and  {Utility.ToStrSqlColumn("BOOKING_NO")} = {bookingNo.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) continue;
                                    bookingid = reader["BOOKING_ID"].ToString();
                                }
                            }

                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb = new StringBuilder();
                                var sbWhere = new StringBuilder();

                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")}={dr["SIZECD"].ToString().ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")}={dr["TYPECD"].ToString().ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")}={dr["HEIGHTCD"].ToString().ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='ConvertTool',");
                                sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}=NOW()");

                                sbWhere.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId}");
                                sbWhere.Append($" and {Utility.ToStrSqlColumn("BOOKING_ID")} = {bookingid}");

                                _strSql = $"update {Utility.ToStrSqlTable("MST_CONTAINER")} set {sb.ToString()} where {sbWhere.ToString()}";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }

                            var nowPer = (cnt * 100) / ttlCnt;
                            if (per != nowPer)
                            {
                                per = nowPer;
                                label1.Text = $"{dispLabel}[3/3] {per}%";
                                this.Refresh();
                            }
                        }
                    }
                }
                mdbConn.Close();
            }
        }

        private void ImportBlContainer(NpgsqlConnection conn)
        {
            var dispLabel = label1.Text;
            var fileNm = "Rokko.accdb";
            var fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            string filePath = Path.Combine(fileDir, fileNm);
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"{filePath}''は存在しません。");
                return;
            }

            var connectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            using (var mdbConn = new OleDbConnection(connectionString))
            {
                mdbConn.Open();
                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    //_strSql = $"select * from BLCONT1 where ETRMCD = 'ROKKO' and BLNO <> '' and BLNO is not null ";
                    //【RedmineNO4380】移行プログラム不具合_BLDATA1.DEL ⇒ MST_CONTAINER.DELIVERYのため「BD.DEL」も出力する。
                    _strSql = $"select BC.*,BD.CRGCOPE,BD.DEL from BLCONT1 BC inner join BLDATA1 BD on BC.TVSLCD=BD.TVSLCD and BC.TVOYNO=BD.TVOYNO and BC.BLNO=BD.BLNO where BC.ETRMCD = 'ROKKO' and BC.BLNO <> '' and BC.BLNO is not null ";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var dataTable = new DataTable();
                        // 実行
                        dataAdapter.Fill(dataTable);

                        var cnt = 0;
                        var ttlCnt = dataTable.Rows.Count;
                        var per = 0;
                        // 取得結果表示
                        foreach (DataRow dr in dataTable.Rows)
                        {
                            cnt++;
                            var tvslCd = dr["TVSLCD"].ToString();
                            //var vslCd = GetVesselCdByTvslCd(conn, tvslCd);
                            //if (IsNullOrEmptyChar(vslCd)) continue;

                            var tVoy = dr["TVOYNO"].ToString();
                            if (IsNullOrEmptyChar(tVoy)) continue;
                            var portScheduleId = "";
                            var impVoy = "";
                            var expVoy = "";

                            if (!GetVoyageByTvoy(conn, tvslCd, tVoy, out portScheduleId, out impVoy, out expVoy))
                            {
                                continue;
                            }

                            var blid = "";
                            var blNo = dr["BLNO"].ToString();
                            var opeCd = dr["CRGCOPE"].ToString();
                            blNo = ConvertBlShipper(blNo, opeCd);
                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} where {Utility.ToStrSqlColumn("VESSEL_CD")} = {tvslCd.ToSqlStr()} and  {Utility.ToStrSqlColumn("REMARKS")} = {tVoy.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) continue;
                                    portScheduleId = reader["PORT_SCHEDULE_ID"].ToString();
                                    impVoy = reader["IMP_VOYAGE_NO"].ToString();
                                }
                            }
                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MST_BL")} where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} and  {Utility.ToStrSqlColumn("BL_NO")} = {blNo.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) continue;
                                    blid = reader["BL_ID"].ToString();
                                }
                            }

                            var cntrNo = dr["VANNO"].ToString();
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();

                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                sb2.Append($"{cntrNo.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                sb2.Append($"{portScheduleId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("BL_ID")},");
                                sb2.Append($"{blid},");
                                sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                                sb2.Append($"1,");
                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                sb2.Append($"'ROKKO',");
                                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                sb2.Append($"{tvslCd.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")},");
                                sb2.Append($"{impVoy.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                                sb2.Append($"{dr["SIZECD"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                                sb2.Append($"{dr["TYPECD"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                                sb2.Append($"{dr["HEIGHTCD"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                                sb2.Append($"{dr["FE"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CARGO_WEIGHT")},");
                                sb2.Append($"{dr["CWT"].ToString()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("SEAL1")},");
                                sb2.Append($"{dr["SEALNO"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")},");
                                sb2.Append($"'IMRV',");
                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                //【RedmineNO4380】移行プログラム不具合_BLDATA1.DEL ⇒ MST_CONTAINER.DELIVERYのため追加
                                sb1.Append($"{Utility.ToStrSqlColumn("DELIVERY")},");
                                sb2.Append($"{dr["DEL"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'ConvertTool',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"NOW()");

                                _strSql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }

                            var cntrId = 0;
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;
                                var sb = new StringBuilder();

                                sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                                sb.Append($"where ");
                                sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")} = {cntrNo.ToSqlStr()} ");
                                sb.Append($"and {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} ");
                                sb.Append($"and {Utility.ToStrSqlColumn("BL_ID")} = {blid} ");
                                sb.Append($"order by {Utility.ToStrSqlColumn("CREATE_DT")} desc");

                                _strSql = sb.ToString();
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        cntrId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                                    }
                                }
                            }
                            if (cntrId > 0)
                            {
                                using (var cmd = new NpgsqlCommand())
                                {
                                    cmd.Connection = conn;

                                    var sb1 = new StringBuilder();
                                    var sb2 = new StringBuilder();

                                    sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                    sb2.Append($"{portScheduleId},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                                    sb2.Append($"{cntrId},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                    sb2.Append($"{cntrNo.ToSqlStr()},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("BL_ID")},");
                                    sb2.Append($"{blid},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                    sb2.Append($"{blNo.ToSqlStr()},");
                                    sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                                    sb2.Append($"{1},");

                                    sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                    sb2.Append($"0,");
                                    sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                    sb2.Append($"'ConvertTool',");
                                    sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                    sb2.Append($"NOW()");

                                    _strSql = $"insert into {Utility.ToStrSqlTable("MST_PERMISSION")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                    cmd.CommandText = _strSql;
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            var nowPer = (cnt * 100) / ttlCnt;
                            if (per != nowPer)
                            {
                                per = nowPer;
                                label1.Text = $"{dispLabel}[1/2] {per}%";
                                this.Refresh();
                            }
                        }
                    }

                    label1.Text = $"{dispLabel}[2/2] 0%";
                    _strSql = $"select * from BLDATA1 where ETRMCD = 'ROKKO' and BLNO <> '' and BLNO is not null ";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var dataTable = new DataTable();
                        // 実行
                        dataAdapter.Fill(dataTable);

                        var cnt = 0;
                        var ttlCnt = dataTable.Rows.Count;
                        var per = 0;
                        // 取得結果表示
                        foreach (DataRow dr in dataTable.Rows)
                        {
                            cnt++;
                            var tvslCd = dr["TVSLCD"].ToString();
                            //var vslCd = GetVesselCdByTvslCd(conn, tvslCd);
                            //if (IsNullOrEmptyChar(vslCd)) continue;

                            var tVoy = dr["TVOYNO"].ToString();
                            if (IsNullOrEmptyChar(tVoy)) continue;
                            var portScheduleId = "";
                            var impVoy = "";
                            var expVoy = "";

                            if (!GetVoyageByTvoy(conn, tvslCd, tVoy, out portScheduleId, out impVoy, out expVoy))
                            {
                                continue;
                            }

                            var blid = "";
                            var blNo = dr["BLNO"].ToString();

                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} where {Utility.ToStrSqlColumn("VESSEL_CD")} = {tvslCd.ToSqlStr()} and  {Utility.ToStrSqlColumn("REMARKS")} = {tVoy.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) continue;
                                    portScheduleId = reader["PORT_SCHEDULE_ID"].ToString();
                                    impVoy = reader["IMP_VOYAGE_NO"].ToString();
                                }
                            }
                            using (var cmd = new NpgsqlCommand())
                            {
                                _strSql = $"select * from {Utility.ToStrSqlTable("MST_BL")} where {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId} and  {Utility.ToStrSqlColumn("BL_NO")} = {blNo.ToSqlStr()}";
                                cmd.Connection = conn;
                                cmd.CommandText = _strSql;

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) continue;
                                    blid = reader["BL_ID"].ToString();
                                }
                            }

                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb = new StringBuilder();
                                var sbWhere = new StringBuilder();

                                //ROUTES_CD
                                //DEPARTURE
                                sb.Append($"{Utility.ToStrSqlColumn("POL")}={dr["POL"].ToString().ToSqlStr()},");
                                sb.Append($"{Utility.ToStrSqlColumn("POD")}={dr["POD"].ToString().ToSqlStr()},");
                                //PLACARD_NO
                                //OPERATOR_NM_JPN
                                sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")}={dr["CRGCOPE"].ToString().ToSqlStr()},");
                                //SHIPPING_NM_JPN
                                //CARRIER_JP
                                //MOVEMENT
                                //sb.Append($"{Utility.ToStrSqlColumn("TRANSPORTATION_DESTINATION")}={dr["FDESTCD"].ToString().ToSqlStr()},");
                                //YARD_LOCATION
                                //sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}={dr["RETPCD"].ToString().ToSqlStr()},");
                                //RETURN_PREPLACE
                                //FINAL_DESTINATION_CD
                                //DEST_NM
                                //MOVEMENT_PLACE_CD
                                //LD_CY
                                //BERTH_CD
                                //MANAGEMENT_FLG
                                //PACKAGE_CD
                                //PACKAGE_NM
                                //OVER_WIDE_LEFT
                                //OVER_WIDE_RIGHT
                                //OVER_LENGTH_FRONT
                                //OVER_LENGTH_AFTER
                                //OVER_TOP
                                //OVER_SIZE_FLG
                                //REF_FLG
                                //SET_REEFER_TEMP
                                //SET_REEFER_UNIT
                                //CURRENT_REEFER_TEMP
                                //CURRENT_REEFER_UNIT
                                //POWER_PLUG
                                //PACKUNIT_ID
                                //SP_VAN_FLG
                                //AS_DRY_FLG
                                //IDNOTIFY_NO
                                //FTD_FLG
                                //FTD_SEAL
                                //PTI_DATE
                                //PLUG_RMK
                                //PLUG_TIME
                                //LCL_FCL
                                //REMARKS
                                //PTI
                                //GATE_REMARK
                                //CONTAINER_REMARK
                                //CHART_FLG
                                //CHART_TAKEOFF
                                //VENTILATOR_OPENING_DIV
                                //AMOUNT_OF_VENTILATION
                                //RANK_CD
                                //SPECIAL_REMARKS_CD
                                //PRECOOL
                                //VAN_FLG
                                //HS_CD
                                //BL_DIVISION
                                //DANGER_FLG
                                //DANGER_IMDG1
                                //DANGER_IMDG2
                                //DANGER_IMDG3
                                //DANGER_IMDG4
                                //DANGER_IMDG5
                                //DANGER_UN1
                                //DANGER_UN2
                                //DANGER_UN3
                                //DANGER_UN4
                                //DANGER_UN5
                                //SEAL_MODIFY_FLG
                                //SEAL1
                                //SEAL2
                                //SEAL3
                                //SEAL4
                                //SEAL5
                                //SEAL6
                                //RESEAL1
                                //RESEAL2
                                //RESEAL3
                                //RESEAL4
                                //RESEAL5
                                //RESEAL6
                                //RESEAL_REASON1
                                //RESEAL_REASON2
                                //RESEAL_REASON3
                                //RESEAL_REASON4
                                //RESEAL_REASON5
                                //RESEAL_REASON6
                                //HAND_OVER_SEAL_NO1
                                //HAND_OVER_SEAL_NO2
                                //HAND_OVER_SEAL_NO3
                                //ADMINISTRATOR_CHANGE
                                //INVENTORY_STATUS
                                //PICKUP_PLACE_CD
                                //PRE_EMPLACEMENT_DATE
                                //VENT_OPEN_RATE
                                //REEXPORT_PERMISSION_DATE
                                //REEXPORT_PERMISSION_NO
                                //REEXPORT_PERMISSION_OPERATOR_CD
                                //FACTS_OF_DOMESTIC_TRANSPORT_EXISTS
                                //LIST_NO
                                //IS_SOC
                                sb.Append($"{Utility.ToStrSqlColumn("DELIVERY")}={dr["DEL"].ToString().ToSqlStr()},");

                                sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='ConvertTool',");
                                sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}=NOW()");

                                sbWhere.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId}");
                                sbWhere.Append($" and {Utility.ToStrSqlColumn("BL_ID")} = {blid}");

                                _strSql = $"update {Utility.ToStrSqlTable("MST_CONTAINER")} set {sb.ToString()} where {sbWhere.ToString()}";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                            }

                            var nowPer = (cnt * 100) / ttlCnt;
                            if (per != nowPer)
                            {
                                per = nowPer;
                                label1.Text = $"{dispLabel}[2/2] {per}%";
                                this.Refresh();
                            }
                        }
                    }
                }
                mdbConn.Close();
            }
        }

        private void ImportMsmContainer(NpgsqlConnection conn)
        {
            var dispLabel = label1.Text;
            var strSqlList = new List<string>();
            using (var cmd = new NpgsqlCommand())
            {
                _strSql = $"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} order by \"CONTAINER_NO\"";
                cmd.Connection = conn;
                cmd.CommandText = _strSql;
                var cntrNoBk = "";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var cntrNo = reader["CONTAINER_NO"].ToString();
                        if (cntrNo == cntrNoBk)
                        {
                            continue;
                        }
                        cntrNoBk = cntrNo;

                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();

                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                        sb2.Append($"{cntrNo.ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE_CD")},");
                        sb2.Append($"{reader["CONTAINER_SIZE"].ToString().ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE_CD")},");
                        sb2.Append($"{reader["CONTAINER_TYPE"].ToString().ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT_CD")},");
                        sb2.Append($"{reader["CONTAINER_HEIGHT"].ToString().ToSqlStr()},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'ConvertTool',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"NOW()");

                        _strSql = $"insert into {Utility.ToStrSqlTable("MSM_CONTAINERS")} ({sb1.ToString()}) values ({sb2.ToString()})";

                        strSqlList.Add(_strSql);
                    }
                }
            }
            using (var cmd = new NpgsqlCommand())
            {
                cmd.Connection = conn;

                foreach (var strSql in strSqlList)
                {
                    _strSql = strSql;
                    cmd.CommandText = _strSql;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private string GetContainerInfoId(NpgsqlConnection conn, string cntrNo, string portScheduleId)
        {
            var cntrId = "";
            using (var cmd = new NpgsqlCommand())
            {
                _strSql = $"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} where {Utility.ToStrSqlColumn("CONTAINER_NO")} = {cntrNo.ToSqlStr()} and  {Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId.ToSqlStr()} order by  {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} desc";
                cmd.Connection = conn;
                cmd.CommandText = _strSql;

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return "";
                    cntrId = reader["CONTAINER_INFO_ID"].ToString();
                }
            }
            return cntrId;
        }

        private bool UpdateInventoryStatus(NpgsqlConnection conn, string cntrNo, string tvslCd, string tVoy)
        {
            var blId = "";
            var bookingId = "";
            var inventoryStatus = "";
            var cntrId = "";
            using (var cmd = new NpgsqlCommand())
            {
                _strSql = $"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} where {Utility.ToStrSqlColumn("CONTAINER_NO")} = {cntrNo.ToSqlStr()} and {Utility.ToStrSqlColumn("VESSEL_CD")} = {tvslCd.ToSqlStr()} and {Utility.ToStrSqlColumn("VOYAGE_NO")} = {tVoy.ToSqlStr()} order by  {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} asc";
                cmd.Connection = conn;
                cmd.CommandText = _strSql;

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    blId = reader["BL_ID"].ToString();
                    bookingId = reader["BOOKING_ID"].ToString();
                    inventoryStatus = reader["INVENTORY_STATUS"].ToString();
                    cntrId = reader["CONTAINER_INFO_ID"].ToString();
                }
            }

            using (var cmdUpdate = new NpgsqlCommand())
            {
                var sb = new StringBuilder();
                sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                if (!string.IsNullOrWhiteSpace(blId))
                {
                    sb.Append($"set {Utility.ToStrSqlColumn("INVENTORY_STATUS")} = {"'IMRV'"}, ");
                }
                else if (!string.IsNullOrWhiteSpace(bookingId))
                {
                    sb.Append($"set {Utility.ToStrSqlColumn("INVENTORY_STATUS")} = NULL, ");
                }
                sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0, ");
                sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='ConvertTool', ");
                sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}=NOW() ");
                sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {cntrId}");

                _strSql = sb.ToString();
                cmdUpdate.Connection = conn;
                cmdUpdate.CommandText = _strSql;

                cmdUpdate.ExecuteNonQuery();
            }

            return true;
        }

        private string GetContainerInfoIdByInvSts(NpgsqlConnection conn, string cntrNo, string InventryStatus)
        {
            var cntrId = "";
            using (var cmd = new NpgsqlCommand())
            {
                _strSql = $"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {cntrNo.ToSqlStr()} and  {Utility.ToStrSqlColumn("INVENTORY_STATUS")} = {InventryStatus.ToSqlStr()} ";
                cmd.Connection = conn;
                cmd.CommandText = _strSql;

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return "";
                    cntrId = reader["CONTAINER_INFO_ID"].ToString();
                }
            }
            return cntrId;
        }

        private string GetLastContainerInfoId(NpgsqlConnection conn, string cntrNo)
        {
            var cntrId = "";
            using (var cmd = new NpgsqlCommand())
            {
                _strSql = $"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} where {Utility.ToStrSqlColumn("CONTAINER_NO")} = {cntrNo.ToSqlStr()} order by  {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} desc";
                cmd.Connection = conn;
                cmd.CommandText = _strSql;

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return "";
                    cntrId = reader["CONTAINER_INFO_ID"].ToString();
                }
            }
            return cntrId;
        }

        private string CreateContainerInfo(NpgsqlConnection conn, string cntrNo)
        {
            using (var cmd = new NpgsqlCommand())
            {
                cmd.Connection = conn;

                var sb1 = new StringBuilder();
                var sb2 = new StringBuilder();

                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                sb2.Append($"{cntrNo.ToSqlStr()},");
                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                sb2.Append($"'ROKKO',");
                sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                sb2.Append($"0,");
                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                sb2.Append($"0,");
                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                sb2.Append($"'ConvertTool',");
                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                sb2.Append($"NOW()");

                _strSql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                cmd.CommandText = _strSql;
                cmd.ExecuteNonQuery();
            }

            return GetLastContainerInfoId(conn, cntrNo);
        }

        private bool CreatePortSchedule(NpgsqlConnection conn, string tvslCd, string tVoy, string eta)
        {
            using (var cmd = new NpgsqlCommand())
            {
                cmd.Connection = conn;

                var sb1 = new StringBuilder();
                var sb2 = new StringBuilder();

                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                sb2.Append($"{tvslCd.ToSqlStr()},");
                sb1.Append($"{Utility.ToStrSqlColumn("IMP_VOYAGE_NO")},");
                sb2.Append($"{tVoy.ToSqlStr()},");
                sb1.Append($"{Utility.ToStrSqlColumn("EXP_VOYAGE_NO")},");
                sb2.Append($"{tVoy.ToSqlStr()},");
                sb1.Append($"{Utility.ToStrSqlColumn("REMARKS")},");
                sb2.Append($"{tVoy.ToSqlStr()},");
                sb1.Append($"{Utility.ToStrSqlColumn("ETA")},");
                sb2.Append($"{eta.ToSqlStrDateTime()},");
                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                sb2.Append($"'ROKKO',");
                //sb1.Append($"{Utility.ToStrSqlColumn("PORT_OF_CALL_CD")},");
                //sb2.Append($"'JPUKB',");

                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                sb2.Append($"0,");
                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                sb2.Append($"'ConvertTool',");
                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                sb2.Append($"NOW()");

                _strSql = $"insert into {Utility.ToStrSqlTable("MST_PORTSCHEDULE")} ({sb1.ToString()}) values ({sb2.ToString()})";
                cmd.CommandText = _strSql;
                cmd.ExecuteNonQuery();
            }

            return true;
        }


        private void ImportYotWorkSchedule(NpgsqlConnection conn, string fileNm)
        {
            var dispLabel = label1.Text;
            var fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            string filePath = Path.Combine(fileDir, fileNm);
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"{filePath}''は存在しません。");
                return;
            }

            var connectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            List<List<string>> twoDList1 = new List<List<string>>();
            List<List<string>> twoDList3 = new List<List<string>>();
            using (var mdbConn = new OleDbConnection(connectionString))
            {
                mdbConn.Open();

                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    _strSql = $"select * from INVENTORY1 where ETRMCD = 'ROKKO' and CTNOPE NOT IN ('YML') order by VANNO";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var inventoryAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var inventoryTable = new DataTable();
                        inventoryAdapter.Fill(inventoryTable);

                        foreach (var row in inventoryTable.AsEnumerable())
                        {
                            string vanno = row.Field<string>("VANNO") ?? "";

                            twoDList1.Add(new List<string>
                            {
                                vanno,
                                row.Field<string>("ICVSLCD") ?? "",
                                row.Field<string>("ICVOYNO") ?? ""
                            });
                            twoDList1.Add(new List<string>
                            {
                                vanno,
                                row.Field<string>("XCVSLCD") ?? "",
                                row.Field<string>("XCVOYNO") ?? ""
                            });
                        }
                    }
                    mdbConn.Close();
                }

                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    _strSql = $"select * from INVENTORY1 where ETRMCD = 'ROKKO' and STATUSCD = 'OF' and CTNOPE = 'WHL'  order by VANNO";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var inventoryAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var inventoryTable = new DataTable();
                        inventoryAdapter.Fill(inventoryTable);

                        foreach (var row in inventoryTable.AsEnumerable())
                        {
                            string vanno = row.Field<string>("VANNO") ?? "";

                            twoDList3.Add(new List<string>
                            {
                                vanno,
                                row.Field<string>("ICVSLCD") ?? "",
                                row.Field<string>("ICVOYNO") ?? ""
                            });
                        }
                    }
                    mdbConn.Close();
                }

                mdbConn.Open();
                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;
                    for (var y = 21; y < 26; y++)
                    {
                        for (var m = 1; m <= 12; m++)
                        {
                            var txtYear = $"20{y.ToString("00")}";
                            var txtMonth = m.ToString("00");
                            label1.Text = $"{dispLabel} {txtYear}/{txtMonth}";
                            this.Refresh();
                            var endDayTime = "99999999";
                            //if (txtYear == "2023" && txtMonth == "11")
                            //{
                            //    endDayTime = "18119999";
                            //}
                            //else if (txtYear == "2023" && txtMonth == "12")
                            //{
                            //    continue;
                            //}

                            _strSql = $"select * from HISTORY1 where ETRMCD = 'ROKKO' and HISDATE between '{txtYear}{txtMonth}00000000' and '{txtYear}{txtMonth}{endDayTime}' order by HISDATE ";
                            mdbCmd.CommandText = _strSql;
                            mdbCmd.Parameters.Clear();

                            using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                            {
                                var dataTable = new DataTable();
                                var resultList = new List<(string CntrNo, string TvslCd, string TVoy)>();
                                // 実行
                                dataAdapter.Fill(dataTable);

                                var cnt = 0;
                                var ttlCnt = dataTable.Rows.Count;
                                var per = 0;
                                // 取得結果表示
                                foreach (DataRow dr in dataTable.Rows)
                                {
                                    cnt++;
                                    var cntrNo = dr["VANNO"].ToString();
                                    //if (cntrNo == "TGBU7712384")
                                    //{
                                    //    var a = 0;
                                    //}
                                    var cntrId = "";
                                    var tvslCd = dr["TVSLCD"].ToString();
                                    //var vslCd = GetVesselCdByTvslCd(conn, tvslCd);
                                    //if (IsNullOrEmptyChar(vslCd))
                                    //{
                                    //    vslCd = tvslCd;
                                    //}
                                    var tVoy = dr["TVOYNO"].ToString();
                                    var portScheduleId = "";
                                    var impVoy = "";
                                    var expVoy = "";
                                    var ldel = dr["LDELETE"].ToString();
                                    var maruFlg = dr["MARUFLG"].ToString() == "Y" ? 1 : 0;
                                    var statusCd = dr["STATUSCD"].ToString();
                                    var ctnope = dr["CTNOPE"].ToString();

                                    List<List<string>> twoDList2 = new List<List<string>>();
                                    twoDList2.Add(new List<string>
                                    {
                                        dr["VANNO"].ToString() ?? "",
                                        dr["TVSLCD"].ToString() ?? "",
                                        dr["TVOYNO"].ToString() ?? ""
                                    });

                                    if (tvslCd.IsNullOrWhiteSpaceMdb() || tVoy.IsNullOrWhiteSpaceMdb())
                                    { //回送
                                        cntrId = GetLastContainerInfoId(conn, cntrNo);
                                        if (string.IsNullOrWhiteSpace(cntrId) || cntrId == "0")
                                        {
                                            cntrId = CreateContainerInfo(conn, cntrNo);
                                        }
                                    }
                                    else if (!GetVoyageByTvoy(conn, tvslCd, tVoy, out portScheduleId, out impVoy, out expVoy))
                                    {
                                        //continue;
                                    }
                                    if (string.IsNullOrWhiteSpace(portScheduleId))
                                    {
                                        // ダミー入港予定を生成する
                                        if (!tvslCd.IsNullOrWhiteSpaceMdb() && !tVoy.IsNullOrWhiteSpaceMdb())
                                        {
                                            CreatePortSchedule(conn, tvslCd, tVoy, dr["HISDATE"].ToString());
                                            GetVoyageByTvoy(conn, tvslCd, tVoy, out portScheduleId, out impVoy, out expVoy);
                                        }
                                    }
                                    else
                                    {
                                        cntrId = GetContainerInfoId(conn, cntrNo, portScheduleId);
                                    }
                                    if (string.IsNullOrWhiteSpace(cntrId))
                                    {
                                        cntrId = CreateContainerInfo(conn, cntrNo);
                                        if (string.IsNullOrWhiteSpace(cntrId))
                                        {
                                            continue;
                                        }
                                    }

                                    if (resultList.Any(item => item.CntrNo == cntrNo && item.TvslCd == tvslCd && item.TVoy == tVoy))
                                        continue;

                                    if (ldel == "1")
                                    {
                                        resultList.Add((cntrNo, tvslCd, tVoy));
                                        UpdateInventoryStatus(conn, cntrNo, tvslCd, tVoy);
                                        continue;
                                    }

                                    if (ctnope == "WHL" && statusCd == "RX")
                                        continue;

                                    if (ctnope != "YML")
                                    {
                                        if (twoDList2.Any(pair2 => !twoDList1.Any(pair1 => pair1.SequenceEqual(pair2))))
                                            continue;
                                        else if (ctnope == "STM" && statusCd == "FC")
                                        {
                                            if (twoDList2.Any(pair2 => twoDList1.Any(pair1 => pair1.SequenceEqual(pair2))))
                                                continue;
                                        }
                                        else if (ctnope == "WHL" && statusCd == "DF")
                                        {
                                            if (twoDList2.Any(pair2 => twoDList3.Any(pair3 => pair3.SequenceEqual(pair2))))
                                                continue;
                                        }
                                        else if (ctnope == "WHL" && (statusCd == "FC" || statusCd == "FL"))
                                        {
                                            if (twoDList2.Any(pair2 => twoDList1.Any(pair1 => pair1.SequenceEqual(pair2))))
                                                continue;
                                        }
                                    }

                                    var opeCd = "";
                                    var agencyCd = "";
                                    var impOrExp = 0;
                                    var inOut = 0;
                                    switch (statusCd)
                                    {
                                        case "DF":
                                        case "DE":
                                            agencyCd = "VP";
                                            impOrExp = 1;
                                            opeCd = "DS";
                                            inOut = 1;
                                            break;
                                        case "OF":
                                        case "OE":
                                        case "OEP":
                                            agencyCd = "VP";
                                            impOrExp = 2;
                                            opeCd = "LD";
                                            inOut = 2;
                                            break;
                                        case "ES":
                                        case "EP":
                                            agencyCd = "GT";
                                            impOrExp = 2;
                                            opeCd = "VO";
                                            inOut = 2;
                                            break;
                                        case "CR":
                                        case "ESE":
                                        case "TE":
                                        case "TL":
                                            agencyCd = "GT";
                                            impOrExp = 0;
                                            opeCd = "VO";
                                            inOut = 2;
                                            break;
                                        case "EA":
                                            agencyCd = "GT";
                                            impOrExp = 1;
                                            opeCd = "VI";
                                            inOut = 1;
                                            break;
                                        case "EAL":
                                        case "EAS":
                                        case "RE":
                                        case "DEP":
                                            agencyCd = "GT";
                                            impOrExp = 0;
                                            opeCd = "VI";
                                            inOut = 1;
                                            break;
                                        case "ECE":
                                        case "FCE":
                                        case "FC":
                                        case "FP":
                                        case "TI":
                                            agencyCd = "GT";
                                            impOrExp = 1;
                                            opeCd = "IO";
                                            inOut = 2;
                                            break;
                                        case "RI":
                                            agencyCd = "GT";
                                            impOrExp = 1;
                                            opeCd = "II";
                                            inOut = 1;
                                            break;
                                        case "TX":
                                            agencyCd = "GT";
                                            impOrExp = 2;
                                            opeCd = "EO";
                                            inOut = 2;
                                            break;
                                        case "ELS":
                                        case "FLS":
                                        case "FL":
                                        case "RX":
                                            agencyCd = "GT";
                                            impOrExp = 2;
                                            opeCd = "EI";
                                            inOut = 1;
                                            break;
                                        default:
                                            break;
                                    }

                                    var fe = dr["FE"].ToString();
                                    var inventoryStatus = GetInventoryStatus(opeCd, impOrExp, fe, statusCd);
                                    var blNo = ConvertBlShipper(dr["BLNOMEMO"].ToString(), dr["CTNOPE"].ToString());

                                    var blId = 0;

                                    if (!blNo.IsNullOrWhiteSpaceMdb())
                                    {
                                        blId = GetBlId(blNo, conn);

                                        if (blId == 0)
                                        {
                                            using (var cmd = new NpgsqlCommand())
                                            {
                                                cmd.Connection = conn;

                                                var sb1 = new StringBuilder();
                                                var sb2 = new StringBuilder();
                                                sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                                sb2.Append($"{blNo.ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                                sb2.Append($"'ROKKO',");
                                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                                sb2.Append($"{dr["CTNOPE"].ToString().ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("POR")},");
                                                sb2.Append($"{dr["POR"].ToString().ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("POL")},");
                                                sb2.Append($"{dr["POL"].ToString().ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                                                sb2.Append($"{dr["POD1"].ToString().ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("FINAL_DESTINATION_CD")},");
                                                sb2.Append($"{dr["DEL"].ToString().ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("CONSIGNEE_NM")},");
                                                sb2.Append($"{dr["CONMEMO"].ToString().ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("COMMODITY_NM_ENG")},");
                                                sb2.Append($"{dr["COMMODITY"].ToString().ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("COMMODITY_NM_JPN")},");
                                                sb2.Append($"{dr["COMMODITY"].ToString().ToSqlStr()},");

                                                if (!portScheduleId.IsNullOrWhiteSpaceMdb())
                                                {
                                                    sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                                    sb2.Append($"{portScheduleId},");
                                                }

                                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                                sb2.Append($"0,");
                                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                                sb2.Append($"'ConvertTool',");
                                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                                sb2.Append($"NOW()");

                                                _strSql = $"insert into {Utility.ToStrSqlTable("MST_BL")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                                cmd.CommandText = _strSql;
                                                cmd.ExecuteNonQuery();
                                            }

                                            blId = GetBlId(blNo, conn);
                                        }
                                    }

                                    using (var cmd = new NpgsqlCommand())
                                    {
                                        cmd.Connection = conn;

                                        var sb1 = new StringBuilder();
                                        var sb2 = new StringBuilder();

                                        sb1.Append($"{Utility.ToStrSqlColumn("REQUESTING_AGENCY_CD")},");
                                        sb2.Append($"{agencyCd.ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATION_CD")},");
                                        sb2.Append($"{opeCd.ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_PRIORITY")},");
                                        sb2.Append($"2,");
                                        sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                        sb2.Append($"'ROKKO',");
                                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_STATE_CD")},");
                                        sb2.Append($"3,");
                                        sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                                        sb2.Append($"{tvslCd.ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("DS_VOYAGE_NO")},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("LD_VOYAGE_NO")},");
                                        if (impOrExp != 2)
                                        {
                                            sb2.Append($"{impVoy.ToSqlStr()},");
                                        }
                                        else
                                        {
                                            sb2.Append($"' ',");
                                        }
                                        if (impOrExp != 1)
                                        {
                                            sb2.Append($"{expVoy.ToSqlStr()},");
                                        }
                                        else
                                        {
                                            sb2.Append($"' ',");
                                        }
                                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                                        sb2.Append($"{cntrId},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                        sb2.Append($"{cntrNo.ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                                        sb2.Append($"{dr["SIZECD"].ToString().ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                                        sb2.Append($"{dr["TYPECD"].ToString().ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                                        sb2.Append($"{dr["HEIGHTCD"].ToString().ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                                        sb2.Append($"{dr["CGWT"].ToString().ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                                        sb2.Append($"{fe.ToSqlStr()},");

                                        sb1.Append($"{Utility.ToStrSqlColumn("WORK_END_DT")},");
                                        var tmp = dr["HISDATE"].ToString();
                                        sb2.Append($"{tmp.ToSqlStrDateTime()},");
                                        if (inOut == 1)
                                        {
                                            sb1.Append($"{Utility.ToStrSqlColumn("LOCATION_TO")},");
                                        }
                                        else
                                        {
                                            sb1.Append($"{Utility.ToStrSqlColumn("LOCATION_FROM")},");
                                        }
                                        var loc = dr["SYARDCD"].ToString();
                                        if (loc == "C14") { loc = "C16"; } //移行を機にC14をC16に変更
                                        else if (loc == "IHA") { loc = "Y01"; }

                                        sb2.Append($"{loc.ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("BERTH_CD")},");
                                        sb2.Append($"{loc.ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                                        sb2.Append($"{dr["BOOKMEMO"].ToString().ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                                        sb2.Append($"{blNo.ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                                        sb2.Append($"{dr["POD1"].ToString().ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("TERMINAL_CD")},");
                                        sb2.Append($"{loc.ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")},");
                                        sb2.Append($"{inventoryStatus.ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("PREVIOUS_TERMINAL_CD")},");
                                        sb2.Append($"{dr["POOCD"].ToString().ToSqlStr()},");
                                        sb1.Append($"{Utility.ToStrSqlColumn("NEXT_TERMINAL_CD")},");
                                        sb2.Append($"{dr["PDEST"].ToString().ToSqlStr()},");

                                        var buff = dr["SETTEMP"].ToString();
                                        if (!buff.IsNullOrWhiteSpaceMdb())
                                        {
                                            sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                                            sb2.Append($"{buff.SubStr(1).TrimStart('+').ToSqlStr()},");
                                        }

                                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                        sb2.Append($"0,");
                                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                        sb2.Append($"'ConvertTool',");
                                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                        sb2.Append($"NOW()");

                                        _strSql = $"insert into {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                        cmd.CommandText = _strSql;
                                        cmd.ExecuteNonQuery();
                                    }

                                    using (var cmd = new NpgsqlCommand())
                                    {
                                        cmd.Connection = conn;

                                        var sb = new StringBuilder();
                                        sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                                        sb.Append($"set {Utility.ToStrSqlColumn("INVENTORY_STATUS")} = {inventoryStatus.ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")} = {dr["CGWT"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")} = {dr["FE"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")} = {dr["SIZECD"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")} = {dr["TYPECD"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")} = {dr["HEIGHTCD"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")} = {dr["CTNOPE"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("POD")} = {dr["POD1"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("POL")} = {dr["POL"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("TRANSPORTATION_DESTINATION")} = {dr["PDEST"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("IS_SOC")} = {dr["SOCFLG"].ToString() == "1"}, ");

                                        var delivery = dr["DEL"].ToString();
                                        if (!delivery.IsNullOrWhiteSpaceMdb())
                                            sb.Append($"{Utility.ToStrSqlColumn("DELIVERY")} = {delivery.ToSqlStr()}, ");

                                        sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_LEFT")} = {dr["OGAUGEL"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_RIGHT")} = {dr["OGAUGER"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_FRONT")} = {dr["OGAUGEF"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_AFTER")} = {dr["OGAUGEA"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("OVER_TOP")} = {dr["OGAUGEH"].ToString().ToSqlStr()}, ");

                                        var buff = dr["SETTEMP"].ToString();
                                        if (!buff.IsNullOrWhiteSpaceMdb())
                                        {
                                            sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")} = {buff.SubStr(1).TrimStart('+').ToSqlStr()}, ");
                                        }

                                        sb.Append($"{Utility.ToStrSqlColumn("AS_DRY_FLG")} = {(dr["ASDRYFLG"].ToString() == "Y" ? 1 : 0)}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("PTI_DATE")} = {dr["PTICDATE"].ToString().ToSqlStrDateTime()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("PTI")} = {dr["PTIOKFLG"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG1")} = {dr["IMDGCLS1"].ToString().ToSqlStr(3)}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG2")} = {dr["IMDGCLS2"].ToString().ToSqlStr(3)}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG3")} = {dr["IMDGCLS3"].ToString().ToSqlStr(3)}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG4")} = {dr["IMDGCLS4"].ToString().ToSqlStr(3)}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG5")} = {dr["IMDGCLS5"].ToString().ToSqlStr(3)}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN1")} = {dr["UNNO1"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN2")} = {dr["UNNO2"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN3")} = {dr["UNNO3"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN4")} = {dr["UNNO4"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN5")} = {dr["UNNO5"].ToString().ToSqlStr()}, ");

                                        if (!portScheduleId.IsNullOrWhiteSpaceMdb())
                                        {
                                            sb.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")} = {portScheduleId}, ");
                                            sb.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")} = {impOrExp}, ");
                                            sb.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")} = {tvslCd.ToSqlStr()}, ");
                                            if (impOrExp == 1)
                                            {
                                                sb.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")} = {impVoy?.ToSqlStr()}, ");
                                            }
                                            else if (impOrExp == 2)
                                            {
                                                sb.Append($"{Utility.ToStrSqlColumn("VOYAGE_NO")} = {expVoy?.ToSqlStr()}, ");
                                            }
                                        }

                                        sb.Append($"{Utility.ToStrSqlColumn("BL_ID")} = {blId}, ");

                                        if (statusCd == "FC")
                                        {
                                            var loc = dr["RETPCD"].ToString();
                                            var loc2 = dr["SYARDCD"].ToString();
                                            if (loc == "C14")
                                                loc = "C16";
                                            if (loc2 == "C14")
                                                loc2 = "C16";
                                            if (loc == "IHA")
                                                loc = "Y01";
                                            if (loc2 == "IHA")
                                                loc2 = "Y01";
                                            if (!loc.IsNullOrWhiteSpaceMdb() && loc != "KICT")
                                                sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")} = {loc.ToSqlStr()}, ");
                                            else
                                            {
                                                sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")} = {loc2.ToSqlStr()}, ");
                                            }
                                        }

                                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='ConvertTool',");
                                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}=NOW()");
                                        sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {cntrId}");

                                        _strSql = sb.ToString();
                                        cmd.CommandText = _strSql;
                                        cmd.ExecuteNonQuery();
                                    }

                                    if (GetMsmContainer(conn, cntrNo))
                                    {
                                        using (var cmd = new NpgsqlCommand())
                                        {
                                            cmd.Connection = conn;

                                            var sb = new StringBuilder();
                                            sb.Append($"update {Utility.ToStrSqlTable("MSM_CONTAINERS")} ");
                                            sb.Append($"set {Utility.ToStrSqlColumn("MARUKAN_FLG")} = {maruFlg}, ");

                                            sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                            sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='ConvertTool',");
                                            sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}=NOW()");
                                            sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_NO")} = {cntrNo.ToSqlStr()}");

                                            _strSql = sb.ToString();
                                            cmd.CommandText = _strSql;
                                            cmd.ExecuteNonQuery();
                                        }
                                    }

                                    //using (var cmd = new NpgsqlCommand())
                                    //{
                                    //    cmd.Connection = conn;

                                    //    var sb = new StringBuilder();
                                    //    sb.Append($"update {Utility.ToStrSqlTable("MST_PERMISSION")} ");
                                    //    sb.Append($"set ");
                                    //    sb.Append($"{Utility.ToStrSqlColumn("DS_LIST_DATE")}={dr["OLISTPDT"].ToString().ToSqlStrDateTime()},");
                                    //    sb.Append($"{Utility.ToStrSqlColumn("DS_LIST_NO")}={dr["OLISTPNO"].ToString().ToSqlStr()},");
                                    //    sb.Append($"{Utility.ToStrSqlColumn("LD_LIST_DATE")}={dr["TLISTPDT"].ToString().ToSqlStrDateTime()},");
                                    //    sb.Append($"{Utility.ToStrSqlColumn("LD_LIST_NO")}={dr["TLISTPNO"].ToString().ToSqlStr()},");
                                    //    sb.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_FROM")}={dr["REXPDTF"].ToString().ToSqlStrDateTime()},");
                                    //    sb.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_TO")}={dr["REXPDTT"].ToString().ToSqlStrDateTime()},");

                                    //    sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                    //    sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='ConvertTool',");
                                    //    sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}=NOW()");
                                    //    sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {cntrId}");

                                    //    _strSql = sb.ToString();
                                    //    cmd.CommandText = _strSql;
                                    //    cmd.ExecuteNonQuery();
                                    //}

                                    var nowPer = (cnt * 100) / ttlCnt;
                                    if (per != nowPer)
                                    {
                                        per = nowPer;
                                        label1.Text = $"{dispLabel} {txtYear}/{txtMonth} {per}%";
                                        Utility.WriteLog(label1.Text);
                                        this.Refresh();
                                    }
                                }
                            }
                        }
                    }
                }
                mdbConn.Close();
            }
        }

        private bool GetMsmContainer(NpgsqlConnection conn, string cntrNo)
        {
            var ret = false;
            try
            {
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_CONTAINERS")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                    sb.Append($"and {Utility.ToStrSqlColumn("CONTAINER_NO")} = {cntrNo.ToSqlStr()} ");

                    _strSql = sb.ToString();

                    cmd.Connection = conn;
                    cmd.CommandText = _strSql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            ret = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.WriteLog(ex.Message);
                Utility.WriteLog(ex.StackTrace);
                Utility.WriteLog(_strSql);
            }
            return ret;
        }

        private int GetBlId(string blNo, NpgsqlConnection conn)
        {
            using (var cmd = new NpgsqlCommand())
            {
                cmd.Connection = conn;
                var sb = new StringBuilder();

                sb.Append($"select * from {Utility.ToStrSqlTable("MST_BL")}");
                sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");
                sb.Append($"and {Utility.ToStrSqlColumn("BL_NO")} = {blNo.ToSqlStr()}");

                _strSql = sb.ToString();
                cmd.Connection = conn;
                cmd.CommandText = _strSql;

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return reader["BL_ID"].ToString().ToInt();
                }
            }
            return 0;
        }

        private string GetInventoryStatus(string opeCd, int impOrExp, string fe, string statusCd)
        {
            var inventoryStatus = "";
            switch (statusCd)
            {
                case "DF":
                    inventoryStatus = fe == "E" ? "IEDS" : "IFDS";
                    break;
                case "RI":
                    inventoryStatus = fe == "E" ? "IEGI" : "IFGI";
                    break;
                case "DE":
                    inventoryStatus = fe == "E" ? "IEDS" : "IFDS";
                    break;
                case "ECE":
                    if (fe == "F")
                    {
                        //空搬入搬出（管理外）なのでFは基本無いはず
                        Utility.WriteLog($"レアケースのステータスあり[{statusCd}][{fe}]");
                        inventoryStatus = "IFGE";
                    }
                    else
                    {
                        inventoryStatus = "IEGE";
                    }
                    break;
                case "FCE":
                    if (fe == "E")
                    {
                        //実入り搬入搬出（管理外）なのでEは基本無いはず
                        Utility.WriteLog($"レアケースのステータスあり[{statusCd}][{fe}]");
                        inventoryStatus = "IEGE";
                    }
                    else
                    {
                        inventoryStatus = "IFGE";
                    }
                    break;
                case "FC":
                    //荷主に向けて輸入搬出、空返却予定
                    inventoryStatus = fe == "E" ? "IEGO" : "IFGO";
                    break;
                case "FP":
                    //CFSに向けて輸入搬出、空返却予定
                    inventoryStatus = fe == "E" ? "IEGO" : "IFGO";
                    break;
                case "TI":
                    //別ヤードに向けて輸入搬出（管理外）
                    //荷主に向けた管理外「FCE」とは異なる
                    inventoryStatus = fe == "E" ? "IEGE" : "IFGE";
                    break;
                case "DEP":
                    //ゲートから搬入扱い
                    inventoryStatus = "IEDS";
                    break;
                case "EAL":
                    //リースバン？
                    inventoryStatus = fe == "E" ? "EEGI" : "EFGI";
                    break;
                case "EAS":
                    //荷主から
                    if (fe == "F")
                    {
                        //管理外からの空返却なのでFは基本無いはず
                        Utility.WriteLog($"レアケースのステータスあり[{statusCd}][{fe}]");
                        inventoryStatus = "IFGI";
                    }
                    else
                    {
                        inventoryStatus = "IEGI";
                    }
                    break;
                case "EA":
                    //管理内(荷主かCFS)からの空返却
                    if (fe == "F")
                    {
                        //空返却なのでFは基本無いはず
                        Utility.WriteLog($"レアケースのステータスあり[{statusCd}][{fe}]");
                        inventoryStatus = "IFGI";
                    }
                    else
                    {
                        inventoryStatus = "IEGI";
                    }
                    break;
                case "RE":
                    //管理外からの回送搬入
                    if (fe == "F")
                    {
                        //回送搬入なのでFは基本無いはず
                        Utility.WriteLog($"レアケースのステータスあり[{statusCd}][{fe}]");
                    }
                    inventoryStatus = "VPGI";
                    break;
                case "CR":
                    //リースバン搬出？
                    if (fe == "F")
                    {
                        //空搬出なのでFは基本無いはず
                        Utility.WriteLog($"レアケースのステータスあり[{statusCd}][{fe}]");
                    }
                    inventoryStatus = "VPGE";
                    break;
                case "ESE":
                    if (fe == "F")
                    {
                        //空搬出なのでFは基本無いはず
                        Utility.WriteLog($"レアケースのステータスあり[{statusCd}][{fe}]");
                    }
                    inventoryStatus = "EEGE";
                    break;
                case "ES":
                    if (fe == "F")
                    {
                        //空搬出(荷主向け、荷受け予定)なのでFは基本無いはず
                        Utility.WriteLog($"レアケースのステータスあり[{statusCd}][{fe}]");
                    }
                    inventoryStatus = "EEGO";
                    break;
                case "EP":
                    if (fe == "F")
                    {
                        //空搬出(CFS向け、荷受け予定)なのでFは基本無いはず
                        Utility.WriteLog($"レアケースのステータスあり[{statusCd}][{fe}]");
                    }
                    inventoryStatus = "EEGO";
                    break;
                case "TE":
                    if (fe == "F")
                    {
                        //他CY向け空搬出なのでFは基本無いはず
                        Utility.WriteLog($"レアケースのステータスあり[{statusCd}][{fe}]");
                    }
                    inventoryStatus = "VPGE";
                    break;
                case "TL":
                    //total loss？
                    //excer未定義
                    Utility.WriteLog($"レアケースのステータスあり[{statusCd}]");
                    inventoryStatus = "VPGE";
                    break;
                case "ELS":
                    //管理外からの輸出空搬入
                    if (fe == "F")
                    {
                        //空なのでFは基本無いはず
                        Utility.WriteLog($"レアケースのステータスあり[{statusCd}][{fe}]");
                        inventoryStatus = "EFGI";
                    }
                    else
                    {
                        inventoryStatus = "EEGI";
                    }
                    break;
                case "FLS":
                    //管理外からの輸出搬入
                    if (fe == "E")
                    {
                        //実入りなのでEは基本無いはず
                        Utility.WriteLog($"レアケースのステータスあり[{statusCd}][{fe}]");
                        inventoryStatus = "EEGI";
                    }
                    else
                    {
                        inventoryStatus = "EFGI";
                    }
                    break;
                case "FL":
                    inventoryStatus = fe == "E" ? "EEGI" : "EFGI";
                    break;
                case "RX":
                    //管理外ターミナルからの輸出搬入
                    if (fe == "F")
                    {
                        inventoryStatus = "EFGI";
                    }
                    else
                    {
                        inventoryStatus = "EEGI";
                    }
                    break;
                case "OF":
                    inventoryStatus = fe == "E" ? "EELE" : "EFLE";
                    break;
                case "TX":
                    inventoryStatus = fe == "E" ? "EEGE" : "EFGE";
                    break;
                case "OE":
                    inventoryStatus = fe == "E" ? "EELE" : "EFLE";
                    break;
                case "OEP":
                    //ゲートから搬出扱い
                    inventoryStatus = fe == "E" ? "EEGE" : "EFGE";
                    break;
                default:
                    Utility.WriteLog($"レアケースのステータスあり[{statusCd}]");
                    break;
            }

            //switch (opeCd)
            //{
            //    case "DS":
            //        inventoryStatus = fe == "E" ? "IEDS" : "IFDS";
            //        break;
            //    case "LD":
            //        inventoryStatus = fe == "E" ? "EELE" : "EFLE";
            //        break;
            //    case "IO":
            //        inventoryStatus = fe == "E" ? "IEGO" : "IFGO";
            //        break;
            //    case "EO":
            //        inventoryStatus = fe == "E" ? "EFGO" : "EEGO";
            //        break;
            //    case "CO":
            //        if (impOrExp == 1)
            //        {
            //            inventoryStatus = fe == "E" ? "IEGO" : "IFGO";
            //        }
            //        else
            //        {
            //            inventoryStatus = fe == "E" ? "EFGO" : "EEGO";
            //        }
            //        break;
            //    case "VO":
            //        inventoryStatus = "EEGO";
            //        break;
            //    case "PO":
            //        inventoryStatus = "VPGO";
            //        break;
            //    case "II":
            //        inventoryStatus = fe == "E" ? "IEFI" : "IFFI";
            //        break;
            //    case "EI":
            //        inventoryStatus = fe == "E" ? "EEGI" : "EFGI";
            //        break;
            //    case "CI":
            //        if (impOrExp == 1)
            //        {
            //            inventoryStatus = fe == "E" ? "IEFI" : "IFFI";
            //        }
            //        else
            //        {
            //            inventoryStatus = fe == "E" ? "EEGI" : "EFGI";
            //        }
            //        break;
            //    case "VI":
            //        inventoryStatus = "IEGI";
            //        break;
            //    case "PI":
            //        inventoryStatus = "VPGI";
            //        break;
            //}

            return inventoryStatus;
        }

        private void ImportYotWorkResult(NpgsqlConnection conn)
        {
            var dispLabel = label1.Text;
            using (var cmd = new NpgsqlCommand())
            {
                cmd.Connection = conn;

                var sb1 = new StringBuilder();
                var sb2 = new StringBuilder();

                sb1.Append($"{Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")},");
                sb2.Append($"{Utility.ToStrSqlColumn("WORK_SCHEDULE_ID")},");
                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                sb2.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                sb2.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                sb2.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                sb2.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                sb2.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                sb1.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                sb2.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")},");
                sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("WORK_START_DT")},");
                sb2.Append($"{Utility.ToStrSqlColumn("WORK_START_DT")},");
                sb1.Append($"{Utility.ToStrSqlColumn("WORK_END_DT")},");
                sb2.Append($"{Utility.ToStrSqlColumn("WORK_END_DT")},");
                sb1.Append($"{Utility.ToStrSqlColumn("REQUESTING_AGENCY_CD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("REQUESTING_AGENCY_CD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("OPERATION_CD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("OPERATION_CD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("WORK_PRIORITY")},");
                sb2.Append($"{Utility.ToStrSqlColumn("WORK_PRIORITY")},");
                sb1.Append($"{Utility.ToStrSqlColumn("LOCATION_FROM")},");
                sb2.Append($"{Utility.ToStrSqlColumn("LOCATION_FROM")},");
                sb1.Append($"{Utility.ToStrSqlColumn("LOCATION_TO")},");
                sb2.Append($"{Utility.ToStrSqlColumn("LOCATION_TO")},");
                sb1.Append($"{Utility.ToStrSqlColumn("CHASSIS_ALLOCATE_CD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("CHASSIS_ALLOCATE_CD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("BERTH_CD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("BERTH_CD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("SPECIAL_REMARKS_CD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("SPECIAL_REMARKS_CD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("PLACARD_NO")},");
                sb2.Append($"{Utility.ToStrSqlColumn("PLACARD_NO")},");
                sb1.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("VESSEL_CD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                sb2.Append($"{Utility.ToStrSqlColumn("BOOKING_NO")},");
                sb1.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                sb2.Append($"{Utility.ToStrSqlColumn("BL_NO")},");
                sb1.Append($"{Utility.ToStrSqlColumn("POD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("POD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("DS_VOYAGE_NO")},");
                sb2.Append($"{Utility.ToStrSqlColumn("DS_VOYAGE_NO")},");
                sb1.Append($"{Utility.ToStrSqlColumn("LD_VOYAGE_NO")},");
                sb2.Append($"{Utility.ToStrSqlColumn("LD_VOYAGE_NO")},");
                sb1.Append($"{Utility.ToStrSqlColumn("VEHICLE_ID_FROM")},");
                sb2.Append($"{Utility.ToStrSqlColumn("VEHICLE_ID_FROM")},");
                sb1.Append($"{Utility.ToStrSqlColumn("VEHICLE_ID_TO")},");
                sb2.Append($"{Utility.ToStrSqlColumn("VEHICLE_ID_TO")},");
                sb1.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                sb2.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")},");
                sb1.Append($"{Utility.ToStrSqlColumn("POWERSUPPLY_FROM_SW")},");
                sb2.Append($"{Utility.ToStrSqlColumn("POWERSUPPLY_FROM_SW")},");
                sb1.Append($"{Utility.ToStrSqlColumn("POWERSUPPLY_TO_SW")},");
                sb2.Append($"{Utility.ToStrSqlColumn("POWERSUPPLY_TO_SW")},");
                sb1.Append($"{Utility.ToStrSqlColumn("OVERTIME_SW")},");
                sb2.Append($"{Utility.ToStrSqlColumn("OVERTIME_SW")},");
                sb1.Append($"{Utility.ToStrSqlColumn("WASH_IN_FLG")},");
                sb2.Append($"{Utility.ToStrSqlColumn("WASH_IN_FLG")},");
                sb1.Append($"{Utility.ToStrSqlColumn("INSPECTION_ID")},");
                sb2.Append($"{Utility.ToStrSqlColumn("INSPECTION_ID")},");
                sb1.Append($"{Utility.ToStrSqlColumn("FF_CONTAINRE_NO")},");
                sb2.Append($"{Utility.ToStrSqlColumn("FF_CONTAINRE_NO")},");
                sb1.Append($"{Utility.ToStrSqlColumn("REPAIR_FLG")},");
                sb2.Append($"{Utility.ToStrSqlColumn("REPAIR_FLG")},");
                sb1.Append($"{Utility.ToStrSqlColumn("WORK_STATE_CD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("WORK_STATE_CD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("CARGOHANDRING_ISSUE_CLASS")},");
                sb2.Append($"{Utility.ToStrSqlColumn("CARGOHANDRING_ISSUE_CLASS")},");
                sb1.Append($"{Utility.ToStrSqlColumn("WORK_ISSUED_DT")},");
                sb2.Append($"{Utility.ToStrSqlColumn("WORK_ISSUED_DT")},");
                sb1.Append($"{Utility.ToStrSqlColumn("EIR_NO")},");
                sb2.Append($"{Utility.ToStrSqlColumn("EIR_NO")},");
                sb1.Append($"{Utility.ToStrSqlColumn("REMARKS")},");
                sb2.Append($"{Utility.ToStrSqlColumn("REMARKS")},");
                sb1.Append($"{Utility.ToStrSqlColumn("FORWARDING_NO")},");
                sb2.Append($"{Utility.ToStrSqlColumn("FORWARDING_NO")},");
                sb1.Append($"{Utility.ToStrSqlColumn("TERMINAL_CD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("TERMINAL_CD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_FROM")},");
                sb2.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_FROM")},");
                sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")},");
                sb2.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS_TO")},");
                sb1.Append($"{Utility.ToStrSqlColumn("DAMAGE_SOUND_DIV")},");
                sb2.Append($"{Utility.ToStrSqlColumn("DAMAGE_SOUND_DIV")},");
                sb1.Append($"{Utility.ToStrSqlColumn("PREVIOUS_TERMINAL_CD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("PREVIOUS_TERMINAL_CD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("NEXT_TERMINAL_CD")},");
                sb2.Append($"{Utility.ToStrSqlColumn("NEXT_TERMINAL_CD")},");
                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                sb2.Append($"0,");
                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                sb2.Append($"'ConvertTool',");
                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                sb2.Append($"NOW()");

                _strSql = $"insert into {Utility.ToStrSqlTable("YOT_WORK_RESULT")} ({sb1.ToString()}) select {sb2.ToString()} from {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")}";
                cmd.CommandText = _strSql;
                cmd.ExecuteNonQuery();
            }
        }

        private void ImportYotYard(NpgsqlConnection conn, string fileNm)
        {
            var dispLabel = label1.Text;
            var fileDir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "mdb");
            string filePath = Path.Combine(fileDir, fileNm);
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"{filePath}''は存在しません。");
                return;
            }

            var connectionString = $"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = {filePath}";
            using (var mdbConn = new OleDbConnection(connectionString))
            {
                mdbConn.Open();
                using (var mdbCmd = new OleDbCommand())
                {
                    mdbCmd.Connection = mdbConn;

                    //_strSql = $"select * from INVENTORY1 where ETRMCD = 'ROKKO' and SYARDCD <> '' order by VANNO, ACTDT desc";
                    _strSql = $"select * from INVENTORY1 where ETRMCD = 'ROKKO' and STATUSCD not in ('ECE','FCE','TI','CR','ESE','TE','TL','OF','TX','OE','OEP') order by VANNO, ACTDT desc";
                    mdbCmd.CommandText = _strSql;
                    mdbCmd.Parameters.Clear();

                    using (var dataAdapter = new OleDbDataAdapter(mdbCmd))
                    {
                        var dataTable = new DataTable();
                        // 実行
                        dataAdapter.Fill(dataTable);

                        var cnt = 0;
                        var subcnt = 0;
                        var ttlCnt = dataTable.Rows.Count;
                        var per = 0;

                        var cntrNoBk = "";
                        // 取得結果表示
                        foreach (DataRow dr in dataTable.Rows)
                        {
                            cnt++;
                            var cntrNo = dr["VANNO"].ToString();
                            if (cntrNo.StartsWith("TCNU2206064"))
                            {
                                var a = 0;
                            }

                            if (cntrNo == cntrNoBk) { continue; } //最新の一件のみ
                            cntrNoBk = cntrNo;
                            var cntrId = 0;
                            var yardCntrId = 0;

                            var statusCd = dr["STATUSCD"].ToString();
                            var maintcd1 = dr["MAINTCD1"].ToString();
                            var maintcd2 = dr["MAINTCD2"].ToString();
                            var maintcd3 = dr["MAINTCD3"].ToString();
                            var sdcd = dr["SDCD"].ToString();
                            var ctnope = dr["CTNOPE"].ToString();
                            var opeCd = "";
                            var agencyCd = "";
                            var impOrExp = 0;
                            var isStock = false;
                            switch (statusCd)
                            {
                                case "DF":
                                case "DE":
                                    agencyCd = "VP";
                                    impOrExp = 1;
                                    opeCd = "DS";
                                    isStock = true;
                                    break;
                                case "OF":
                                case "OE":
                                case "OEP":
                                    agencyCd = "VP";
                                    impOrExp = 2;
                                    opeCd = "LD";
                                    break;
                                case "CR":
                                case "ESE":
                                case "ES":
                                case "EP":
                                case "TE":
                                case "TL":
                                    agencyCd = "GT";
                                    impOrExp = 0;
                                    opeCd = "VO";
                                    break;
                                case "EAL":
                                case "EAS":
                                case "EA":
                                case "RE":
                                case "DEP":
                                    agencyCd = "GT";
                                    impOrExp = 0;
                                    opeCd = "VI";
                                    isStock = true;
                                    break;
                                case "ECE":
                                case "FCE":
                                case "FC":
                                case "FP":
                                case "TI":
                                    agencyCd = "GT";
                                    impOrExp = 1;
                                    opeCd = "IO";
                                    break;
                                case "RI":
                                    agencyCd = "GT";
                                    impOrExp = 1;
                                    opeCd = "II";
                                    isStock = true;
                                    break;
                                case "TX":
                                    agencyCd = "GT";
                                    impOrExp = 2;
                                    opeCd = "EO";
                                    break;
                                case "ELS":
                                case "FLS":
                                case "FL":
                                case "RX":
                                    agencyCd = "GT";
                                    impOrExp = 2;
                                    opeCd = "EI";
                                    isStock = true;
                                    break;
                                default:
                                    break;
                            }

                            if (ctnope == "WHL" && statusCd == "RX")
                                continue;

                            var fe = dr["FE"].ToString();
                            var inventoryStatus = GetInventoryStatus(opeCd, impOrExp, fe, statusCd);
                            if (!string.IsNullOrWhiteSpace(inventoryStatus))
                            {
                                using (var cmd = new NpgsqlCommand())
                                {
                                    cmd.Connection = conn;
                                    var sb = new StringBuilder();

                                    sb.Append($"select * from {Utility.ToStrSqlTable("YOT_WORK_SCHEDULE")} ");
                                    sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_NO")} = ");
                                    sb.Append($"{cntrNo.ToSqlStr()} ");
                                    sb.Append($"order by {Utility.ToStrSqlColumn("WORK_END_DT")} desc");

                                    _strSql = sb.ToString();
                                    cmd.Connection = conn;
                                    cmd.CommandText = _strSql;

                                    using (var reader = cmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            cntrId = reader["CONTAINER_INFO_ID"].ToString().ToInt();
                                        }
                                    }
                                }
                                if (cntrId == 0)
                                {
                                    //TODO: 長期在庫のため実績が無いパターン
                                    //コンテナ情報を作成して再取得する

                                }
                                yardCntrId = cntrId;

                                if (cntrId > 0)
                                {
                                    var portsheduleId = 0;
                                    var blId = 0;
                                    var bookingId = 0;
                                    impOrExp = 0;
                                    using (var cmd = new NpgsqlCommand())
                                    {
                                        cmd.Connection = conn;
                                        var sb = new StringBuilder();

                                        sb.Append($"select * from {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                                        sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {cntrId} ");

                                        _strSql = sb.ToString();
                                        cmd.Connection = conn;
                                        cmd.CommandText = _strSql;

                                        using (var reader = cmd.ExecuteReader())
                                        {
                                            if (reader.Read())
                                            {
                                                portsheduleId = reader["PORT_SCHEDULE_ID"].ToString().ToInt();
                                                blId = reader["BL_ID"].ToString().ToInt();
                                                bookingId = reader["BOOKING_ID"].ToString().ToInt();
                                                impOrExp = reader["IMP_OR_EXP"].ToString().ToInt();
                                            }
                                        }
                                    }

                                    using (var cmd = new NpgsqlCommand())
                                    {
                                        cmd.Connection = conn;

                                        var sb = new StringBuilder();
                                        sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                                        sb.Append($"set {Utility.ToStrSqlColumn("INVENTORY_STATUS")} = {inventoryStatus.ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("GROSS_WEIGHT")} = {dr["CGWT"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")} = {dr["FE"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")} = {dr["SIZECD"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")} = {dr["TYPECD"].ToString().ToSqlStr()}, ");
                                        sb.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")} = {dr["HEIGHTCD"].ToString().ToSqlStr()}, ");

                                        var buff = dr["OGAUGEF"].ToString();
                                        var isFlg = !buff.IsNullOrWhiteSpaceMdb() && buff != "0";
                                        sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_FRONT")}={buff},");
                                        buff = dr["OGAUGEA"].ToString();
                                        isFlg = isFlg || (!buff.IsNullOrWhiteSpaceMdb() && buff != "0");
                                        sb.Append($"{Utility.ToStrSqlColumn("OVER_LENGTH_AFTER")}={buff},");
                                        buff = dr["OGAUGEL"].ToString();
                                        isFlg = isFlg || (!buff.IsNullOrWhiteSpaceMdb() && buff != "0");
                                        sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_LEFT")}={buff},");
                                        buff = dr["OGAUGER"].ToString();
                                        isFlg = isFlg || (!buff.IsNullOrWhiteSpaceMdb() && buff != "0");
                                        sb.Append($"{Utility.ToStrSqlColumn("OVER_WIDE_RIGHT")}={buff},");
                                        buff = dr["OGAUGEH"].ToString();
                                        isFlg = isFlg || (!buff.IsNullOrWhiteSpaceMdb() && buff != "0");
                                        sb.Append($"{Utility.ToStrSqlColumn("OVER_TOP")}={buff},");
                                        if (isFlg)
                                        {
                                            sb.Append($"{Utility.ToStrSqlColumn("OVER_SIZE_FLG")}=1,");
                                        }

                                        buff = dr["SETTEMP"].ToString();
                                        //C+02等
                                        if (!buff.IsNullOrWhiteSpaceMdb())
                                        {
                                            sb.Append($"{Utility.ToStrSqlColumn("REF_FLG")}=1,");
                                            sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_TEMP")}={buff.SubStr(1).TrimStart('+').ToSqlStr()},");
                                            if (buff.SubStr(0, 1) == "F")
                                            {
                                                sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_UNIT")}=1,");
                                            }
                                            else
                                            {
                                                sb.Append($"{Utility.ToStrSqlColumn("SET_REEFER_UNIT")}=0,");
                                            }
                                        }

                                        buff = dr["IMDGCLS1"].ToString();
                                        isFlg = !buff.IsNullOrWhiteSpaceMdb();
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG1")}={buff.ToSqlStr(3)},");
                                        buff = dr["IMDGCLS2"].ToString();
                                        isFlg = isFlg || !buff.IsNullOrWhiteSpaceMdb();
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG2")}={buff.ToSqlStr(3)},");
                                        buff = dr["IMDGCLS3"].ToString();
                                        isFlg = isFlg || !buff.IsNullOrWhiteSpaceMdb();
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG3")}={buff.ToSqlStr(3)},");
                                        buff = dr["IMDGCLS4"].ToString();
                                        isFlg = isFlg || !buff.IsNullOrWhiteSpaceMdb();
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG4")}={buff.ToSqlStr(3)},");
                                        buff = dr["IMDGCLS5"].ToString();
                                        isFlg = isFlg || !buff.IsNullOrWhiteSpaceMdb();
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_IMDG5")}={buff.ToSqlStr(3)},");
                                        if (isFlg)
                                        {
                                            sb.Append($"{Utility.ToStrSqlColumn("DANGER_FLG")}=1,");
                                        }

                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN1")}={dr["UNNO1"].ToString().ToSqlStr()},");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN2")}={dr["UNNO2"].ToString().ToSqlStr()},");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN3")}={dr["UNNO3"].ToString().ToSqlStr()},");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN4")}={dr["UNNO4"].ToString().ToSqlStr()},");
                                        sb.Append($"{Utility.ToStrSqlColumn("DANGER_UN5")}={dr["UNNO5"].ToString().ToSqlStr()},");

                                        buff = dr["SDCD"].ToString().Trim();
                                        if (!buff.IsNullOrWhiteSpaceMdb())
                                        {
                                            buff += dr["SDRANKCD"].ToString().Trim();
                                            buff = buff.Replace('\0', ' ');
                                            sb.Append($"{Utility.ToStrSqlColumn("RANK_CD")}={buff.ToSqlStr()},");
                                        }
                                        sb.Append($"{Utility.ToStrSqlColumn("SEAL1")}={dr["SEALNO"].ToString().ToSqlStr()},");
                                        sb.Append($"{Utility.ToStrSqlColumn("SEAL2")}={dr["SEALNO2"].ToString().ToSqlStr()},");
                                        sb.Append($"{Utility.ToStrSqlColumn("RESEAL1")}={dr["RESEALNO"].ToString().ToSqlStr()},");
                                        sb.Append($"{Utility.ToStrSqlColumn("REMARKS")}={dr["CREMARK"].ToString().ToSqlStr()},");

                                        var rexppDt = dr["REXPPDT"].ToString();
                                        sb.Append($"{Utility.ToStrSqlColumn("REEXPORT_PERMISSION_DATE")}={rexppDt.ToSqlStrDateTime()},");
                                        sb.Append($"{Utility.ToStrSqlColumn("REEXPORT_PERMISSION_NO")}={dr["REXPPNO"].ToString().ToSqlStr()},");

                                        if (statusCd == "ES" || statusCd == "EP")
                                        {
                                            var loc = dr["RETPCD"].ToString();
                                            if (loc == "C14")
                                                loc = "C16";
                                            if (loc == "IHA")
                                                loc = "Y01";
                                            sb.Append($"{Utility.ToStrSqlColumn("RETURN_PLACE_CD")}={loc.ToSqlStr()},");
                                        }

                                        sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                        sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='ConvertTool',");
                                        sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}=NOW()");
                                        sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {cntrId}");

                                        _strSql = sb.ToString();
                                        cmd.CommandText = _strSql;
                                        cmd.ExecuteNonQuery();
                                    }

                                    if (opeCd == "VI" && (inventoryStatus == "IEGI" || (ctnope == "YML" && inventoryStatus == "VPGI")))
                                    {

                                        //同名コンテナのVPSTがあるか
                                        yardCntrId = GetContainerInfoIdByInvSts(conn, cntrNo, "VPST").ToInt();

                                        //なければ追加してID取得(yardCntrIdにセット)
                                        if (yardCntrId == 0)
                                        {
                                            using (var cmd = new NpgsqlCommand())
                                            {
                                                cmd.Connection = conn;

                                                var sb1 = new StringBuilder();
                                                var sb2 = new StringBuilder();

                                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                                sb2.Append($"{cntrNo.ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                                                sb2.Append($"{dr["SIZECD"].ToString().ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                                                sb2.Append($"{dr["TYPECD"].ToString().ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_HEIGHT")},");
                                                sb2.Append($"{dr["HEIGHTCD"].ToString().ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                                                sb2.Append($"{dr["FE"].ToString().ToSqlStr()},");
                                                var shippingCd = dr["CTNOPE"].ToString().TrimEnd();
                                                sb1.Append($"{Utility.ToStrSqlColumn("SHIPPING_CD")},");
                                                sb2.Append($"{shippingCd.ToSqlStr()},");
                                                if (shippingCd == "YML")
                                                {
                                                    //PTI_DATE
                                                    sb1.Append($"{Utility.ToStrSqlColumn("PTI")},");
                                                    sb2.Append($"'1',");
                                                    sb1.Append($"{Utility.ToStrSqlColumn("PRECOOL")},");
                                                    sb2.Append($"1,");
                                                }
                                                sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                                                sb2.Append($"0,");
                                                sb1.Append($"{Utility.ToStrSqlColumn("INVENTORY_STATUS")},");
                                                sb2.Append($"'VPST',");

                                                var buff = dr["SDCD"].ToString().Trim();
                                                if (!buff.IsNullOrWhiteSpaceMdb())
                                                {
                                                    buff += dr["SDRANKCD"].ToString().Trim();
                                                    buff = buff.Replace('\0', ' ');
                                                    sb1.Append($"{Utility.ToStrSqlColumn("RANK_CD")},");
                                                    sb2.Append($"{buff.ToSqlStr()},");
                                                }

                                                sb1.Append($"{Utility.ToStrSqlColumn("OPERATOR_CD")},");
                                                sb2.Append($"'ROKKO',");
                                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                                sb2.Append($"0,");
                                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                                sb2.Append($"'ConvertTool',");
                                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                                sb2.Append($"NOW()");

                                                _strSql = $"insert into {Utility.ToStrSqlTable("MST_CONTAINER")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                                cmd.CommandText = _strSql;
                                                cmd.ExecuteNonQuery();
                                            }

                                            yardCntrId = GetContainerInfoIdByInvSts(conn, cntrNo, "VPST").ToInt();

                                            if (sdcd == "S" && (!maintcd1.IsNullOrWhiteSpaceMdb() || !maintcd2.IsNullOrWhiteSpaceMdb() || !maintcd3.IsNullOrWhiteSpaceMdb()))
                                            {
                                                using (var cmd = new NpgsqlCommand())
                                                {
                                                    cmd.Connection = conn;

                                                    var sb = new StringBuilder();
                                                    sb.Append($"update {Utility.ToStrSqlTable("MST_CONTAINER")} ");
                                                    sb.Append($"set {Utility.ToStrSqlColumn("INVENTORY_STATUS")} = 'VPSC', ");

                                                    sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                                    sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='ConvertTool',");
                                                    sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}=NOW()");
                                                    sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {yardCntrId}");

                                                    _strSql = sb.ToString();
                                                    cmd.CommandText = _strSql;
                                                    cmd.ExecuteNonQuery();
                                                }
                                            }
                                        }
                                    }

                                    //再輸出期間
                                    var rexpDtf = dr["REXPDTF"].ToString();
                                    var rexpDtt = dr["REXPDTT"].ToString();

                                    // 卸リスト情報
                                    var olistNo = dr["OLISTPNO"].ToString();
                                    if (!olistNo.IsNullOrWhiteSpaceMdb())
                                    {
                                        var permitId = 0;
                                        using (var cmd = new NpgsqlCommand())
                                        {
                                            cmd.Connection = conn;
                                            var sb = new StringBuilder();

                                            sb.Append($"select * from {Utility.ToStrSqlTable("MST_PERMISSION")} ");
                                            sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {cntrId}");

                                            _strSql = sb.ToString();
                                            cmd.Connection = conn;
                                            cmd.CommandText = _strSql;

                                            using (var reader = cmd.ExecuteReader())
                                            {
                                                if (reader.Read())
                                                {
                                                    permitId = reader["PERMIT_ID"].ToString().ToInt();
                                                }
                                            }
                                        }
                                        if (permitId > 0)
                                        {
                                            using (var cmd = new NpgsqlCommand())
                                            {
                                                cmd.Connection = conn;

                                                var sb = new StringBuilder();
                                                var sbWhere = new StringBuilder();

                                                var tmp = dr["OLISTPDT"].ToString();
                                                sb.Append($"{Utility.ToStrSqlColumn("DS_LIST_DATE")}={tmp.ToSqlStrDateTime()},");
                                                sb.Append($"{Utility.ToStrSqlColumn("DS_LIST_NO")}={olistNo.ToSqlStr(11)},");

                                                if (!string.IsNullOrWhiteSpace(rexpDtf) && !string.IsNullOrWhiteSpace(rexpDtt))
                                                {
                                                    sb.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_FROM")}={rexpDtf.ToSqlStrDateTime()},");
                                                    sb.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_TO")}={rexpDtt.ToSqlStrDateTime()},");
                                                }

                                                sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                                sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='ConvertTool',");
                                                sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}=NOW()");

                                                sbWhere.Append($"{Utility.ToStrSqlColumn("PERMIT_ID")} = {permitId}");

                                                _strSql = $"update {Utility.ToStrSqlTable("MST_PERMISSION")} set {sb.ToString()} where {sbWhere.ToString()}";
                                                cmd.CommandText = _strSql;
                                                cmd.ExecuteNonQuery();
                                            }
                                        }
                                        else
                                        {
                                            using (var cmd = new NpgsqlCommand())
                                            {
                                                cmd.Connection = conn;

                                                var sb1 = new StringBuilder();
                                                var sb2 = new StringBuilder();

                                                sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                                sb2.Append($"{portsheduleId},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                                                sb2.Append($"{cntrId},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                                sb2.Append($"{cntrNo.ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("BL_ID")},");
                                                sb2.Append($"{blId},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                                                sb2.Append($"{impOrExp},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("DS_LIST_DATE")},");
                                                var tmp = dr["OLISTPDT"].ToString();
                                                sb2.Append($"{tmp.ToSqlStrDateTime()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("DS_LIST_NO")},");
                                                sb2.Append($"{olistNo.ToSqlStr(11)},");

                                                if (!string.IsNullOrWhiteSpace(rexpDtf) && !string.IsNullOrWhiteSpace(rexpDtt))
                                                {
                                                    sb1.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_FROM")},");
                                                    sb2.Append($"{rexpDtf.ToSqlStrDateTime()},");
                                                    sb1.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_TO")},");
                                                    sb2.Append($"{rexpDtt.ToSqlStrDateTime()},");
                                                }

                                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                                sb2.Append($"0,");
                                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                                sb2.Append($"'ConvertTool',");
                                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                                sb2.Append($"NOW()");

                                                _strSql = $"insert into {Utility.ToStrSqlTable("MST_PERMISSION")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                                cmd.CommandText = _strSql;
                                                cmd.ExecuteNonQuery();
                                            }
                                        }

                                        if (yardCntrId > 0 && cntrId != yardCntrId)
                                        {
                                            //VPSTコンテナに許可情報をコピー
                                            CopyPermission(conn, cntrId, yardCntrId);
                                        }
                                    }

                                    // 積リスト情報
                                    var tlistNo = dr["TLISTPNO"].ToString();
                                    if (!tlistNo.IsNullOrWhiteSpaceMdb())
                                    {
                                        var permitId = 0;
                                        using (var cmd = new NpgsqlCommand())
                                        {
                                            cmd.Connection = conn;
                                            var sb = new StringBuilder();

                                            sb.Append($"select * from {Utility.ToStrSqlTable("MST_PERMISSION")} ");
                                            sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {cntrId}");

                                            _strSql = sb.ToString();
                                            cmd.Connection = conn;
                                            cmd.CommandText = _strSql;

                                            using (var reader = cmd.ExecuteReader())
                                            {
                                                if (reader.Read())
                                                {
                                                    permitId = reader["PERMIT_ID"].ToString().ToInt();
                                                }
                                            }
                                        }
                                        if (permitId > 0)
                                        {
                                            using (var cmd = new NpgsqlCommand())
                                            {
                                                cmd.Connection = conn;

                                                var sb = new StringBuilder();
                                                var sbWhere = new StringBuilder();

                                                var tmp = dr["TLISTPDT"].ToString();
                                                sb.Append($"{Utility.ToStrSqlColumn("LD_LIST_DATE")}={tmp.ToSqlStrDateTime()},");
                                                sb.Append($"{Utility.ToStrSqlColumn("LD_LIST_NO")}={tlistNo.ToSqlStr(11)},");

                                                if (!string.IsNullOrWhiteSpace(rexpDtf) && !string.IsNullOrWhiteSpace(rexpDtt))
                                                {
                                                    sb.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_FROM")}={rexpDtf.ToSqlStrDateTime()},");
                                                    sb.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_TO")}={rexpDtt.ToSqlStrDateTime()},");
                                                }

                                                sb.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")}=0,");
                                                sb.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")}='ConvertTool',");
                                                sb.Append($"{Utility.ToStrSqlColumn("UPDATE_DT")}=NOW()");

                                                sbWhere.Append($"{Utility.ToStrSqlColumn("PERMIT_ID")} = {permitId}");

                                                _strSql = $"update {Utility.ToStrSqlTable("MST_PERMISSION")} set {sb.ToString()} where {sbWhere.ToString()}";
                                                cmd.CommandText = _strSql;
                                                cmd.ExecuteNonQuery();
                                            }
                                        }
                                        else
                                        {
                                            using (var cmd = new NpgsqlCommand())
                                            {
                                                cmd.Connection = conn;

                                                var sb1 = new StringBuilder();
                                                var sb2 = new StringBuilder();

                                                sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                                                sb2.Append($"{portsheduleId},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                                                sb2.Append($"{cntrId},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                                sb2.Append($"{cntrNo.ToSqlStr()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("BOOKING_ID")},");
                                                sb2.Append($"{bookingId},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("IMP_OR_EXP")},");
                                                sb2.Append($"{impOrExp},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("LD_LIST_DATE")},");
                                                var tmp = dr["TLISTPDT"].ToString();
                                                sb2.Append($"{tmp.ToSqlStrDateTime()},");
                                                sb1.Append($"{Utility.ToStrSqlColumn("LD_LIST_NO")},");
                                                sb2.Append($"{tlistNo.ToSqlStr(11)},");

                                                if (!string.IsNullOrWhiteSpace(rexpDtf) && !string.IsNullOrWhiteSpace(rexpDtt))
                                                {
                                                    sb1.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_FROM")},");
                                                    sb2.Append($"{rexpDtf.ToSqlStrDateTime()},");
                                                    sb1.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_TO")},");
                                                    sb2.Append($"{rexpDtt.ToSqlStrDateTime()},");
                                                }

                                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                                sb2.Append($"0,");
                                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                                sb2.Append($"'ConvertTool',");
                                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                                sb2.Append($"NOW()");

                                                _strSql = $"insert into {Utility.ToStrSqlTable("MST_PERMISSION")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                                cmd.CommandText = _strSql;
                                                cmd.ExecuteNonQuery();
                                            }
                                        }

                                    }
                                }
                            }

                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = conn;

                                var sb1 = new StringBuilder();
                                var sb2 = new StringBuilder();

                                sb1.Append($"{Utility.ToStrSqlColumn("YARD_BLOCK_ID")},");
                                var loc = dr["SYARDCD"].ToString();
                                if (IsNullOrEmptyChar(loc)) continue;
                                else if (loc == "C14") loc = "C16"; //移行を機にC14をC16に変更
                                else if (loc == "IHA") { loc = "Y01"; }
                                sb2.Append($"{loc.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("TERMINAL_CD")},");
                                sb2.Append($"{loc.ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("STACK_STATUS")},");
                                if (isStock)
                                {
                                    sb2.Append($"'S',");
                                }
                                else
                                {
                                    sb2.Append($"'O',");
                                }
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                                sb2.Append($"{yardCntrId},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                                sb2.Append($"{dr["VANNO"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_SIZE")},");
                                sb2.Append($"{dr["SIZECD"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_TYPE")},");
                                sb2.Append($"{dr["TYPECD"].ToString().ToSqlStr()},");
                                sb1.Append($"{Utility.ToStrSqlColumn("FREIGHTFORM_CD")},");
                                sb2.Append($"{dr["FE"].ToString().ToSqlStr()},");

                                sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                                sb2.Append($"0,");
                                sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                                sb2.Append($"'ConvertTool',");
                                sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                                sb2.Append($"NOW()");

                                _strSql = $"insert into {Utility.ToStrSqlTable("YOT_YARD")} ({sb1.ToString()}) values ({sb2.ToString()})";
                                cmd.CommandText = _strSql;
                                cmd.ExecuteNonQuery();
                                subcnt++;
                            }

                            var nowPer = (cnt * 100) / ttlCnt;
                            if (per != nowPer)
                            {
                                per = nowPer;
                                label1.Text = $"{dispLabel} {per}%";
                                this.Refresh();
                            }
                        }
                    }
                }
                mdbConn.Close();
            }
        }

        private string ConvertBlShipper(string blNo, string opeCd)
        {
            var ret = blNo;

            if (string.IsNullOrWhiteSpace(ret) || ret == $"\0")
            {
                return ret;
            }

            var opeInfo = _shippingList.Find(x => x.ShippingCd == opeCd);
            if (opeInfo == null) { return ret; }

            if (!blNo.StartsWith(opeInfo.NaccsCd))
            {
                ret = opeInfo.NaccsCd + ret;
            }
            return ret;
        }

        internal bool GetShippingLines(NpgsqlConnection conn, List<MsmShippingLine> shippingList)
        {
            var ret = false;
            try
            {
                using (var cmd = new NpgsqlCommand())
                {
                    var sb = new StringBuilder();
                    sb.Append($"select * from {Utility.ToStrSqlTable("MSM_SHIPPING_LINES")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("DELETE_FLG")} = 0 ");

                    _strSql = sb.ToString();

                    cmd.Connection = conn;
                    cmd.CommandText = _strSql;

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
                Utility.WriteLog(ex.Message);
                Utility.WriteLog(ex.StackTrace);
                Utility.WriteLog(_strSql);
            }

            return ret;
        }

        private bool CopyPermission(NpgsqlConnection conn, int srcCntrId, int dscCntrId)
        {
            var ret = false;
            try
            {
                var srcPermitId = 0;
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    var sb = new StringBuilder();

                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PERMISSION")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {srcCntrId}");

                    _strSql = sb.ToString();
                    cmd.Connection = conn;
                    cmd.CommandText = _strSql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            srcPermitId = reader["PERMIT_ID"].ToString().ToInt();
                        }
                    }
                }
                if (srcPermitId == 0) return ret;

                var dscPermitId = 0;
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    var sb = new StringBuilder();

                    sb.Append($"select * from {Utility.ToStrSqlTable("MST_PERMISSION")} ");
                    sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {dscCntrId}");

                    _strSql = sb.ToString();
                    cmd.Connection = conn;
                    cmd.CommandText = _strSql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dscPermitId = reader["PERMIT_ID"].ToString().ToInt();
                        }
                    }
                }
                if (dscPermitId > 0) return ret;

                if (dscPermitId > 0)
                {
                    //上書きする機能は不要
                }
                else
                {
                    using (var cmd = new NpgsqlCommand())
                    {
                        cmd.Connection = conn;

                        var sb = new StringBuilder();
                        var sb1 = new StringBuilder();
                        var sb2 = new StringBuilder();

                        sb1.Append($"{Utility.ToStrSqlColumn("PORT_SCHEDULE_ID")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_INFO_ID")},");
                        sb2.Append($"{dscCntrId},");
                        sb1.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                        sb2.Append($"{Utility.ToStrSqlColumn("CONTAINER_NO")},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DS_LIST_DATE")},");
                        sb2.Append($"{Utility.ToStrSqlColumn("DS_LIST_DATE")},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DS_LIST_NO")},");
                        sb2.Append($"{Utility.ToStrSqlColumn("DS_LIST_NO")},");
                        sb1.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_FROM")},");
                        sb2.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_FROM")},");
                        sb1.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_TO")},");
                        sb2.Append($"{Utility.ToStrSqlColumn("RE_EXPORT_PERIOD_TO")},");
                        sb1.Append($"{Utility.ToStrSqlColumn("DELETE_FLG")},");
                        sb2.Append($"0,");
                        sb1.Append($"{Utility.ToStrSqlColumn("LAST_UPDATED_BY_CD")},");
                        sb2.Append($"'ConvertTool',");
                        sb1.Append($"{Utility.ToStrSqlColumn("CREATE_DT")}");
                        sb2.Append($"NOW()");

                        sb.Append("insert into ");
                        sb.Append($"{Utility.ToStrSqlTable("MST_PERMISSION")} ");
                        sb.Append($"({sb1.ToString()}) ");
                        sb.Append($"select {sb2.ToString()} ");
                        sb.Append($"from {Utility.ToStrSqlTable("MST_PERMISSION")} ");
                        sb.Append($"where {Utility.ToStrSqlColumn("CONTAINER_INFO_ID")} = {srcCntrId}");

                        _strSql = sb.ToString();
                        cmd.CommandText = _strSql;
                        cmd.ExecuteNonQuery();
                    }
                }
                ret = true;
            }
            catch (Exception ex)
            {
                Utility.WriteLog(ex.Message);
                Utility.WriteLog(ex.StackTrace);
                Utility.WriteLog(_strSql);
            }

            return ret;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                label1.Text = "実行中";
                this.Refresh();

                DeleteDb();
                label1.Text = "完了";

                //MSM_OPERATORに「ROKKO」追加
                //MsWebUsersのAspNetUserClaimsの ClaimType = 'OperatorCode' で一致するClaimValueを「ROKKO」に変更
            }
            catch (Exception ex)
            {
                label1.Text = "エラー終了";
                Utility.WriteErrLog(ex, _strSql);
                MessageBox.Show(ex.Message + Environment.NewLine + ex.StackTrace);
            }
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
            //item.CreateDt = ReadString(reader, "CREATE_DT").ToDate();
            //item.UpdateDt = ReadString(reader, "UPDATE_DT").ToDate();
        }

    }
}