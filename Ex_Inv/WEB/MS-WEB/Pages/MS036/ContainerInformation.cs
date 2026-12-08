namespace MS_WEB.Pages.MS036
{
    public class ContainerInformation
    {
        public int RowNo { get; set; }
        public int ContainerInfoId { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public string RankCd { get; set; }
        public string ContainerNo { get; set; }
        public bool VanFlg { get; set; } = false;
        public string YardLocation { get; set; }
        public string GateInOutDate { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
