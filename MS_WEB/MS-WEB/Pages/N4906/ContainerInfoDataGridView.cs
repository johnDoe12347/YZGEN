using MS_WEB.Data;

namespace MS_WEB.Pages.N4906
{
    public class ContainerInfoDataGridView
    {
        public ContainerInfoDataGridView() { }

        public ContainerInfoDataGridView(MstContainer container, int bookingId, MsmNaccsTypeChange naccsTypeChange,int reqGroupId)
        {
            ReqGroupId = reqGroupId;
            BookingId = bookingId;
            ContainerInfoId = container.ContainerInfoId;
            ContainerNo = container.ContainerNo?.Length > 12 ? container.ContainerNo?.Substring(0, 12) : container.ContainerNo;
            SealNo = container.Seal1;
            NaccsContainerSizeCd = naccsTypeChange.NaccsContainerSizeCd + naccsTypeChange.NaccsContainerHeightCd;
            NaccsContainerTypeCd = naccsTypeChange.NaccsContainerTypeCd;
        }

        public int ReqGroupId { get; set; }
        public int BookingId { get; set; }
        public int ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public string? SealNo { get; set; }
        public string? NaccsContainerSizeCd { get; set; }
        public string? NaccsContainerTypeCd { get; set; }
    }
}
