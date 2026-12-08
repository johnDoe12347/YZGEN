using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstBl
    {
        public int BlId { get; set; }
        public string? BlNo { get; set; }
        public int? PortScheduleId { get; set; }
        public string? OperatorCd { get; set; }
        public string? OperatorNmJpn { get; set; }
        public string? ShippingCd { get; set; }
        public string? ShippingNmJpn { get; set; }
        public string? ShippingNmEng { get; set; }
        public string? VesselCd { get; set; }
        public string? VesselNmJpn { get; set; }
        public string? VesselNmEng { get; set; }
        public string? VoyageNo { get; set; }
        public string? BlType { get; set; }
        public string? ReceiveType { get; set; }
        public string? DeliveryType { get; set; }
        public string? Por { get; set; }
        public string? Pot { get; set; }
        public string? Pol { get; set; }
        public string? Pod { get; set; }
        public string? FinalDestinationCd { get; set; }
        public string? ShipperNm { get; set; }
        public string? ShipperAddr { get; set; }
        public string? ConsigneeNm { get; set; }
        public string? ConsigneeAddr { get; set; }
        public string? NotifyPartyNm { get; set; }
        public string? NotifyPartyAddr { get; set; }
        public string? Marks { get; set; }
        public string? CommodityNmEng { get; set; }
        public string? CommodityNmJpn { get; set; }
        public string? DangerImdg1 { get; set; }
        public string? DangerImdg2 { get; set; }
        public string? DangerImdg3 { get; set; }
        public string? DangerImdg4 { get; set; }
        public string? DangerImdg5 { get; set; }
        public string? DangerUn1 { get; set; }
        public string? DangerUn2 { get; set; }
        public string? DangerUn3 { get; set; }
        public string? DangerUn4 { get; set; }
        public string? DangerUn5 { get; set; }
        public string? HsCd { get; set; }
        public int? Quantity { get; set; }
        public string? PackageCd { get; set; }
        public decimal? CargoWeight { get; set; }
        public decimal? Measurement { get; set; }
        public string? SetTemperature { get; set; }
        public string? TemperatureUnit { get; set; }
        public string? VentilatorOpeningDiv { get; set; }
        public int? VentOpenRate { get; set; }
        public string? AmountOfVentilation { get; set; }
        public string? VentilationVolumeUnit { get; set; }
        public string? DsServiceCd { get; set; }
        public string? LdServiceCd { get; set; }
        public string? ForwarderCd { get; set; }
        public string? ForwarderNm { get; set; }
        public string? ForwarderAddress { get; set; }
        public string? FreightformCd { get; set; }
        public string? DsService { get; set; }
        public decimal? GrossWeight { get; set; }
        public string? PermissionInYard { get; set; }
        public int? CoastalTransportFlg { get; set; }
        public string? SpecialRemarksCd { get; set; }
        public string? Remarks { get; set; }
        public string? RemarksAdd { get; set; }
        public int? SpecialDetensionFreetimeDays { get; set; }
        public int? SpecialDemurrageFreetimeDays { get; set; }
        public string? MarkNo { get; set; }
        public string? TempDsReasonCd { get; set; }
        public string? TransportCd { get; set; }
        public DateTime? TransportFrom { get; set; }
        public DateTime? TransportTo { get; set; }
        public string? PlaceOfArrivalCd { get; set; }
        public string? PlaceOfArrivalNm { get; set; }
        public string? ReturnPlaceCd { get; set; }
        public string? OtherLawCd1 { get; set; }
        public string? OtherLawCd2 { get; set; }
        public string? OtherLawCd3 { get; set; }
        public string? OtherLawCd4 { get; set; }
        public string? OtherLawCd5 { get; set; }
        public string? Article { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string? SecondVesselCd { get; set; }
        public string? SecondVoyageNo { get; set; }
        public DateTime? TempDsTo { get; set; }
        public DateTime? TempDsFrom { get; set; }
        public string? CargoWeightUnit { get; set; }
        public string? FinalDestinationNm { get; set; }
        public string? GrossWeightUnit { get; set; }
        public string? MeasurementUnit { get; set; }
        public string? NotifyParty1Addr { get; set; }
        public string? NotifyParty1Nm { get; set; }
        public string? TempDsFlg { get; set; }
        public int? TempDsPeriod { get; set; }
        public string? OriginalVoyNo { get; set; }
        public string? NaccsOpCd { get; set; }
        public int? OnceLandFlg { get; set; }
        public int? OriginalBlId { get; set; }
        public int? NaccsProcessFlg { get; set; }
        public string? NaccsCd { get; set; }
        public bool? IsPlanedInspection { get; set; }
        public DateTime? NaccsSendDt { get; set; }
        public int? ReqId { get; set; }

        public virtual List<MstContainer> Containers { get; set; } = new();

        public bool IsFull
            => FreightformCd == "F";
    }
}
