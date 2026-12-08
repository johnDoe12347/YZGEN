using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS020
{
    public class FGProgressBooking
    {
        public FGProgressBooking(MstBooking mstBooking, List<MstContainer> containerList, List<YotWorkResult> workResultsVO, List<YotWorkResult> workResultsEI, List<MstPermission> permissionsList, List<MsmTerminal> terminalList)
        {
            BookingId = mstBooking.BookingId;
            BookingNo = mstBooking.BookingNo;
            ShippingCd = mstBooking.ShippingCd;
            ConsigneeNm = mstBooking.ConsigneeNm;
            CommodityNmJpn = mstBooking.CommodityNmJpn;
            ForwarderNm = mstBooking.ForwarderNm;
            Por = mstBooking.Por;
            Pol = mstBooking.Pol;
            Pot = mstBooking.Pot;
            Pod = mstBooking.Pod;
            FinalDestinationCd = mstBooking.FinalDestinationCd;

            var containerInfoIdList = containerList.FindByBookingIdAndShippingCd(BookingId, mstBooking.ShippingCd);
            Quantity = containerInfoIdList.Count();

            //CountEp
            var epCountPlan = permissionsList.FindCountEpPlanCountByContainerInfoIdList(containerInfoIdList);
            var epCountResult = permissionsList.FindCountEpResultCountByContainerInfoIdList(containerInfoIdList);
            CountEp = $"{epCountResult} / {epCountPlan}";

            //CountVO
            var voCountResult = workResultsVO.FindContainerCountByContainerInfoIdList(containerInfoIdList);
            var voCountPlan = containerList.FindByContainerInfoIdListAndReturnPlaceCd(containerInfoIdList, terminalList);
            CountVO = $"{voCountResult} / {voCountPlan}";

            //CountEi
            var eiCountResult = workResultsEI.FindContainerCountByContainerInfoIdList(containerInfoIdList);
            var eiCountPlan = containerList.FindByContainerInfoIdListAndPickUpPlaceCd(containerInfoIdList, terminalList);
            CountEI = $"{eiCountResult} / {eiCountPlan}";
        }

        public int BookingId { get; set; }
        public string BookingNo { get; set; }
        public string ConsigneeNm { get; set; }
        public string CommodityNmJpn { get; set; }
        public string ForwarderNm { get; set; }
        public string Por { get; set; }
        public string Pol { get; set; }
        public string Pot { get; set; }
        public string Pod { get; set; }
        public string FinalDestinationCd { get; set; }
        public string ShippingCd { get; set; }
        public int Quantity { get; set; }
        public string CountEp { get; set; }
        public string CountVO { get; set; }
        public string CountEI { get; set; }
    }
}