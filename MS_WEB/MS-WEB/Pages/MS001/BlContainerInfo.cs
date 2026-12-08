namespace MS_WEB.Pages.MS001
{
    public class BlContainerInfo
    {
        public BlContainerInfo() { }

        public BlContainerInfo(ContainerDataForGridView blContainerInfo)
        {
            ContainerInfoId = blContainerInfo.ContainerInfoId;
            ContainerNo = blContainerInfo.ContainerNo;
            BlNo = blContainerInfo.BlNo;
        }

        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string BlNo { get; set; }
        public string Dch { get; set; }
        public string? DM_1 { get; set; }
        public string? DM_2 { get; set; }
        public string? DM_3 { get; set; }
        public string? DM_4 { get; set; }
        public string? DM_5 { get; set; }
    }
}
