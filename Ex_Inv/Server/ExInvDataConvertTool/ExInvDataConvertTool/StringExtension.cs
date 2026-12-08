using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExInvDataConvertTool
{
    public static class StringExtension
    {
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

        static internal string ToSqlStr(this string target, int length=0)
        {
            if (target == $"\0")
            {
                return "null";
            }

            //後方空白を除去
            var ret = target.TrimEnd();

            //空文字の場合はスペース一桁にする
            if (string.IsNullOrEmpty(ret)) { ret = " "; }
            else if (length > 0 && ret.Length > length)
            {
                ret = ret.SubStr(0, length);
            }
            //シングルクォーテーションは二つ重ねる
            ret = ret.Replace("'", "''");

            //両端に「'」を付与して返す
            return $"'{ret.ToString()}'";
        }

        //IsNullOrWhiteSpace
        static internal bool IsNullOrWhiteSpaceMdb(this string target)
        {
            if (target == $"\0")
            {
                return true;
            }
            return string.IsNullOrWhiteSpace(target);
        }


        static internal int ToInt(this string target, int defaultValue = 0)
        {
            int ret = 0;
            if (string.IsNullOrEmpty(target) || !int.TryParse(target, out ret))
            {
                ret = defaultValue;
            }
            return ret;
        }

        static internal string ToSqlStrDateTime(this string target)
        {
            if (target == $"\0" || string.IsNullOrWhiteSpace(target))
            {
                return "null";
            }
            var formatStr = "";
            var targetStr = "";
            if (target.Length >= 14)
            {
                formatStr = "YYYYMMDDHH24MISS";
                targetStr = target.Substring (0, 14);
            }
            else if (target.Length >= 12)
            {
                formatStr = "YYYYMMDDHH24MI";
                targetStr = target.Substring(0, 12);
            }
            else if (target.Length >= 10)
            {
                formatStr = "YYYYMMDDHH24";
                targetStr = target.Substring(0, 10);
            }
            else if (target.Length >= 8)
            {
                formatStr = "YYYYMMDD";
                targetStr = target.Substring(0, 8);
            }
            else
            {
                return "null";
            }
            return $"to_timestamp('{targetStr}', '{formatStr}')";
        }
    }
}
