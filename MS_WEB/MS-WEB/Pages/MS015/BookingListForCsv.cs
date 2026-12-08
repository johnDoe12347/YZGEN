namespace MS_WEB.Pages.MS015
{
    public class BookingListForCsv
    {
        public string ShippingCd { get; set; }
        public string BookingNo { get; set; }
        public string ShipperNm { get; set; }
        public string CommodityNmJpn { get; set; }
        public string LdServiceCd { get; set; }
        public string DsServiceCd { get; set; }
        public string ForwarderNm { get; set; }
        public string Por { get; set; }
        public string Pol { get; set; }
        public string Pot { get; set; }
        public string Pod { get; set; }
        public string FinalDestinationCd { get; set; }
        public int? DisplayQuantity { get; set; }
        public int? DeliveredQuantity { get; set; }
        public int? NotYetDeliveredQuantity { get; set; }
        public int? UnassignedQuantity { get; set; }
        public string FreightformCd { get; set; }
        public DateTime? CyOpenDate { get; set; }
        public string Remarks { get; set; }
        public string PermissionNo { get; set; }
        public DateTime? PermissionDate { get; set; }
    }
}
