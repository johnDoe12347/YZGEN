using MS_WEB.Data;

namespace MS_WEB.Pages.GT001
{
    public class ContainerDataListItem
    {
        public ContainerDataListItem() { }

        public ContainerDataListItem(MstContainer container, MstPortschedule portSchedule, string yardLocation, string cargoHandling, string berthCd)
        {
            ContainerInfoId = container.ContainerInfoId;
            ContainerNo = container?.ContainerNo;
            ContainerSize = container?.ContainerSize;
            ContainerType = container?.ContainerType;
            FreightFormCd = container?.FreightformCd;
            AsDryFlg = container?.AsDryFlg.GetValueOrDefault();
            BerthCd = berthCd;
            YardLocation = yardLocation;
            CargoHandling = cargoHandling;
            ReturnPlaceCd = container?.ReturnPlaceCd;
            ReturnPreplace = container?.ReturnPreplace;
        }

        public int ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerHeight { get; set; }
        public string? FreightFormCd { get; set; }
        public string? BerthCd { get; set; }
        public int? AsDryFlg { get; set; }
        public string? YardLocation { get; set; }
        public bool GateOutWhetherFlg { get; set; } = false;
        public string? TransportationDestination { get; set; }
        public string? CargoHandling { get; set; }
        public string? ReturnPlaceCd { get; set; }
        public string? ReturnPreplace { get; set; }
    }
}
