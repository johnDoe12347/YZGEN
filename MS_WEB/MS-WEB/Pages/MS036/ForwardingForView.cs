namespace MS_WEB.Pages.MS036
{
    public class ForwardingForView
    {
        public int ForwardingId { get; set; }
        public string ShippingCd { get; set; }
        public string ShippingNmJpn { get; set; }
        public string ForwardingNo { get; set; }
        public string VesselCd { get; set; }
        public string VesselNmJpn { get; set; }
        public string ForwardingFrom { get; set; }
        public string ForwardingFromNmJpn { get; set; }
        public string ForwardingTo { get; set; }
        public string ForwardingToNmJpn { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string RankCd { get; set; }
        public string ContainerNo { get; set; }
        public string VoyageNo { get; set; }
        public string Remarks { get; set; }
        public int ForwardingDiv { get; set; } = 1;
        public DateTime? ForwardingDate { get; set; } = DateTime.Now.Date;
        public DateTime? UpdateDt { get; set; }
    }
}
