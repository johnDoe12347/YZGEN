using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MsExInvLinkage
{
    internal class MsmPort : DbTableBase
    {
        public string PortCd { get; set; }
        public string PortNm { get; set; }
        public string UnLocode { get; set; }
        public string BackColor { get; set; }
        public string TextColor { get; set; }
        public int PortOfCallFlg { get; set; }
        public int DeleteFlg { get; set; }
        public string LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }


    internal static class MsmPortListExtension
    {
        public static string GetPortNm(this List<MsmPort> lst, string portCd)
        {
            return lst.FindAll(c => c.PortCd == portCd).FirstOrDefault()?.PortNm ?? "";
        }
    }
}
