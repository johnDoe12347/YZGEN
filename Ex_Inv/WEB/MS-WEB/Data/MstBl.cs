using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MST_BL")]
    public partial class MstBl
    {
        [Key]
        [Column("BL_ID")]
        public int BlId { get; set; }
        [Column("BL_NO")]
        [StringLength(35)]
        public string? BlNo { get; set; }
        [Column("PORT_SCHEDULE_ID")]
        public int? PortScheduleId { get; set; }
        [Column("CONTAINER_INFO_ID")]
        public int? ContainerInfoId { get; set; }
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
        [Column("BL_TYPE")]
        [StringLength(5)]
        public string? BlType { get; set; }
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
        [Column("SHIPPER_NM")]
        [StringLength(50)]
        public string? ShipperNm { get; set; }
        [Column("SHIPPER_ADDR")]
        [StringLength(175)]
        public string? ShipperAddr { get; set; }
        [Column("CONSIGNEE_NM")]
        [StringLength(50)]
        public string? ConsigneeNm { get; set; }
        [Column("CONSIGNEE_ADDR")]
        [StringLength(175)]
        public string? ConsigneeAddr { get; set; }
        [Column("NOTIFY_PARTY_NM")]
        [StringLength(50)]
        public string? NotifyPartyNm { get; set; }
        [Column("NOTIFY_PARTY_ADDR")]
        [StringLength(175)]
        public string? NotifyPartyAddr { get; set; }
        [Column("MARKS")]
        [StringLength(14)]
        public string? Marks { get; set; }
        [Column("COMMODITY_NM_ENG")]
        [StringLength(350)]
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
        [Column("CARGO_WEIGHT")]
        [Precision(9, 3)]
        public decimal? CargoWeight { get; set; }
        [Column("MEASUREMENT")]
        public int? Measurement { get; set; }
        [Column("SET_TEMPERATURE")]
        [StringLength(8)]
        public string? SetTemperature { get; set; }
        [Column("TEMPERATURE_UNIT")]
        [StringLength(1)]
        public string? TemperatureUnit { get; set; }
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
        [Column("DS_SERVICE")]
        [StringLength(30)]
        public string? DsService { get; set; }
        [Column("GROSS_WEIGHT")]
        [Precision(9, 3)]
        public decimal? GrossWeight { get; set; }
        [Column("PERMISSION_IN_YARD")]
        [StringLength(1)]
        public string? PermissionInYard { get; set; }
        [Column("COASTAL_TRANSPORT_FLG")]
        public int? CoastalTransportFlg { get; set; }
        [Column("SPECIAL_REMARKS_CD")]
        [StringLength(5)]
        public string? SpecialRemarksCd { get; set; }
        [Column("REMARKS")]
        [StringLength(100)]
        public string? Remarks { get; set; }
        [Column("REMARKS_ADD")]
        [StringLength(100)]
        public string? RemarksAdd { get; set; }
        [Column("SPECIAL_DETENSION_FREETIME_DAYS")]
        public int? SpecialDetensionFreetimeDays { get; set; }
        [Column("SPECIAL_DEMURRAGE_FREETIME_DAYS")]
        public int? SpecialDemurrageFreetimeDays { get; set; }
        [Column("MARK_NO")]
        [StringLength(140)]
        public string? MarkNo { get; set; }
        [Column("TEMP_DS_REASON_CD")]
        [StringLength(3)]
        public string? TempDsReasonCd { get; set; }
        [Column("TEMP_DS_FROM")]
        public int? TempDsFrom { get; set; }
        [Column("TEMP_DS_TO")]
        public int? TempDsTo { get; set; }
        [Column("TRANSPORT_CD")]
        [StringLength(2)]
        public string? TransportCd { get; set; }
        [Column("TRANSPORT_FROM", TypeName = "timestamp without time zone")]
        public DateTime? TransportFrom { get; set; }
        [Column("TRANSPORT_TO", TypeName = "timestamp without time zone")]
        public DateTime? TransportTo { get; set; }
        [Column("PLACE_OF_ARRIVAL_CD")]
        [StringLength(5)]
        public string? PlaceOfArrivalCd { get; set; }
        [Column("PLACE_OF_ARRIVAL_NM")]
        [StringLength(35)]
        public string? PlaceOfArrivalNm { get; set; }
        [Column("RETURN_PLACE_CD")]
        [StringLength(5)]
        public string? ReturnPlaceCd { get; set; }
        [Column("OTHER_LAW_CD_1")]
        [StringLength(2)]
        public string? OtherLawCd1 { get; set; }
        [Column("OTHER_LAW_CD_2")]
        [StringLength(2)]
        public string? OtherLawCd2 { get; set; }
        [Column("OTHER_LAW_CD_3")]
        [StringLength(2)]
        public string? OtherLawCd3 { get; set; }
        [Column("OTHER_LAW_CD_4")]
        [StringLength(2)]
        public string? OtherLawCd4 { get; set; }
        [Column("OTHER_LAW_CD_5")]
        [StringLength(2)]
        public string? OtherLawCd5 { get; set; }
        [Column("ARTICLE")]
        [StringLength(140)]
        public string? Article { get; set; }
        [Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        [Column("LAST_UPDATED_BY_CD")]
        [StringLength(256)]
        public string? LastUpdatedByCd { get; set; }
        [Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        [Column("UPDATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? UpdateDt { get; set; }
        public List<MstContainer> Containers { get; set; } = new List<MstContainer>();
        [Column("SECOND_VESSEL_CD")]
        [StringLength(5)]
        public string? SecondVesselCd { get; set; }
        [Column("SECOND_VOYAGE_NO")]
        [StringLength(11)]
        public string? SecondVoyageNo { get; set; }

        public bool IsFull
            => FreightformCd == "F";
    }
}
