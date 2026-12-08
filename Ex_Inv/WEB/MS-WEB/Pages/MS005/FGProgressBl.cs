using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS005
{
    public class FGProgressBl
    {
        public FGProgressBl(MstBl bl, List<MstContainer> containerList, List<MstPermission> permissionList,
            List<YotWorkResult> workResultsIO, List<YotWorkResult> workResultsVI, List<MsmTerminal> terminalList)
        {
            Bl = bl;
            BlId = bl.BlId;
            BlNo = bl.BlNo;
            ShippingCd = bl.ShippingCd;
            ConsigneeNm = bl.ConsigneeNm;
            CommodityNmJpn = bl.CommodityNmJpn;
            Pol = bl.Pol;

            var containerInfoIdList = containerList.FindByBlIdAndShippingCd(BlId, bl.ShippingCd);
            var fullContainerInfoIdList = containerList.FindFullContainerByBlIdAndShippingCd(BlId, bl.ShippingCd);

            Quantity = containerInfoIdList.Count();

            var dsCountResult = permissionList.FindByContainerInfoIdList(containerInfoIdList);
            CountDS = $"{dsCountResult} / {Quantity}";

            var ioCountResult = workResultsIO.FindContainerCountByContainerInfoIdList(fullContainerInfoIdList);
            CountIO = $"{ioCountResult} / {fullContainerInfoIdList.Count()}";

            var viCountResult = workResultsVI.FindContainerCountByContainerInfoIdList(containerInfoIdList);
            var containerCountPlan = containerList.FindByContainerInfoIdListAndReturnPlaceCd(containerInfoIdList, terminalList);
            CountVI = $"{viCountResult} / {containerCountPlan}";
        }

        public MstBl Bl { get; private set; }
        public int BlId { get; set; }
        public string BlNo { get; set; }
        public string ShippingCd { get; set; }
        public string ConsigneeNm { get; set; }
        public string CommodityNmJpn { get; set; }
        public string Pol { get; set; }
        public int Quantity { get; set; }
        public string CountDS { get; set; }
        public string CountIO { get; set; }
        public string CountVI { get; set; }
    }
}
