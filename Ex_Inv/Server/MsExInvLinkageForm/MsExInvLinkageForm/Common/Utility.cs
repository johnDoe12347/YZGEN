using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class Utility
    {
        #region 文字列関数

        internal static string ToStrSqlTable(string tableNm)
        {
            //両端に「"」を付与して返す
            return $"public.\"{tableNm}\"";
        }
        internal static string ToStrSqlColumn(string columnNm)
        {
            //両端に「"」を付与して返す
            return $"\"{columnNm}\"";
        }

        /// <summary>
        /// SQL用文字列変換
        /// </summary>
        /// <param name="data">SQL条件</param>
        /// <returns>SQL条件(OUT)</returns>
        /// <remarks>空文字をスペース一桁にして、「'」を「''」にして返す</remarks>
        internal static string ToSqlStr(string data, int len = 0)
        {
            //基本はstring.ToStringSql()を使えばよい
            //元となる文字列がnullの可能性がある場合にこちらを使う
            if (data == null)
            {
                data = " ";
                //return "NULL";
            }
            if (len > 0)
            {
                data = data.SubStr(0, len);
            }
            //両端に「'」を付与して返す
            return data.ToSqlStr();
        }

        /// <summary>
        /// SQL用文字列変換
        /// </summary>
        /// <param name="data">SQL条件</param>
        /// <returns>SQL条件(OUT)</returns>
        /// <remarks>日付型をSQL用文字列にして返す</remarks>
        internal static string ToSqlStrDateTime(DateTime? data)
        {
            //元のデータがnullなら文字列「NULL」を返す
            if (data == null)
            {
                return "null";
            }
            return ToSqlStrDateTime((DateTime)data);
        }
        internal static string ToSqlStrDateTime(DateTime data)
        {
            var formatStr = "YYYYMMDDHH24MISS";
            var targetStr = data.ToString("yyyyMMddHHmmss");
            return $"to_timestamp('{targetStr}', '{formatStr}')";
        }

        internal static string ToSqlStrNumeric(decimal? data)
        {
            //元のデータがnullなら文字列「NULL」を返す
            if (data == null)
            {
                return "null";
            }
            return data.ToString();
        }

        #region 文字列関数

        /// <summary>
        /// コンテナナ番号チェックディジットチェック処理
        /// </summary>
        /// <param name="pstrContNo"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static bool CheckDigit(string pstrContNo)
        {
            try
            {
                var numberCheck = new Regex(@"[^0-9]+", RegexOptions.Compiled);
                var alphabetCheck = new Regex(@"[^A-Z]+");

                var strCntrNo = pstrContNo;

                // 「ABCD 1234567」形式の場合のみ必要
                // 5桁目の空白をチェックして、その後取り除く
                if (strCntrNo.SubStr(4, 1) == " ")
                {
                    strCntrNo = strCntrNo.SubStr(0, 4) + strCntrNo.SubStr(5);
                }
                // ここから先は「ABCD1234567」形式としてチェック開始


                // /桁数チェック
                if (strCntrNo.Length > 11)
                    return false;
                if (strCntrNo.Length <= 4)
                    return false;

                // /11桁目が0～9の間以外、または、
                // /１桁目がA～Zの間以外、または、
                // /２桁目がA～Zの間以外、または、
                // /３桁目がA～Zの間以外、または、
                // /４桁目がA～Zの間以外ならばダメ
                if (strCntrNo.Length == 11)
                {
                    if (numberCheck.IsMatch(strCntrNo.SubStr(10, 1)) ||
                        alphabetCheck.IsMatch(strCntrNo.SubStr(0, 1)) ||
                        alphabetCheck.IsMatch(strCntrNo.SubStr(1, 1)) ||
                        alphabetCheck.IsMatch(strCntrNo.SubStr(2, 1)) ||
                        alphabetCheck.IsMatch(strCntrNo.SubStr(3, 1)))
                        return false;
                }
                else
                {
                    var loopTo = strCntrNo.Length;
                    // 5桁目以降の文字が数値でない場合エラー
                    for (var i = 4; i < loopTo; i++)
                    {
                        var strNext = strCntrNo.SubStr(i, 1);
                        if (string.IsNullOrWhiteSpace(strNext)) { return false; }
                        else if (numberCheck.IsMatch(strNext)) { return false; }
                    }
                }

                int intSumTotal = 0;
                for (var i = 9; i >= 0; i--)
                {
                    var strNext = strCntrNo.SubStr(i, 1);

                    if (!string.IsNullOrWhiteSpace(strNext))
                    {

                        // /10～１桁目までが、0～9もしくはA～Zの間以外はだめ
                        if (!(numberCheck.IsMatch(strNext)) || !(alphabetCheck.IsMatch(strNext)))
                        {
                            var intTrans = 0;
                            if (!(numberCheck.IsMatch(strNext)))
                            {
                                intTrans = Convert.ToInt32(strNext);
                            }
                            else
                            {
                                char c = strNext[0];
                                intTrans = (int)c - 55 + RoundOfHalfAdd(((int)c - 61) / (double)10);
                            }
                            intSumTotal = intSumTotal * 2 + intTrans;
                        }
                        else
                            return false;
                    }
                }

                int intMod = intSumTotal % 11;
                intMod = intMod % 10;

                if ((intMod != Convert.ToInt32(strCntrNo.SubStr(strCntrNo.Length - 1, 1))))
                {
                    // /Error; CHECK DIGITAL NOT CORRECT!
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                // 呼び出し元のCatchへエラーを丸投げ
                throw ex;
            }

        }

        /// <summary>
        /// コンテナナ番号チェックディジットチェック処理
        /// </summary>
        /// <param name="pstrContNo"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static string GetCheckDigit(string pstrContNo)
        {
            try
            {
                var numberCheck = new Regex(@"[^0-9]+", RegexOptions.Compiled);
                var alphabetCheck = new Regex(@"[^A-Z]+");

                var strCntrNo = pstrContNo;

                // 「ABCD 1234567」形式の場合のみ必要
                // 5桁目の空白をチェックして、その後取り除く
                if (strCntrNo.SubStr(4, 1) == " ")
                {
                    strCntrNo = strCntrNo.SubStr(0, 4) + strCntrNo.SubStr(5);
                }
                // ここから先は「ABCD1234567」形式としてチェック開始


                // /桁数チェック
                if (strCntrNo.Length <= 4)
                    return "";

                // /11桁目が0～9の間以外、または、
                // /１桁目がA～Zの間以外、または、
                // /２桁目がA～Zの間以外、または、
                // /３桁目がA～Zの間以外、または、
                // /４桁目がA～Zの間以外ならばダメ
                if (strCntrNo.Length == 11)
                {
                    if (alphabetCheck.IsMatch(strCntrNo.SubStr(0, 1)) ||
                        alphabetCheck.IsMatch(strCntrNo.SubStr(1, 1)) ||
                        alphabetCheck.IsMatch(strCntrNo.SubStr(2, 1)) ||
                        alphabetCheck.IsMatch(strCntrNo.SubStr(3, 1)))
                        return "";
                }
                else
                {
                    var loopTo = strCntrNo.Length;
                    // 5桁目以降の文字が数値でない場合エラー
                    for (var i = 4; i < loopTo; i++)
                    {
                        var strNext = strCntrNo.SubStr(i, 1);
                        if (string.IsNullOrWhiteSpace(strNext)) { return ""; }
                        else if (numberCheck.IsMatch(strNext)) { return ""; }
                    }
                }

                int intSumTotal = 0;
                for (var i = 9; i >= 0; i--)
                {
                    var strNext = strCntrNo.SubStr(i, 1);

                    if (!string.IsNullOrWhiteSpace(strNext))
                    {

                        // /10～１桁目までが、0～9もしくはA～Zの間以外はだめ
                        if (!(numberCheck.IsMatch(strNext)) || !(alphabetCheck.IsMatch(strNext)))
                        {
                            var intTrans = 0;
                            if (!(numberCheck.IsMatch(strNext)))
                            {
                                intTrans = Convert.ToInt32(strNext);
                            }
                            else
                            {
                                char c = strNext[0];
                                intTrans = (int)c - 55 + RoundOfHalfAdd(((int)c - 61) / (double)10);
                            }
                            intSumTotal = intSumTotal * 2 + intTrans;
                        }
                        else
                            return "";
                    }
                }

                int intMod = intSumTotal % 11;
                intMod = intMod % 10;

                return intMod.ToString();
            }
            catch (Exception ex)
            {
                // 呼び出し元のCatchへエラーを丸投げ
                throw ex;
            }

        }

        private static int RoundOfHalfAdd(double pdblReal)
        {
            try
            {
                int intRet;

                if (((Math.Truncate(pdblReal * 10) % 10) == 5) & (Math.Round(pdblReal, 0) < pdblReal))
                    intRet = Convert.ToInt32(Math.Round(pdblReal, 0)) + 1;
                else
                    intRet = Convert.ToInt32(Math.Round(pdblReal, 0));

                return intRet;
            }
            catch (Exception ex)
            {
                // 呼び出し元のCatchへエラーを丸投げ
                throw ex;
            }
        }
        #endregion

        #endregion

        #region 数学関数

        /// <summary>
        /// 標準偏差
        /// </summary>
        /// <param name="lst"></param>
        /// <returns></returns>
        internal static double Stdev(List<float> lst)
        {
            //合計値
            double sum_m = 0;
            //二乗和
            double sum_v = 0;

            foreach (var f in lst)
            {
                sum_m += f;
                sum_v += f * f;
            }
            //平均値
            double mean = sum_m / lst.Count;
            //分散（＝二乗和 / 要素数 - 平均値^2）
            double variance = (sum_v / lst.Count) - (mean * mean);
            //標準偏差（＝分散の平方根）
            return Math.Sqrt(variance);
        }
        #endregion

        #region EXEパス取得
        static internal string GetExeLocationPath()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            if (assembly == null)
            {
                return "";
            }
            else
            {
                return Path.GetDirectoryName(assembly.Location);
            }
        }
        #endregion

        public static List<string> ReadFileToStringLines(string filePath, string encoding = "shift-jis")
        {
            var lines = new List<string>();
            if (!File.Exists(filePath))
            { //ファイルが存在しない
                return lines;
            }

            //ファイル読み込み
            var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            var sr = new StreamReader(fs, Encoding.GetEncoding(encoding));
            while (!sr.EndOfStream)
            {
                lines.Add(sr.ReadLine());
            }
            sr.Dispose();
            sr.Close();
            fs.Dispose();
            fs.Close();
            sr = null;
            fs = null;

            return lines;
        }

    }
}
