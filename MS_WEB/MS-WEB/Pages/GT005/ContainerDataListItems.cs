using MS_WEB.Data;

namespace MS_WEB.Pages.GT005
{
    public class ContainerDataListItems
    {
        public ContainerDataListItems() { }

        public ContainerDataListItems(MstContainer container, MstPortschedule portSchedule, string yardLocation, string cargoHandling, string berthCd)
        {
            ContainerInfoId = container.ContainerInfoId;
            ContainerNo = container?.ContainerNo;
            ContainerSize = container?.ContainerSize;
            ContainerType = container?.ContainerType;
            FreightFormCd = container?.FreightformCd;
            AsDryFlg = container?.AsDryFlg.GetValueOrDefault();
            YardLocation = yardLocation;
            CargoHandling = cargoHandling;
            BerthCd = berthCd;
        }

        public int ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? FreightFormCd { get; set; }
        public string? BerthCd { get; set; }
        public int? AsDryFlg { get; set; }
        public string? YardLocation { get; set; }
        public string? CargoHandling { get; set; }
    }
}
