namespace MS_WEB.Pages.MS176
{
    public class ContainerSpecificationForMS176
    {
        public ContainerSpecificationForMS176(string containerSize, string containerType, string containerHeight)
        {
            ContainerSize = containerSize;
            ContainerType = containerType;
            ContainerHeight = containerHeight;
        }

        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
    }
}
