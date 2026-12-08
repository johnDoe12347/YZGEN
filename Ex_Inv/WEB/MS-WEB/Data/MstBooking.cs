using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MST_BOOKING")]
    public partial class MstBooking
    {
        [Key]
        [Column("BOOKING_ID")]
        public int BookingId { get; set; }
        [Column("BOOKING_NO")]
        [StringLength(35)]
        public string? BookingNo { get; set; }
        [Column("PORT_SCHEDULE_ID")]
        public int? PortScheduleId { get; set; }
        [Column("OPERATOR_CD")]
        [StringLength(5)]
        public string? OperatorCd { get; set; }
        [Column("OPERATOR_NM_JPN")]
        [StringLength(50)]
        public string? OperatorNmJpn { get; set; }
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string? ShippingCd { get; set; }
        [Column("SHIPPING_NM_JPN")]
        [StringLength(50)]
        public string? ShippingNmJpn { get; set; }
        [Column("SHIPPING_NM_ENG")]
        [StringLength(50)]
        public string? ShippingNmEng { get; set; }
        [Column("SHIPPING_ADDR")]
        [StringLength(21)]
        public string? ShippingAddr { get; set; }
        [Column("VESSEL_CD")]
        [StringLength(5)]
        public string? VesselCd { get; set; }
        [Column("VESSEL_NM_JPN")]
        [StringLength(50)]
        public string? VesselNmJpn { get; set; }
        [Column("VESSEL_NM_ENG")]
        [StringLength(50)]
        public string? VesselNmEng { get; set; }
        [Column("VOYAGE_NO")]
        [StringLength(11)]
        public string? VoyageNo { get; set; }
        [Column("BOOKING_TYPE")]
        [StringLength(5)]
        public string? BookingType { get; set; }
        [Column("RECEIVE_TYPE")]
        [StringLength(4)]
        public string? ReceiveType { get; set; }
        [Column("DELIVERY_TYPE")]
        [StringLength(4)]
        public string? DeliveryType { get; set; }
        [Column("POR")]
        [StringLength(5)]
        public string? Por { get; set; }
        [Column("POT")]
        [StringLength(5)]
        public string? Pot { get; set; }
        [Column("POL")]
        [StringLength(5)]
        public string? Pol { get; set; }
        [Column("POD")]
        [StringLength(5)]
        public string? Pod { get; set; }
        [Column("FINAL_DESTINATION_CD")]
        [StringLength(5)]
        public string? FinalDestinationCd { get; set; }
        [Column("CONSIGNEE_NM")]
        [StringLength(50)]
        public string? ConsigneeNm { get; set; }
        [Column("CONSIGNEE_ADDR")]
        [StringLength(175)]
        public string? ConsigneeAddr { get; set; }
        [Column("COMMODITY_NM_ENG")]
        [StringLength(100)]
        public string? CommodityNmEng { get; set; }
        [Column("COMMODITY_NM_JPN")]
        [StringLength(100)]
        public string? CommodityNmJpn { get; set; }
        [Column("DANGER_IMDG1")]
        [StringLength(3)]
        public string? DangerImdg1 { get; set; }
        [Column("DANGER_IMDG2")]
        [StringLength(3)]
        public string? DangerImdg2 { get; set; }
        [Column("DANGER_IMDG3")]
        [StringLength(3)]
        public string? DangerImdg3 { get; set; }
        [Column("DANGER_IMDG4")]
        [StringLength(3)]
        public string? DangerImdg4 { get; set; }
        [Column("DANGER_IMDG5")]
        [StringLength(3)]
        public string? DangerImdg5 { get; set; }
        [Column("DANGER_UN1")]
        [StringLength(4)]
        public string? DangerUn1 { get; set; }
        [Column("DANGER_UN2")]
        [StringLength(4)]
        public string? DangerUn2 { get; set; }
        [Column("DANGER_UN3")]
        [StringLength(4)]
        public string? DangerUn3 { get; set; }
        [Column("DANGER_UN4")]
        [StringLength(4)]
        public string? DangerUn4 { get; set; }
        [Column("DANGER_UN5")]
        [StringLength(4)]
        public string? DangerUn5 { get; set; }
        [Column("HS_CD")]
        [StringLength(10)]
        public string? HsCd { get; set; }
        [Column("QUANTITY")]
        public int? Quantity { get; set; }
        [Column("PACKAGE_CD")]
        [StringLength(2)]
        public string? PackageCd { get; set; }
        [Column("GROSS_WEIGHT")]
        [Precision(9, 3)]
        public decimal? GrossWeight { get; set; }
        [Column("GROSS_WEIGHT_UNIT")]
        [StringLength(2)]
        public string? GrossWeightUnit { get; set; }
        [Column("CARGO_WEIGHT")]
        [Precision(9, 3)]
        public decimal? CargoWeight { get; set; }
        [Column("CARGO_WEIGHT_UNIT")]
        [StringLength(2)]
        public string? CargoWeightUnit { get; set; }
        [Column("MEASUREMENT")]
        public int? Measurement { get; set; }
        [Column("SET_TEMPERATURE")]
        [StringLength(8)]
        public string? SetTemperature { get; set; }
        [Column("TEMPERATURE_UNIT")]
        [StringLength(1)]
        public string? TemperatureUnit { get; set; }
        [Column("DELIVERY_TERM", TypeName = "timestamp without time zone")]
        public DateTime? DeliveryTerm { get; set; }
        [Column("DS_SERVICE_CD")]
        [StringLength(10)]
        public string? DsServiceCd { get; set; }
        [Column("LD_SERVICE_CD")]
        [StringLength(10)]
        public string? LdServiceCd { get; set; }
        [Column("FORWARDER_CD")]
        [StringLength(5)]
        public string? ForwarderCd { get; set; }
        [Column("FORWARDER_NM")]
        [StringLength(50)]
        public string? ForwarderNm { get; set; }
        [Column("FORWARDER_ADDRESS")]
        [StringLength(100)]
        public string? ForwarderAddress { get; set; }
        [Column("FREIGHTFORM_CD")]
        [StringLength(3)]
        public string? FreightformCd { get; set; }
        [Column("CYO_OR_CYA_FLG")]
        public int? CyoOrCyaFlg { get; set; }
        [Column("ONCE_LAND_FLG")]
        public int? OnceLandFlg { get; set; }
        [Column("COASTAL_TRANSPORT_FLG")]
        public int? CoastalTransportFlg { get; set; }
        [Column("SPECIAL_REMARKS_CD")]
        [StringLength(5)]
        public string? SpecialRemarksCd { get; set; }
        [Column("PERMISSION_IN_YARD")]
        [StringLength(1)]
        public string? PermissionInYard { get; set; }
        [Column("REMARKS")]
        [StringLength(100)]
        public string? Remarks { get; set; }
        [Column("REMARKS_ADD")]
        [StringLength(100)]
        public string? RemarksAdd { get; set; }
        [Column("RECEIPT_PLACE_CD")]
        [StringLength(5)]
        public string? ReceiptPlaceCd { get; set; }
        [Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        [Column("LAST_UPDATED_BY_CD")]
        [StringLength(256)]
        public string? LastUpdatedByCd { get; set; }
        [Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        [Column("UPDATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? UpdateDt { get; set; }
        [Column("IS_DUMMY")]
        public bool? IsDummy { get; set; }
        [Column("SECOND_VESSEL_CD")]
        [StringLength(5)]
        public string? SecondVesselCd { get; set; }
    }
}
