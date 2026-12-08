using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS018
{
    public class FGProgressShipping
    {
        public FGProgressShipping(string shippingCd, List<MstBooking> bookingList, List<MstContainer> containerList, List<MstPermission> permissionList, List<CtstWorkResult> workResultList)
        {
            var bookingIdList = bookingList.FindByShippingCd(shippingCd);
            var containerInfoIdList = containerList.FindByBookingIdListAndShippingCd(bookingIdList, shippingCd);
            var containerNoList = containerList.FindContainerNoListByBookingIdListAndShippingCd(bookingIdList, shippingCd);

            ShippingCd = shippingCd;
            Quantity = containerInfoIdList.Count();
            GateOutDateCount = permissionList.FindGateOutDate();
            GateInDateCount = workResultList.FindCountByContainerNo(containerNoList);
            PermitNoCount = permissionList.FindPermitNoByContainerInfoId(containerInfoIdList);
            LdListNoCount = permissionList.FindLdListNo();
        }

        public string ShippingCd { get; set; }
        public int Quantity { get; set; }
        public int GateOutDateCount { get; set; }
        public int GateInDateCount { get; set; }
        public int PermitNoCount { get; set; }
        public int LdListNoCount { get; set; }
    }
}
