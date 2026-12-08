using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS005
{
    public class BlDataForGridView
    {
        public BlDataForGridView() { }

        public BlDataForGridView(
            string shippingCd,
            MstBl mstBl,
            List<MstBl> blList,
            List<MstContainer> containers,
            List<MstPermission> permissionList)
        {
            Bl = mstBl;
            BlId = mstBl.BlId;
            BlNo = mstBl.BlNo ?? "";
            PortScheduleId = mstBl.PortScheduleId ?? 0; ;
            ConsigneeNm = mstBl.ConsigneeNm ?? "";
            CommodityNmJpn = mstBl.CommodityNmJpn ?? "";
            Pol = mstBl.Pol ?? "";
            ShippingCd = mstBl.ShippingCd ?? "";

            if (!containers.Any())
                return;

            var blIdList = blList.FindByShippingCd(shippingCd);
            var containerInfoIdList = containers.FindByBlIdListAndShippingCd(blIdList, shippingCd);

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

            CountDS = permissionList.FindByContainerInfoIdList(containerInfoIdList);

            var permission = permissionList.FindDoDateByBlId(BlId);
            DoDate = permission?.DoDate.ToString("yyyy/MM/dd") ?? string.Empty;

            IcoltPermissionDate = permission?.IcoltPermissionDate.ToString("yyyy/MM/dd") ?? string.Empty;
            CountGateInDate = permissionList.FindContainerByGateInDate(containerInfoIdList);
            CountGateInFlg = permissionList.FindContainerByGateInFlg(containerInfoIdList);
            PermitFlg = permission?.DoPermitFlg;
            DoId = permission?.DoId;
            Ic = permission?.IcoltDiv.GetValueOrDefault() == 0 ? permission?.IcoltPermissionNo : "";
            Olt = permission?.IcoltDiv.GetValueOrDefault() == 1 ? permission?.IcoltPermissionNo : "";
        }

        public MstBl Bl { get; private set; }
        public int PortScheduleId { get; set; } = 0;
        public int BlId { get; set; } = 0;
        public int? PermitFlg { get; set; }
        public int ContainerTotal { get; set; } = 0;
        public int? ContainerInfoId { get; set; } = 0;
        public string BlNo { get; set; } = "";
        public string ContainerNo { get; set; } = "";
        public string ConsigneeNm { get; set; } = "";
        public string CommodityNmJpn { get; set; } = "";
        public string ContainerSize { get; set; } = "";
        public string ContainerType { get; set; } = "";
        public string Pol { get; set; } = "";
        public string ShippingCd { get; set; } = "";
        public int CountDS { get; set; }
        public string IcoltPermissionDate { get; set; }
        public int CountGateInDate { get; set; }
        public int CountGateInFlg { get; set; }
        public string DoDate { get; set; }
        public bool Do => PermitFlg == 1;
        public string DoId { get; set; }
        public string Ic { get; set; }
        public string Olt { get; set; }
        public List<MstContainer> Containers { get; set; } = new();
    }
}
