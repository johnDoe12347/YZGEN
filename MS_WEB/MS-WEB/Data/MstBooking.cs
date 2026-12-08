using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstBooking
    {
        public int BookingId { get; set; }
        public string? BookingNo { get; set; }
        public int? PortScheduleId { get; set; }
        public string? OperatorCd { get; set; }
        public string? OperatorNmJpn { get; set; }
        public string? ShippingCd { get; set; }
        public string? ShippingNmJpn { get; set; }
        public string? ShippingNmEng { get; set; }
        public string? ShippingAddr { get; set; }
        public string? VesselCd { get; set; }
        public string? VesselNmJpn { get; set; }
        public string? VesselNmEng { get; set; }
        public string? VoyageNo { get; set; }
        public string? BookingType { get; set; }
        public string? ReceiveType { get; set; }
        public string? DeliveryType { get; set; }
        public string? Por { get; set; }
        public string? Pot { get; set; }
        public string? Pol { get; set; }
        public string? Pod { get; set; }
        public string? FinalDestinationCd { get; set; }
        public string? ConsigneeNm { get; set; }
        public string? ConsigneeAddr { get; set; }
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
        public decimal? GrossWeight { get; set; }
        public string? GrossWeightUnit { get; set; }
        public decimal? CargoWeight { get; set; }
        public string? CargoWeightUnit { get; set; }
        public decimal? Measurement { get; set; }
        public string? SetTemperature { get; set; }
        public string? TemperatureUnit { get; set; }
        public string? VentilatorOpeningDiv { get; set; }
        public int? VentOpenRate { get; set; }
        public string? AmountOfVentilation { get; set; }
        public string? VentilationVolumeUnit { get; set; }
        public DateTime? DeliveryTerm { get; set; }
        public string? DsServiceCd { get; set; }
        public string? LdServiceCd { get; set; }
        public string? ForwarderCd { get; set; }
        public string? ForwarderNm { get; set; }
        public string? ForwarderAddress { get; set; }
        public string? FreightformCd { get; set; }
        public int? CyoOrCyaFlg { get; set; }
        public int? OnceLandFlg { get; set; }
        public int? CoastalTransportFlg { get; set; }
        public string? SpecialRemarksCd { get; set; }
        public string? PermissionInYard { get; set; }
        public string? Remarks { get; set; }
        public string? RemarksAdd { get; set; }
        public string? ReceiptPlaceCd { get; set; }
        public DateTime? PermissionDate { get; set; }
        public string? PermissionNo { get; set; }
        public DateTime? CyOpenDate { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public bool? IsDummy { get; set; }
        public string? DrayCd { get; set; }
        public string? DrayNmJpn { get; set; }
        public string? FinalDestinationNm { get; set; }
        public string? MeasurementUnit { get; set; }
        public string? OriginalVoyNo { get; set; }
        public int? PowerPlug { get; set; }
        public string? ShipperAddr { get; set; }
        public string? ShipperNm { get; set; }
        public int? NaccsProcessFlg { get; set; }
        public string? NaccsCd { get; set; }
        public DateTime? NaccsSendDt { get; set; }
        public int? ReqId { get; set; }
    }
}
