namespace MS_WEB.Pages.MS042
{
    public class InspectionDataForSearch
    {
        public int Trade { get; set; } = 1;
        public string VesselCd { get; set; }
        public string VoyageNo { get; set; }
        public DateTime InspectionDate { get; set; } = DateTime.Now.Date;
        public string InspectionCd { get; set; }
        public int InspectionCompletion { get; set; }
        public List<int> ContainerInfoIdList { get; set; } = new List<int>();
    }
}
