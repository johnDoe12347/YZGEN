using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS018
{
    public class FGProgressBooking
    {
        public FGProgressBooking(MstBooking mstBooking, List<MstContainer> containerList, List<MstPermission> permissionsList,List<CtstWorkResult> workResultsList)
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
            var containerNoList = containerList.FindContainerNoListByBookingIdAndShippingCd(BookingId, mstBooking.ShippingCd);

            Quantity = containerInfoIdList.Count();
            GateOutDateCount = permissionsList.FindGateOutDate();
            GateInDateCount = workResultsList.FindCountByContainerNo(containerNoList);
            LdListNoCount = permissionsList.FindLdListNo();
            PermitNoCount = permissionsList.FindPermitNoByContainerInfoId(containerInfoIdList);

            var permissionInfo = permissionsList.FirstOrDefault(p =>
                p.BookingId == BookingId
                && p.PermitDate.HasValue);

            if (permissionInfo != null)
            {
                PermitDate = $"{permissionInfo.PermitDate:yyyy/MM/dd}";
                PermitNo = permissionInfo.PermitNo;
            }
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
        public int GateOutDateCount { get; set; }
        public int GateInDateCount { get; set; }
        public int LdListNoCount { get; set; }
        public int PermitNoCount { get; set; }
        public string PermitDate { get; set; }
        public string PermitNo { get; set; }
    }
}
