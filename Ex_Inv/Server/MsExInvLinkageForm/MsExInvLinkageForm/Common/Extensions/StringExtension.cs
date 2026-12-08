using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal static class StringExtension
    {
        private static Encoding _enc = Encoding.GetEncoding("shift-jis");
        internal static Encoding DefaultEncoding = _enc;

        #region 文字列操作
        ///// <summary>
        ///// SQL条件をセットする際に必ずこれを通す。
        ///// </summary>
        ///// <param name="data">SQL条件</param>
        ///// <returns>SQL条件(OUT)</returns>
        ///// <remarks>空文字をスペース一桁にして、「'」を「''」にして返す</remarks>
        //internal static string ToStringSql(this string data)
        //{
        //    //後方空白を除去
        //    var ret = data.TrimEnd();

        //    //空文字の場合はスペース一桁にする
        //    if (string.IsNullOrEmpty(ret)) { ret = " "; }

        //    //シングルクォーテーションは二つ重ねる
        //    ret = ret.Replace("'", "''");
        //    return ret;
        //}

        static internal string ToSqlStr(this string target)
        {
            if (target == null)
            {
                return "null";
            }
            else if (target == $"\0")
            {
                return "null";
            }

            //後方空白を除去
            var ret = target.TrimEnd();

            //空文字の場合はスペース一桁にする
            if (string.IsNullOrEmpty(ret)) { ret = " "; }

            //シングルクォーテーションは二つ重ねる
            ret = ret.Replace("'", "''");

            //両端に「'」を付与して返す
            return $"'{ret.ToString()}'";
        }

        /// <summary>
        /// 元の文字列が小さくてもエラーにしないSubstring関数
        /// </summary>
        /// <param name="str"></param>
        /// <param name="startIndex"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string SubStr(this string str, int startIndex, int length)
        {
            if (str == null) { return string.Empty; }
            if (startIndex < 0) { return string.Empty; }
            if (length <= 0) { return string.Empty; }
            if (str.Length <= startIndex) { return string.Empty; }

            return (str.Length > startIndex + length) ? str.Substring(startIndex, length) : str.Substring(startIndex);
        }
        public static string SubStr(this string str, int startIndex)
        {
            if (str == null) { return string.Empty; }
            return SubStr(str, startIndex, str.Length - startIndex);
        }
        /// <summary>
        ///TrimしてからSubStr関数を呼ぶ
        /// </summary>
        /// <param name="str"></param>
        /// <param name="startIndex"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string TSubStr(this string str, int startIndex, int length)
        {
            return str.Trim().SubStr(startIndex, length);
        }

        public static string SubStrR(this string str, int length)
        {
            if (str == null) { return string.Empty; }
            if (str.Length <= length) return str;
            return SubStr(str, str.Length - length);
        }
        #endregion

        #region 文字列変換
        static internal int ToInt(this string target, int defaultValue = 0)
        {
            int ret = 0;
            if (string.IsNullOrEmpty(target) || !int.TryParse(target, out ret))
            {
                ret = defaultValue;
            }
            return ret;
        }
        static internal long ToLng(this string target, long defaultValue = 0)
        {
            long ret = 0;
            if (string.IsNullOrEmpty(target) || !long.TryParse(target, out ret))
            {
                ret = defaultValue;
            }
            return ret;
        }

        static internal float ToFlt(this string target, float defaultValue = 0.0F)
        {
            float ret = 0.0F;
            if (string.IsNullOrEmpty(target) || !float.TryParse(target, out ret))
            {
                ret = defaultValue;
            }
            return ret;
        }

        static internal double ToDbl(this string target, double defaultValue = 0.0)
        {
            double ret = 0.0;
            if (string.IsNullOrEmpty(target) || !double.TryParse(target, out ret))
            {
                ret = defaultValue;
            }
            return ret;
        }

        static internal DateTime? ToDate(this string target)
        {
            return ToDate(target, null);
        }
        static internal DateTime? ToDate(this string str, DateTime? defaultValue)
        {
            var target = str.TrimEnd();
            DateTime? ret = defaultValue;
            DateTime bufTo;
            if (string.IsNullOrEmpty(target)) { return ret; }
            else if (!DateTime.TryParse(target, out bufTo))
            {
                if (target.Length == 8)
                { //YYYYMMDD形式
                    var tmp = target;
                    tmp = tmp.Insert(4, "/");
                    tmp = tmp.Insert(7, "/");
                    if (!DateTime.TryParse(tmp, out bufTo))
                    {
                        ret = defaultValue;
                    } else { ret = bufTo; }
                }
                else if (target.IndexOf("-") >= 0)
                { //ODBC標準 yyyy-mm-dd hh:mi:ss形式
                    var tmp = target.Replace('-', '/');
                    if (!DateTime.TryParse(tmp, out bufTo))
                    {
                        ret = defaultValue;
                    } else { ret = bufTo; }
                }
                else if (target.Length == 14)
                { //YYYYMMDDhhmmss形式
                    var tmp = new StringBuilder();
                    var pos = 0;
                    var len = 4; //YYYY
                    tmp.Append(target.SubStr(pos, len));
                    pos += len;
                    tmp.Append("/");
                    len = 2; //MM
                    tmp.Append(target.SubStr(pos, len));
                    pos += len;
                    tmp.Append("/");
                    //DD
                    tmp.Append(target.SubStr(pos, len));
                    pos += len;
                    tmp.Append(" ");
                    //hh
                    tmp.Append(target.SubStr(pos, len));
                    pos += len;
                    tmp.Append(":");
                    //mm
                    tmp.Append(target.SubStr(pos, len));
                    pos += len;
                    tmp.Append(":");
                    //ss
                    tmp.Append(target.SubStr(pos, len));
                    pos += len;

                    if (!DateTime.TryParse(tmp.ToString(), out bufTo))
                    {
                        ret = defaultValue;
                    } else { ret = bufTo; }
                }
                else if (target.Length == 12)
                { //YYYYMMDDhhmm形式
                    var tmp = new StringBuilder();
                    var pos = 0;
                    var len = 4; //YYYY
                    tmp.Append(target.SubStr(pos, len));
                    pos += len;
                    tmp.Append("/");
                    len = 2; //MM
                    tmp.Append(target.SubStr(pos, len));
                    pos += len;
                    tmp.Append("/");
                    //DD
                    tmp.Append(target.SubStr(pos, len));
                    pos += len;
                    tmp.Append(" ");
                    //hh
                    tmp.Append(target.SubStr(pos, len));
                    pos += len;
                    tmp.Append(":");
                    //mm
                    tmp.Append(target.SubStr(pos, len));
                    pos += len;
                    tmp.Append(":00");

                    if (!DateTime.TryParse(tmp.ToString(), out bufTo))
                    {
                        ret = defaultValue;
                    } else { ret = bufTo; }
                }
                else
                {
                    ret = defaultValue;
                }
            }
            else { ret = bufTo; }
            return ret;
        }
        #endregion

        #region 文字列変換
        static internal string ToYardLane(this string target)
        {
            return target.SubStr(0, 1).TrimEnd();
        }
        static internal int ToYardBay(this string target)
        {
            return target.SubStr(1, 2).ToInt();
        }
        static internal int ToYardRow(this string target)
        {
            return target.SubStr(3, 2).ToInt();
        }
        static internal int ToYardTier(this string target)
        {
            return target.SubStr(5, 1).ToInt();
        }
        static internal string ToYardLaneBay(this string target)
        {
            return target.SubStr(0, 3).TrimEnd();
        }
        #endregion

        #region 文字列判定

        /// <summary>
        /// 文字列が指定されたいずれかの文字列と等しいかどうかを返します
        /// </summary>
        public static bool IsAny(this string self, params string[] values)
        {
            return values.Any(c => c == self);
        }

        public static bool IsInt(this string target)
        {
            var buf = 0;
            return int.TryParse(target, out buf);
        }

        /// <summary>
        /// ワイルドカード「*」ありで文字列一致を行う
        /// </summary>
        /// <param name="data"></param>
        /// <param name="regexPattern"></param>
        /// <returns></returns>
        internal static bool IsMatchRegexWithWildcard(this string data, string regexPattern)
        {
            //ワイルドカードの文字列を正規表現の文字列に変換する
            regexPattern = System.Text.RegularExpressions.Regex.Replace(
              regexPattern,
              ".",
              m =>
              {
                  string s = m.Value;
                  if (s.Equals("?"))
                  {
                      //?は任意の1文字を示す正規表現(.)に変換
                      return ".";
                  }
                  else if (s.Equals("*"))
                  {
                      //*は0文字以上の任意の文字列を示す正規表現(.*)に変換
                      return ".*";
                  }
                  else
                  {
                      //上記以外はエスケープする
                      return Regex.Escape(s);
                  }
              }
              );

            //あとは以下のように正規表現の文字列として用いれば良い
            return (new Regex(regexPattern)).IsMatch(data);
        }
        #endregion
    }
}
