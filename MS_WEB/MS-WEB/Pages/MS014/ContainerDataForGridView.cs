namespace MS_WEB.Pages.MS014
{
    public class ContainerDataForGridView
    {
        public int PortScheduleId { get; set; }
        public int PermitId { get; set; }
        public int ContainerInfoId { get; set; }
        public int BookingId { get; set; }
        public string BookingNo { get; set; }
        public string ContainerNo { get; set; }
        public int? VanCount { get; set; }
        public int? AclCount { get; set; }
        public decimal? ActualWeight { get; set; }
        public decimal? VanWeight { get; set; }
        public decimal? AclWeight { get; set; }
        public decimal? VanCapacity { get; set; }
        public decimal? AclCapacity { get; set; }
        public DateTime? PermitDate { get; set; }
        public string DisplayPermitDate { get; set; }
        public string PermitNo { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
