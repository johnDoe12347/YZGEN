using MS_WEB.Data;

namespace MS_WEB.Pages.MS048
{
    public class ExportPermissionSettingForView
    {
        public ExportPermissionSettingForView() { }

        public ExportPermissionSettingForView(MstContainer container, MstBooking booking, MstPortschedule portschedule, MstPermission permission)
        {
            VesselCd = portschedule?.VesselCd;
            ExpVoyageNo = portschedule?.ExpVoyageNo;
            Eta = portschedule?.Eta?.ToString("yyyy/MM/dd HH:mm");
            BookingNo = booking.BookingNo;
            BookingRemarks = booking.Remarks;
            ContainerRemarks = container.Remarks;
            ContainerNo = container.ContainerNo;
            ContainerSize = container.ContainerSize;
            ContainerType = container.ContainerType;
            ContainerHeight = container.ContainerHeight;
            PlaceOfArrivalCd = container.PlaceOfArrivalCd;
            PlaceOfArrivalNm = container.PlaceOfArrivalNm;
            ShippingCd = container.ShippingCd;
            ShippingNmJpn = container.ShippingNmJpn;
            IcoltPeriodFrom = permission?.IcoltPeriodFrom;
            IcoltPeriodTo = permission?.IcoltPeriodTo;
            GateOutForbidFlg = permission?.GateOutForbidFlg.GetValueOrDefault() == 1;
        }

        public string? VesselCd { get; set; }
        public string? ExpVoyageNo { get; set; }
        public string? Eta { get; set; }
        public string? BookingNo { get; set; }
        public string? BookingRemarks { get; set; }
        public string? ContainerRemarks { get; set; }
        public string? ContainerNo { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerHeight { get; set; }
        public string? PlaceOfArrivalCd { get; set; }
        public string? PlaceOfArrivalNm { get; set; }
        public string? ShippingCd { get; set; }
        public string? ShippingNmJpn { get; set; }
        public DateTime? IcoltPeriodFrom { get; set; }
        public DateTime? IcoltPeriodTo { get; set; }
        public bool GateOutForbidFlg { get; set; }

    }
}
