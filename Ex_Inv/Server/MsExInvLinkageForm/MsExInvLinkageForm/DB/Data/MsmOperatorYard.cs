using System;
using System.Collections.Generic;
using System.Linq;

namespace MsExInvLinkage
{
    internal class MsmOperatorYard : DbTableBase
    {
        public string ShippingCd { get; set; }
        public string TerminalCd { get; set; }
        public string ShippingTerminalCd { get; set; }
        public int? DeleteFlg { get; set; }
        public string LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }

    internal static class MsmOperatorYardExtension
    {
        public static string GetChangeOpeYardCd(this List<MsmOperatorYard> lst, string shippingCd, string terminalCd)
        {
            return lst.FindAll(c => c.ShippingCd == shippingCd && c.TerminalCd == terminalCd).FirstOrDefault()?.ShippingTerminalCd ?? "";
        }
    }
}
