using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS005
{
    public class FGProgressShipping
    {
        public FGProgressShipping(string shippingCd, List<MstBl> blList, List<MstContainer> containerList, List<MstPermission> permissionList)
        {
            var blIdList = blList.FindByShippingCd(shippingCd);
            var containerInfoIdList = containerList.FindByBlIdListAndShippingCd(blIdList, shippingCd);

            ShippingCd = shippingCd;
            Quantity = containerInfoIdList.Count();
            IcCount = permissionList.FindContainerByIcolt(containerInfoIdList);
            CountDS = permissionList.FindByContainerInfoIdList(containerInfoIdList);
            CountGateInDate = permissionList.FindContainerByGateInDate(containerInfoIdList);
            CountGateInFlg = permissionList.FindContainerByGateInFlg(containerInfoIdList);
        }

        public string ShippingCd { get; set; }
        public int Quantity { get; set; }
        public int CountDS { get; set; }
        public int IcCount { get; set; }
        public int CountGateInDate { get; set; }
        public int CountGateInFlg { get; set; }
    }
}
