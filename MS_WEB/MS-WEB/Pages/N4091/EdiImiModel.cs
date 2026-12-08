namespace MS_WEB.Pages.N4091
{
    public class EdiImiModel
    {
        public string FileName { get; set; }
        public string CallSign { get; set; }
        public int BlId { get; set; }  
        public string Vessel_Cd { get; set; }
        public string Vessel_Nm_Jpn { get; set; }
        public string Vessel_Nm_En { get; set; }
        public string VoyageNo { get; set; }    //Line 10
        public string Operator_Nm_Jpn { get; set; }
        public int PortScheduleId { get; set; }
        public string NaccsCd { get; set; }         // Line 14
        public string ShippingCd { get; set; }         // Line 14
        public string Shipping_NM_Jpn { get; set; }    // Line 14
        public string Shipping_NM_En { get; set; }     // Line 14
        public string Pod { get; set; }            // Line 6
        public string PodBranchNo { get; set; }   // Line 7
        public string NaccsOperatorCd { get; set; } //line 8
        public string BlNo { get; set; }         //line 13
        public string Pol { get; set; }   //line 15
        public string FinalDestinationCode { get; set; }  //line 16
        public string FinalDestinationName { get; set; }    //line 17
        public string BlPot { get; set; }    //line 18
        public string ShipperCode { get; set; } // Line 20
        public string ShipperName { get; set; } // Line 21
        public string ShipperAddress { get; set; } // Line 22
        public string ConsigneeCode { get; set; } // Line 30
        public string ConsigneeName { get; set; } // Line 31
        public string ConsigneeAddress { get; set; } // Line 32
        public string NotifyPartyName { get; set; } // Line 41
        public string NotifyPartyAddress { get; set; } // Line 42
        public string NotifyParty1Name { get; set; } // Line 51
        public string NotifyParty1Address { get; set; } // Line 52
        public string CommodityNmEng { get; set; } // Line 60
        public string CommodityNmJp { get; set; } // Line 60
        public string HSCode { get; set; } // Line 61
        public string MarkingNumber { get; set; } // Line 62

        public int? Quantity { get; set; } // Line 63
        public string PackageUnitCode { get; set; } // Line 64
        public decimal? GrossWeight { get; set; } // Line 65
        public string GrossWeightUnitCode { get; set; } // Line 66
        public decimal? CargoWeight { get; set; } // Line 67
        public string CargoWeightUnitCode { get; set; } // Line 68
        public decimal? Measurement { get; set; } // Line 69
        public string MeasurementUnitCode { get; set; } // Line 70
        public string SpecialCargoCode { get; set; } // Line 72
        public string TempDsFlg { get; set; }       // Line 78
        public string TempDsReasonCd { get; set; }  // Line 79
        public string TempDsTo { get; set; }       // Line 80
        public string TransportFrom { get; set; }   // Line 81
        public string TransportTo { get; set; }     // Line 82
        public string TransportCd { get; set; }     // Line 83
        public string DeliveryPlaceCode { get; set; } // Line 84
        public string DeliveryPlaceName { get; set; } // Line 85
        public string BlortherLawCD_1 { get; set; } // Line 86
        public string BlortherLawCD_2 { get; set; } // Line 87
        public string BlortherLawCD_3 { get; set; } // Line 88
        public string BlortherLawCD_4 { get; set; } // Line 89
        public string BlortherLawCD_5 { get; set; } // Line 90
        public string Remarks { get; set; } // Line 78
        public string Article { get; set; } // Line 91

        // Container Information (Looping for lines 92-107)
        public List<EdiImiContainer> Containers { get; set; } = new List<EdiImiContainer>();
    }
}
