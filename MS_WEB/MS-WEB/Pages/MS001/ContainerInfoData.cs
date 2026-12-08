namespace MS_WEB.Pages.MS001
{
    public class ContainerInfoData
    {
        public ContainerInfoData() { }

        public ContainerInfoData(ContainerDataForGridView blContainer)
        {
            ContainerInfoId = blContainer.ContainerInfoId;
            BlId = blContainer.BlId;
            ContainerNo = blContainer.ContainerNo;
        }

        public int ContainerInfoId { get; set; }
        public int BlId { get; set; }
        public string ContainerNo { get; set; }
    }
}
