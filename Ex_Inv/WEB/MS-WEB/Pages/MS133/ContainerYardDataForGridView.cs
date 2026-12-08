using MS_WEB.Data;

namespace MS_WEB.Pages.MS133
{
    public class ContainerYardDataForGridView
    {
        public ContainerYardDataForGridView() { }

        public ContainerYardDataForGridView(MstContainer mstContainer, YotYard yotYard)
        {
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = mstContainer.ContainerNo;
            YardLocation = yotYard?.YardBlockId;
        }

        public int ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public string? YardLocation { get; set; }

        public ContainerYardDataForGridView Clone()
        {
            return new ContainerYardDataForGridView
            {
                ContainerInfoId = ContainerInfoId,
                ContainerNo = this.ContainerNo,
                YardLocation = this.YardLocation
            };
        }
    }
}
