namespace MS_WEB.Pages.MS129
{
    public class FGEmptyVanContainerInfo
    {
        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public string PackageCd { get; set; }
        public string ContainerRemark { get; set; }
        public string CommodityNmJpn { get; set; }
        public string HsCd { get; set; }

        public string HsCdString
        {
            get
            {
                return string.IsNullOrEmpty(CommodityNmJpn) ? $"{HsCd}" : $"{HsCd} : {CommodityNmJpn}";
            }
        }

        public string LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
