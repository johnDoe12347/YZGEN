using MS_WEB.Data;

namespace MS_WEB.Pages.GT007
{
    public class BookingContainer
    {
        public string? ContainerNo { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerHeight { get; set; }
        public string? VesselCd { get; set; }
        public string? VesselName { get; set; }
        public string? ExpVoyageNo { get; set; }
        public string? ShippingCd { get; set; }
        public string? ShippingNmEng { get; set; }
        public string? BookingNo { get; set; }
        public string? FreightformCd { get; set; }
        public string? Pod { get; set; }
        public string? FinalDestinationCd { get; set; }

        public MstBooking ConvertToMstBooking(string operatorCd)
        {
            return new MstBooking()
            {
                BookingNo = this.BookingNo,
                FreightformCd = this.FreightformCd,
                Pod = this.Pod,
                FinalDestinationCd = this.FinalDestinationCd,
                VesselCd = this.VesselCd,
                VesselNmEng = this.VesselName,
                ShippingCd = this.ShippingCd,
                ShippingNmJpn = this.ShippingNmEng,
                CreateDt = DateTime.Now,
                DeleteFlg = 0,
                LastUpdatedByCd = operatorCd,
            };
        }

        public MstContainer ConvertToMstContainer(string operatorCd)
        {
            return new MstContainer()
            {
                ContainerNo = this.ContainerNo,
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                ContainerHeight = this.ContainerHeight,
                VesselCd = this.VesselCd,
                VesselNmJpn = this.VesselName,
                ShippingCd = this.ShippingCd,
                ShippingNmJpn = this.ShippingNmEng,
                FinalDestinationCd = this.FinalDestinationCd,
                Pod = this.Pod,
                FreightformCd = this.FreightformCd,
                ImpOrExp = null,
                ManagementFlg = 0,
                CreateDt = DateTime.Now,
                DeleteFlg = 0,
                LastUpdatedByCd = operatorCd,
            };
        }
    }
}
