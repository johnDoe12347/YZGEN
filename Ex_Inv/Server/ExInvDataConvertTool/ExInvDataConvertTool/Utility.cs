using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExInvDataConvertTool
{
    internal class Utility
    {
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

        internal static void WriteErrLog(Exception ex,string errStr="")
        {
            File.AppendAllText(@"log.txt", DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + " ");
            File.AppendAllText(@"log.txt", errStr + Environment.NewLine);
            File.AppendAllText(@"log.txt", ex.Message + Environment.NewLine);
            File.AppendAllText(@"log.txt", ex.StackTrace + Environment.NewLine);
        }
        internal static void WriteLog(string errStr = "")
        {
            File.AppendAllText(@"log.txt", DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + " ");
            File.AppendAllText(@"log.txt", errStr + Environment.NewLine);
        }
    }
}
