using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class NaccsBase
    {
        /// <summary>
        /// 電文のエンコーディング
        /// </summary>
        protected Encoding Enc = Encoding.GetEncoding("shift-jis");

        protected List<string> _lines = new List<string>();

        /// <summary>
        /// 電文長
        /// </summary>
        public int MsgLength { get; protected set; }

        /// <summary>
        /// 文字埋め方法
        /// </summary>
        public enum Padding
        {
            /// <summary>
            /// 右埋め
            /// </summary>
            Right,
            /// <summary>
            /// 左埋め
            /// </summary>
            Left
        }

        /// <summary>
        /// 電文から指定長のデータを切り出す
        /// </summary>
        /// <param name="source">電文</param>
        /// <param name="buffer">データ格納先</param>
        /// <param name="startIndex">切取開始位置</param>
        /// <param name="length">長さ</param>
        /// <returns>切取開始位置 + 長さ</returns>
        protected int CutData(byte[] source, ref string buffer, int startIndex, int length)
        {

            string ret;

            if (null == source || source.Length == 0)
            {
                //sourceが空の場合は、指定長の空文字列を作成して返す
                buffer = new string(' ', length);
                return startIndex + length;
            }

            if ((startIndex + length) > source.Length)
            {
                //元データをオーバーしている時
                var count = source.Length - startIndex;
                count = count < 0 ? 0 : count;
                var indexTemp = startIndex > source.Length ? source.Length : startIndex;
                ret = Enc.GetString(source, indexTemp, count);
            }
            else
            {
                ret = Enc.GetString(source, startIndex, length);
            }

            //NULL文字をトリミング
            ret = ret.Trim('\0');

            //長さが足りない場合は空白埋め
            var byteCount = Enc.GetByteCount(ret);
            if (byteCount < length)
            {
                ret += new string(' ', length - byteCount);
            }

            buffer = ret;

            return startIndex + length;
        }

        /// <summary>
        /// 文字列の長さを調整します
        /// </summary>
        /// <param name="value">値</param>
        /// <param name="length">長さ</param>
        /// <returns></returns>
        protected string AdjustData(string value, int length)
        {
            return AdjustData(value, length, ' ', Padding.Right);
        }

        /// <summary>
        /// 文字列の長さを調整します
        /// </summary>
        /// <param name="value">値</param>
        /// <param name="length">長さ</param>
        /// <param name="p">文字埋め方向</param>
        /// <returns></returns>
        protected string AdjustData(string value, int length, Padding p)
        {
            return AdjustData(value, length, ' ', p);
        }

        /// <summary>
        /// 文字列の長さを調整します
        /// </summary>
        /// <param name="value">値</param>
        /// <param name="length">長さ</param>
        /// <param name="c">調整用文字</param>
        /// <param name="p">文字埋め方向</param>
        /// <returns></returns>
        protected string AdjustData(string value, int length, char c, Padding p)
        {

            //データが空の場合は、指定長の空文字列を作成して返す
            if (string.IsNullOrEmpty(value))
            {
                return new string(c, length);
            }

            //byte配列に変換
            var data = Enc.GetBytes(value);

            if (data.Length == length)
            {
                //長さが等しい場合はそのまま返す
                return value;
            }
            if (data.Length < length)
            {
                //短いは場合は、足りない分を空白で埋めて返す
                var diff = length - data.Length;
                if (p == Padding.Left)
                {
                    return new string(c, diff) + value;
                }
                return value + new string(c, diff);
            }
            //長い場合は、切り取って返す
            return Enc.GetString(data, 0, length);
        }

        public bool GetLine(out string line , ref int pos)
        {
            if (_lines.Count <= pos)
            {
                line = "";
                pos++;
                return false;
            }
            line= _lines[pos];
            pos++;
            return true;
        }
    }
}
