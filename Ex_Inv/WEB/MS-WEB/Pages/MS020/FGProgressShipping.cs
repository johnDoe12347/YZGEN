using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS020
{
    public class FGProgressShipping
    {
        public FGProgressShipping(string shippingCd,List<MstBooking> bookingList, List<MsmTerminal> terminalList, List<MstContainer> containerList, List<YotWorkResult> workResultsVO, List<YotWorkResult> workResultsEI, List<MstPermission> permissionList, List<MsmShippingLine> shippingLine)
        {
           var bookingIdList = bookingList.FindByShippingCd(shippingCd);
           var containerInfoIdList = containerList.FindByBookingIdListAndShippingCd(bookingIdList, shippingCd);

           ShippingCd = shippingCd;
           Quantity = containerInfoIdList.Count();

           var voCountResult = workResultsVO.FindContainerCountByContainerInfoIdList(containerInfoIdList);
           var voCountPlan = containerList.FindByContainerInfoIdListAndPickUpPlaceCd(containerInfoIdList,terminalList);
           CountVO = $"{voCountResult} / {voCountPlan}";

           var eiCountResult = workResultsEI.FindContainerCountByContainerInfoIdList(containerInfoIdList);
           var eiCountPlan = containerList.FindByContainerInfoIdListAndReturnPlaceCd(containerInfoIdList, terminalList);
           CountEI = $"{eiCountResult} / {eiCountPlan}";

           var epCountResult = permissionList.FindCountEpResultCountByContainerInfoIdList(containerInfoIdList);
           var epCountPlan = permissionList.FindCountEpPlanCountByContainerInfoIdList(containerInfoIdList);
           CountEp = $"{epCountResult} / {epCountPlan}";
        }

        public string ShippingCd { get; set; }
        public int Quantity { get; set; }
        public string CountVO { get; set; }
        public string CountEI { get; set; }
        public string CountEp { get; set; }
    }
}
