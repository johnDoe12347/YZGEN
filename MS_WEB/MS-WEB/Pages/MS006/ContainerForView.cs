using MS_WEB.Data;

namespace MS_WEB.Pages.MS006
{
    public class ContainerForView
    {
        public MstContainer MstContainer { get; private set; } = new();

        public int? ContainerInfoId => MstContainer.ContainerInfoId;
        public string? ContainerNo => MstContainer.ContainerNo;
        public string? ContainerSize => MstContainer.ContainerSize;
        public string? ContainerType => MstContainer.ContainerType;

        public ContainerForView()
        {
        }

        public ContainerForView(MstContainer mstContainer)
        {
            MstContainer = mstContainer;
        }
    }
}
