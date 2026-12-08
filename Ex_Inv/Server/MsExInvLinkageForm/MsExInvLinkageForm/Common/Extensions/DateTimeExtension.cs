using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal static class DateTimeExtension
    {
        #region 文字列変換
        /// <summary>
        /// フォーマット指定に基づいて文字列を変換します
        /// </summary>
        /// <remarks>nullの場合は空文字を返す</remarks>
        internal static string ToString(this DateTime? data, string format)
        {
            //null許容型DateTimeにはフォーマット指定のToStringが無いため自前で用意する
            if (data == null) { return ""; }
            return ((DateTime)data).ToString(format);
        }

        internal static string ToStringSql(this DateTime? data)
        {
            if (data == null)
            {
                return "NULL";
            }

            var formatStr = "YYYYMMDDHH24MISS";
            var targetStr = data.ToString("yyyyMMddHHmmss");
            return $"to_timestamp('{targetStr}', '{formatStr}')";
        }

        internal static DateTime? AddSeconds(this DateTime? data, double value)
        {
            if (data == null)
            {
                return null;
            }
            var tmp = ((DateTime)data).AddSeconds(value);
            return tmp;
        }
        #endregion

        #region 比較

        internal static int CompareTo(this DateTime? data, DateTime? value)
        {
            //null許容型DateTimeにはフォーマット指定のToStringが無いため自前で用意する
            if (data == null) { return -1; }
            if (value == null) { return 1; }

            return ((DateTime)data).CompareTo((DateTime)value);
        }
        #endregion
    }
}
