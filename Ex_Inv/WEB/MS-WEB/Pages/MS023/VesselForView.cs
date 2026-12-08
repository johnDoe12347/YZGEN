namespace MS_WEB.Pages.MS023
{
    public class VesselForView
    {
        public int BookingId { get; set; }
        public int PortScheduleIdBefore { get; set; }
        public int PortScheduleIdAfter { get; set; }
        public string ShippingCdBefore { get; set; }
        public string ShippingLineNmJpnBefore { get; set; }
        public string VesselCdAfter { get; set; }
        public string ExpVoyNoAfter { get; set; }
        public string VesselNmJpnBefore { get; set; }
        public string VesselNmJpnAfter { get; set; }
    }
}
