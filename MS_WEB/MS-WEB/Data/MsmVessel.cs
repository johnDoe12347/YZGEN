using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmVessel
    {
        public string VesselCd { get; set; } = null!;
        public string? VesselNmEng { get; set; }
        public string? VesselNmJpn { get; set; }
        public string? VesselRnEng { get; set; }
        public string? CallSign { get; set; }
        public string? ImoNo { get; set; }
        public string? Nationality { get; set; }
        public string? ShippingCd { get; set; }
        public string? BackColor { get; set; }
        public string? TextColor { get; set; }
        public decimal? Length { get; set; }
        public decimal? BowToBridge { get; set; }
        public int? GrossTonnage { get; set; }
        public int? PureTonnage { get; set; }
        public int? InnerFlg { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
