namespace MS_WEB.Pages.MS046
{
    public class ExportExcelInformation
    {
        public string LoginUserCd { get; set; }
        public string ShippingCd { get; set; }
        public string ShippingNmJpn { get; set; }
        public string ImpOrExp { get; set; }
        public string VesselCd { get; set; }
        public string Voyage { get; set; }
        public DateTime Eta { get; set; }
        public int TotalContainersOf20ftContainer { get; set; }
        public int TotalDaysOf20ftContainer { get; set; }
        public int TotalContainersOf40ftContainer { get; set; }
        public int TotalDaysOf40ftContainer { get; set; }
        public List<ContainerInformation> ContainerList { get; set; } = new();

        public ExportExcelInformation()
        {
        }

    }
}
