namespace MS_WEB.Pages.MS046
{
    public class ContainerInformation
    {
        public int ContainerInfoId { get; set; }
        public string? OnceLandShift { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string ContainerNo { get; set; } = null!;
        public string ContainerSize { get; set; } = null!;
        public string ContainerType { get; set; } = null!;
        public string Ventilation { get; set; } = null!;
        public string? SetTemperature { get; set; }
        public string? ReeferUnit { get; set; }
        public DateTime? StartDate { get; set; }
        public string? RecTemperature { get; set; }
        public DateTime? EndDate { get; set; }
        public string? EndTemperature { get; set; }
        public int MeasurementDays { get; set; }
        public List<DailyMonitoringInformation> DailyMonitoringList { get; set; } = new();
    }
}
