using MS_WEB.Data;

namespace MS_WEB.Pages.MS001
{
    public class BlDataForGridView
    {
        public BlDataForGridView() { }
        public BlDataForGridView(
            MstBl mstBl,
            List<MstContainer> containers,
            MsmShippingLine shippingLine)
        {
            Bl = mstBl;
            BlId = mstBl.BlId;
            BlNo = mstBl.BlNo ?? "";
            PortScheduleId = mstBl.PortScheduleId ?? 0; ;
            ConsigneeNm = mstBl.ConsigneeNm ?? "";
            CommodityNmJpn = mstBl.CommodityNmJpn ?? "";
            Pol = mstBl.Pol ?? "";
            NaccsCd = shippingLine?.NaccsCd ?? "";
            Remarks = mstBl.Remarks ?? "";
            ShippingCd = mstBl.ShippingCd ?? "";
            VesselCd = mstBl.VesselCd ?? "";
            VoyageNo = mstBl.VoyageNo ?? "";
            TextColorShip = shippingLine?.TextColor ?? "";
            BackColorShip = shippingLine?.BackColor ?? "";

            if (!containers.Any())
                return;

            Containers = containers;
            ContainerTotal = containers.Count;

            var representativeContainer = containers.First();
            ContainerInfoId = representativeContainer.ContainerInfoId;
            ContainerNo = representativeContainer.ContainerNo ?? "";

            ContainerSize = representativeContainer.ContainerSize ?? "";
            var blContainsMultipleSizeContainers = containers
                .Any(container =>
                    !string.IsNullOrWhiteSpace(container.ContainerSize)
                    && container.ContainerSize != representativeContainer.ContainerSize);
            ContainerSize = blContainsMultipleSizeContainers ? "-" : representativeContainer.ContainerSize;

            var blContainsMultipleTypeContainers = containers
                .Any(container =>
                    !string.IsNullOrWhiteSpace(container.ContainerType)
                    && container.ContainerType != representativeContainer.ContainerType);
            ContainerType = blContainsMultipleTypeContainers ? "-" : representativeContainer.ContainerType;

            SpecialDemurrageFreeTimeDays = mstBl.SpecialDemurrageFreetimeDays.GetValueOrDefault();
            DsServiceCd = mstBl.DsServiceCd;
            ForwarderNm = mstBl.ForwarderNm;
        }

        public MstBl Bl { get; private set; }
        public int PortScheduleId { get; set; } = 0;
        public int BlId { get; set; } = 0;
        public int ContainerTotal { get; set; } = 0;
        public int? ContainerInfoId { get; set; } = 0;
        public int? SpecialDemurrageFreeTimeDays { get; set; }
        public string BlNo { get; set; } = "";
        public string ContainerNo { get; set; } = "";
        public string ConsigneeNm { get; set; } = "";
        public string CommodityNmJpn { get; set; } = "";
        public string ContainerSize { get; set; } = "";
        public string ContainerType { get; set; } = "";
        public string DsServiceCd { get; set; } = "";
        public string ForwarderNm { get; set; } = "";
        public string Pol { get; set; } = "";
        public string NaccsCd { get; set; } = "";
        public string Remarks { get; set; } = "";
        public string ShippingCd { get; set; } = "";
        public string VesselCd { get; set; } = "";
        public string VoyageNo { get; set; } = "";
        public string BackColorShip { get; set; } = "";
        public string TextColorShip { get; set; } = "";
        public List<MstContainer> Containers { get; set; } = new();

        public bool HasContainer(MstContainer container) => container.Bls.FirstOrDefault() == Bl;
    }
}
