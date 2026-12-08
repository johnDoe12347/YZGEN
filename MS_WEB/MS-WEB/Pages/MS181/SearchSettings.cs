namespace MS_WEB.Pages.MS181
{
    public class SearchSettings
    {
        public string? VesselCode { get; set; }
        public string? VoyageNo { get; set; }
        public string? ShippingCode { get; set; }
        public string? PortCode { get; set; }
        public string? FreightformCode { get; set; } = "None";
        public bool IsReefer { get; set; }
        public bool IsDanger { get; set; }
        public bool IsOverSize { get; set; }
        public string? GroupListNo { get; set; }

        public string[] BookingNos = new string[12];
    }
}