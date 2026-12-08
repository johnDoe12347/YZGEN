namespace MS_WEB.Pages.MS046
{
    public class ReeferMoniteringForView
    {
        public string? ContainerNo { get; set; }
        public string? VesselCd { get; set; }
        public string? ImportVoyageNo { get; set; }
        public string? ExportVoyageNo { get; set; }
        public int MonitoringTimeValue { get; set; }
        
        public ReeferMoniteringForView()
        {
            ContainerNo = null;
            VesselCd = null;
            ImportVoyageNo = null;
            ExportVoyageNo = null;
            MonitoringTimeValue = MonitoringTimeSettingRange.CommonMethod.Value;
        }
    }
}
