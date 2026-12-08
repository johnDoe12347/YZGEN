using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS005
{
    public class FGProgressShipping
    {
        public FGProgressShipping(string shippingCd, List<MstBl> blList, List<MstContainer> containerList, List<MstPermission> permissionList,
            List<YotWorkResult> workResultsIO, List<YotWorkResult> workResultsVI, List<MsmTerminal> terminalList)
        {
            var blIdList = blList.FindByShippingCd(shippingCd);
            var containerInfoIdList = containerList.FindByBlIdListAndShippingCd(blIdList, shippingCd);
            var fullContainerInfoIdList = containerList.FindFullContainerInfoIDListByBlIdListAndShippingCd(blIdList, shippingCd);

            ShippingCd = shippingCd;
            Quantity = containerInfoIdList.Count();

            var dsCountResult = permissionList.FindByContainerInfoIdList(containerInfoIdList);
            CountDS =  $"{dsCountResult} / {Quantity}";

            var ioCountResult = workResultsIO.FindContainerCountByContainerInfoIdList(fullContainerInfoIdList);
            CountIO = $"{ioCountResult} / {fullContainerInfoIdList.Count()}";

            var viCountResult = workResultsVI.FindContainerCountByContainerInfoIdList(containerInfoIdList);
            var containerCountPlan = containerList.FindByContainerInfoIdListAndReturnPlaceCd(containerInfoIdList, terminalList);
            CountVI = $"{viCountResult} / {containerCountPlan}";
        }

        public string ShippingCd { get; set; }
        public int Quantity { get; set; }
        public string CountDS { get; set; }
        public string CountIO { get; set; }
        public string CountVI { get; set; }
    }
}
