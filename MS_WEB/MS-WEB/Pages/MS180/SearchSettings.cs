namespace MS_WEB.Pages.MS180
{
    public class SearchSettings
    {
        public string? VesselCode { get; set; }
        public string? VoyageNo { get; set; }
        public string? ShippingCode { get; set; }
        public string? FreightformCode { get; set; } = "None";
        public bool IsReefer { get; set; } = false;
        public bool IsDanger { get; set; } = false;
        public bool IsOverSize { get; set; } = false;
        public string? GroupListNo { get; set; }

        public string[] BlNos = new string[12];
    }
}
