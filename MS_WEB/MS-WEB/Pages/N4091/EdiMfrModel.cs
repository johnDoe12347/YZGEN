namespace MS_WEB.Pages.N4091
{
    public class EdiMfrModel
    {
        public int BlId { get; set; }
        public bool IsMFR { get; set; }
        public string FileName { get; set; }
        public string CallSign { get; set; }
        public string Vessel_Cd { get; set; }
        public string Vessel_Nm_Jpn { get; set; }
        public string Vessel_Nm_En { get; set; }
        public string VoyageNo { get; set; }    //Line 9
        public string Operator_Nm_Jpn { get; set; }
        public int PortScheduleId { get; set; }
        public string NaccsCd { get; set; }         // Line 10
        public string ShippingCd { get; set; }         // Line 10
        public string Shipping_NM_Jpn { get; set; }    // Line 10
        public string Shipping_NM_En { get; set; }     // Line 10
        public string Pod { get; set; }            // Line 11
        public string PodBranchNo { get; set; }   // Line 12
        public string NaccsOperatorCd { get; set; } //line 14
        public string BlNo { get; set; }         //line 15
        public string Pol { get; set; }   //line 16
        public string FinalDestinationCode { get; set; }  //line 17
        public string FinalDestinationName { get; set; }    //line 18
        public string BlPot { get; set; }    //line 19
        public string ShipperCode { get; set; } // Line 21
        public string ShipperName { get; set; } // Line 22
        public string ShipperAddress { get; set; } // Line 23
        public string ConsigneeCode { get; set; } // Line 31
        public string ConsigneeName { get; set; } // Line 32
        public string ConsigneeAddress { get; set; } // Line 33
        public string NotifyPartyName { get; set; } // Line 42
        public string NotifyPartyAddress { get; set; } // Line 43
        public string NotifyParty1Name { get; set; } // Line 52
        public string NotifyParty1Address { get; set; } // Line 53
        public string CommodityNmEng { get; set; } // Line 61
        public string CommodityNmJp { get; set; } // Line 61
        public string HSCode { get; set; } // Line 62
        public string MarkingNumber { get; set; } // Line 63

        public int? Quantity { get; set; } // Line 64
        public string PackageUnitCode { get; set; } // Line 65
        public decimal? GrossWeight { get; set; } // Line 66
        public string GrossWeightUnitCode { get; set; } // Line 67
        public decimal? CargoWeight { get; set; } // Line 68
        public string CargoWeightUnitCode { get; set; } // Line 69
        public decimal? Measurement { get; set; } // Line 70
        public string MeasurementUnitCode { get; set; } // Line 71
        public string SpecialCargoCode { get; set; } // Line 73
        public string TempDsFlg { get; set; }       // Line 79
        public string TempDsReasonCd { get; set; }  // Line 80
        public string TempDsTo { get; set; }       // Line 81
        public string TransportFrom { get; set; }   // Line 82
        public string TransportTo { get; set; }     // Line 83
        public string TransportCd { get; set; }     // Line 84
        public string DeliveryPlaceCode { get; set; } // Line 85
        public string DeliveryPlaceName { get; set; } // Line 86
        public string BlortherLawCD_1 { get; set; } // Line 87
        public string BlortherLawCD_2 { get; set; } // Line 88
        public string BlortherLawCD_3 { get; set; } // Line 89
        public string BlortherLawCD_4 { get; set; } // Line 90
        public string BlortherLawCD_5 { get; set; } // Line 91
        public string Remarks { get; set; } // Line 78
        public string Article { get; set; } // Line 92

        // Container Information (Looping for lines 93-108)
        public List<EdiMfrContainer> Containers { get; set; } = new List<EdiMfrContainer>();
    }
}
