namespace MS_WEB.Pages.MS001
{
    public class CybContainerData
    {
        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public string Seal1 { get; set; }
        public string Seal2 { get; set; }
        public string Seal3 { get; set; }
        public string Seal4 { get; set; }
        public string Seal5 { get; set; }
        public string Seal6 { get; set; }
        public string? DsServiceCd { get; set; }
        public List<int> bls { get; set; }
    }
}
