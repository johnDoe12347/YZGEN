using MS_WEB.Data;

namespace MS_WEB.Pages.MS133
{
    public class ForwardingContainerInfo
    {
        public ForwardingContainerInfo(MstContainer mstContainer, string forwardingNo)
        {
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = mstContainer.ContainerNo;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            ContainerHeight = mstContainer.ContainerHeight;
            ForwardingId = mstContainer.ForwardingId;
            ForwardingNo = forwardingNo;
            YardLocation = mstContainer.YardLocation;
        }

        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public int? ForwardingId { get; set; }
        public string ForwardingNo { get; set; }
        public string YardLocation { get; set; }
    }
}
