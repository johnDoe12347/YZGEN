using MS_WEB.Data;

namespace MS_WEB.Pages.MS001
{
    public class BlDataForGridView
    {
        public BlDataForGridView() { }
        public BlDataForGridView(
            MstBl mstBl,
            List<MstContainer> containers,
            List<MstPermission> permissions,
            MsmShippingLine shippingLine)
        {
            Bl = mstBl;
            BlId = mstBl.BlId;
            BlNo = mstBl.BlNo ?? "";
            PortScheduleId = mstBl.PortScheduleId ?? 0; ;
            ConsigneeNm = mstBl.ConsigneeNm ?? "";
            CommodityNmJpn = mstBl.CommodityNmJpn ?? "";
            Pol = mstBl.Pol ?? "";
            NaccsCd = mstBl?.NaccsCd ?? "";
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

            DsServiceCd = mstBl.DsServiceCd;
            ForwarderNm = mstBl.ForwarderNm;
            ShippingNmJpn = mstBl.ShippingNmJpn;
            NotifyPartyNm = mstBl.NotifyPartyNm;
            Marks = mstBl.Marks;
            Quantity = mstBl.Quantity;
            PackageCd = mstBl.PackageCd;
            GrossWeight = mstBl.GrossWeight;
            Measurement = mstBl.Measurement;
            OperatorNmJpn = mstBl.OperatorNmJpn;
            ForwarderCd = mstBl.ForwarderCd;
            HsCd = mstBl.HsCd;
            Pod = mstBl.Pod;
            CargoWeight = mstBl.CargoWeight;
            IsPlanedInspectionFlg = mstBl.IsPlanedInspection == true;
            NaccsProcessFlg = mstBl.NaccsProcessFlg;

            Permissions = permissions;

            if (permissions.Any())
            {
                var freeTimeStartDates = permissions
                .Select(x => x.FreetimeFrom)
                .Distinct()
                .ToArray();
                FreeTimeStartDate = freeTimeStartDates?.Length > 1 ? "-" : freeTimeStartDates?.First()?.ToString("yyyy/MM/dd");

                var freeTimeEndDates = permissions
                    .Select(x => x.FreetimeTo)
                    .Distinct()
                    .ToArray();
                FreeTimeEndDate = freeTimeEndDates?.Length > 1 ? "-" : freeTimeEndDates?.First()?.ToString("yyyy/MM/dd");

                var specialDemurrageFreeTimeDays = permissions
                    .Select(x => x.FreetimePeriod)
                    .Distinct()
                    .ToArray();
                SpecialDemurrageFreeTimeDays = specialDemurrageFreeTimeDays.Length > 1 ? "-" : specialDemurrageFreeTimeDays?.First()?.ToString();
            }
        }

        public MstBl Bl { get; private set; }
        public int PortScheduleId { get; set; } = 0;
        public int BlId { get; set; } = 0;
        public int ContainerTotal { get; set; } = 0;
        public int? ContainerInfoId { get; set; } = 0;
        public string? FreeTimeStartDate { get; set; }
        public string? FreeTimeEndDate { get; set; }
        public string? SpecialDemurrageFreeTimeDays { get; set; }
        public string BlNo { get; set; } = "";
        public string ContainerNo { get; set; } = "";
        public string ConsigneeNm { get; set; } = "";
        public string CommodityNmJpn { get; set; } = "";
        public string ContainerSize { get; set; } = "";
        public string ContainerType { get; set; } = "";
        public string DsServiceCd { get; set; } = "";
        public string ForwarderNm { get; set; } = "";
        public string ForwarderCd { get; set; } = "";
        public string Pol { get; set; } = "";
        public string NaccsCd { get; set; } = "";
        public string Remarks { get; set; } = "";
        public string ShippingCd { get; set; } = "";
        public string VesselCd { get; set; } = "";
        public string VoyageNo { get; set; } = "";
        public string BackColorShip { get; set; } = "";
        public string TextColorShip { get; set; } = "";
        public string? ShippingNmJpn { get; set; }
        public string? NotifyPartyNm { get; set; }
        public string? Marks { get; set; }
        public int? Quantity { get; set; }
        public string? PackageCd { get; set; }
        public decimal? GrossWeight { get; set; }
        public decimal? Measurement { get; set; }
        public string? OperatorNmJpn { get; set; }
        public bool? IsPlanedInspectionFlg { get; set; } = false;
        public string? HsCd { get; set; }
        public string? Pod { get; set; }
        public decimal? CargoWeight { get; set; }
        public int? NaccsProcessFlg { get; set; }
        public List<MstContainer> Containers { get; set; } = new();
        public List<MstPermission> Permissions { get; set; } = new();

        public bool HasContainer(MstContainer container) => container.Bls.FirstOrDefault() == Bl;
    }

    public class FreeTimeSetting
    {
        public List<int> BlIds { get; set; }
        public List<int> ContainerIds { get; set; }
        public int PortScheduleId { get; set; }
        public string ShippingCd { get; set; }
        public int ContainerTotal { get; set; } = 0;
    }
}
