using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class YotEir
    {
        public string EirNo { get; set; } = null!;
        public string? ShippingCd { get; set; }
        public string? ShippingNmJpn { get; set; }
        public string? InOrOut { get; set; }
        public string? ContainerState { get; set; }
        public string? CarrierJp { get; set; }
        public string? MovementPlaceNm { get; set; }
        public DateTime? GateInOutDt { get; set; }
        public string? ContainerNo { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerHeight { get; set; }
        public string? ContainerMaterialCd { get; set; }
        public decimal? GrossWeight { get; set; }
        public string? Seal1 { get; set; }
        public string? Seal2 { get; set; }
        public string? Seal3 { get; set; }
        public string? Reseal1 { get; set; }
        public string? Reseal2 { get; set; }
        public string? Reseal3 { get; set; }
        public string? ImoNo { get; set; }
        public string? SetReeferTemp { get; set; }
        public string? VesselCd { get; set; }
        public string? VesselNmJpn { get; set; }
        public string? VoyageNo { get; set; }
        public string? BookingNo { get; set; }
        public string? BlNo { get; set; }
        public string? ConsigneeNm { get; set; }
        public string? Por { get; set; }
        public string? Pol { get; set; }
        public string? Pod { get; set; }
        public string? FinalDestinationCd { get; set; }
        public string? TransportationDestination { get; set; }
        public string? ReturnPreplace { get; set; }
        public string? RemarksGate { get; set; }
        public string? RemarksDamage01 { get; set; }
        public string? RemarksDamage02 { get; set; }
        public string? RemarksDamage03 { get; set; }
        public string? RemarksDamage04 { get; set; }
        public string? RemarksDamage05 { get; set; }
        public string? RemarksDamage06 { get; set; }
        public string? RemarksDamage07 { get; set; }
        public string? RemarksDamage08 { get; set; }
        public string? RemarksDamage09 { get; set; }
        public string? RemarksDamage10 { get; set; }
        public string? BerthCd { get; set; }
        public string? YardLocation { get; set; }
        public string? UserNm { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
