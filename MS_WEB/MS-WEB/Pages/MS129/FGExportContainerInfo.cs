namespace MS_WEB.Pages.MS129
{
    public class FGExportContainerInfo
    {
        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public string SpecialRemarksCd { get; set; }
        public bool? AsDryFlg { get; set; }
        public bool? DangerFlg { get; set; }
        public DateTime? CyOpenDate { get; set; }

        public string CyOpenDateString
        {
            get
            {
                return CyOpenDate?.ToString("yyyy/MM/dd") ?? "";
            }
        }
        public string LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
