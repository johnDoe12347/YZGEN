using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmOperator
    {
        public string OperatorCd { get; set; } = null!;
        public string? OperatorNmEng { get; set; }
        public string? OperatorNmJpn { get; set; }
        public string? OperatorRnEng { get; set; }
        public string? Address { get; set; }
        public int? DefaultTerminalGateId { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string? EdiPassword { get; set; }
        public string? EdiUser { get; set; }
        public string? NaccsCyId { get; set; }
        public string? NaccsCyPassword { get; set; }
        public string? NaccsCyUser { get; set; }
        public string? NaccsSaId { get; set; }
        public string? NaccsSaPassword { get; set; }
        public string? NaccsSaUser { get; set; }
        public int Id { get; set; }
        public string? BondedAreaCd { get; set; }
        public string? BondedAreaName { get; set; }
        public string? VesselColor { get; set; }
    }
}
