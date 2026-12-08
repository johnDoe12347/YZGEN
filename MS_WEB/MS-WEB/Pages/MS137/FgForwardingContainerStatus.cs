using MS_WEB.Data;

namespace MS_WEB.Pages.MS137
{
    public class FgForwardingContainerStatus
    {
        public FgForwardingContainerStatus(MstContainer mstContainer)
        {
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = mstContainer.ContainerNo;
            InventoryStatus = mstContainer.InventoryStatus;
        }

        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string InventoryStatus { get; set; }
    }
}
