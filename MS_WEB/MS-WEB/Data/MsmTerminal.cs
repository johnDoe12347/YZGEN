using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmTerminal
    {
        public string TerminalCd { get; set; } = null!;
        public string? TerminalNmEng { get; set; }
        public string? TerminalNmJpn { get; set; }
        public int? TerminalType { get; set; }
        public string? OperatorCd { get; set; }
        public string? BondedAreaCd { get; set; }
        public int? OwnershipFlg { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string? PortCode { get; set; }
        public bool? IsInManagedArea { get; set; }
        public int Id { get; set; }
        public bool? IsReturnPlace { get; set; }
    }
}
