namespace MS_WEB.Pages.MS001
{
    public class ContainerInfoIdListData
    {
        public ContainerInfoIdListData() { }

        public ContainerInfoIdListData(List<int> containerInfoId)
        {
            ContainerInfoIds = containerInfoId;
        }

        public ContainerInfoIdListData(int blId, List<int> containerInfoId)
        {
            BlId = blId;
            ContainerInfoIds = containerInfoId;
        }

        public int BlId { get; set; }
        public List<int> ContainerInfoIds { get; set; } = new List<int>();
    }
}
