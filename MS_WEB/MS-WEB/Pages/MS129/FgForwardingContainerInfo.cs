using MS_WEB.Data;

namespace MS_WEB.Pages.MS129
{
    public class FGForwardingContainerInfo
    {
        public FGForwardingContainerInfo() { }

        public FGForwardingContainerInfo(MstContainer mstContaienr)
        {
            ContainerInfoId = mstContaienr.ContainerInfoId;
            ContainerNo = mstContaienr.ContainerNo;
            ContainerSize = mstContaienr.ContainerSize;
            ContainerType = mstContaienr.ContainerType;
            ContainerHeight = mstContaienr.ContainerHeight;
        }

        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
    }
}
