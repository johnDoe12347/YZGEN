using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstEir
    {
        public int Id { get; set; }
        public string ContainerNo { get; set; } = null!;
        public bool IsDeleted { get; set; }
        public string CreatedUser { get; set; } = null!;
        public DateTime GateInoutDt { get; set; }
        public string AmountOfVentilation { get; set; } = null!;
        public string CargoManagedNo { get; set; } = null!;
        public string CargoOwner { get; set; } = null!;
        public string ContainerHeight { get; set; } = null!;
        public string ContainerSize { get; set; } = null!;
        public string ContainerType { get; set; } = null!;
        public DateTime CreatedDt { get; set; }
        public int? CurrentReeferUnitC { get; set; }
        public int? CurrentReeferUnitF { get; set; }
        public string DrayNmJpn { get; set; } = null!;
        public string FinalDestinationCd { get; set; } = null!;
        public string FreightformCd { get; set; } = null!;
        public int GateInoutDiv { get; set; }
        public string OperatorNmJpn { get; set; } = null!;
        public string PlacardNo { get; set; } = null!;
        public string PlaceOfArrivalNm { get; set; } = null!;
        public string Pod { get; set; } = null!;
        public int PurposeOfGateInout { get; set; }
        public string ReceptGateArea { get; set; } = null!;
        public string Seal2 { get; set; } = null!;
        public string Seal3 { get; set; } = null!;
        public string SetReeferTemp { get; set; } = null!;
        public int? SetReeferUnitC { get; set; }
        public string ShippingCd { get; set; } = null!;
        public string ShippingNmJpn { get; set; } = null!;
        public string TerminalNmJpn { get; set; } = null!;
        public int VentilatorClose { get; set; }
        public int VentilatorOpen { get; set; }
        public int VentOpenRate { get; set; }
        public string VesselNmJpn { get; set; } = null!;
        public string VoyageNo { get; set; } = null!;
        public string CurrentReeferTemp { get; set; } = null!;
        public decimal? GrossWeight { get; set; }
        public string ReturnReplace { get; set; } = null!;
        public string Seal1 { get; set; } = null!;
        public int? SetReeferUnitF { get; set; }
    }
}
