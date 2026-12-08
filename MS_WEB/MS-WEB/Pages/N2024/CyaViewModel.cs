using MS_WEB.Data;
using MS_WEB.Data.Cts;

namespace MS_WEB.Pages.N2024
{
    public class CyaViewModel
    {
        public CyaViewModel() { }

        public CyaViewModel(MstContainer mstContainer, MstPortschedule mstPortSchedule, MstBl mstBl, MstBooking mstBooking, CtstWorkResult ctstWorkResult, MsmNaccsTypeChange naccsTypeChange, MsmShippingLine shippingLine, string operatorCd)
        {
            this.ContainerNo = mstContainer.ContainerNo?.Length > 12 ? mstContainer.ContainerNo?.Substring(0, 12) : mstContainer.ContainerNo;
            this.DeliveryDate = ctstWorkResult?.VehicleWorkEndToDt.Value.Date;
            this.DeliveryTime = ctstWorkResult?.VehicleWorkEndToDt;
            this.CallSign = mstPortSchedule.CallSign;

            if (mstContainer.FreightformCd == "E")
                this.FreightFormCd = "4";
            else
                this.FreightFormCd = "5";

            this.NaccsContainerSizeCd = naccsTypeChange?.NaccsContainerSizeCd + naccsTypeChange?.NaccsContainerHeightCd;
            this.NaccsContainerTypeCd = naccsTypeChange?.NaccsContainerTypeCd;
            this.NaccsCd = shippingLine?.NaccsCd?.Length > 4 ? shippingLine.NaccsCd.Substring(0, 4) : shippingLine.NaccsCd;

            if (mstContainer.ImpOrExp == 1)
            {
                this.TempDsFlg = "28";
                this.VoyageNo = mstPortSchedule.ImpVoyageNo?.Length > 10 ? mstPortSchedule.ImpVoyageNo?.Substring(0, 10) : mstPortSchedule.ImpVoyageNo;
                this.Pod = mstBl.Pod;
                this.Por = mstBl.Por;
                this.Pol = mstBl.Pol;
            }
            else if (mstContainer.ImpOrExp == 2)
            {
                this.BookingNo = mstBooking.BookingNo?.Length > 16 ? mstBooking.BookingNo?.Substring(0, 16) : mstBooking.BookingNo;
                this.TempDsFlg = "28";
                this.VoyageNo = mstPortSchedule.ExpVoyageNo?.Length > 10 ? mstPortSchedule.ExpVoyageNo?.Substring(0, 10) : mstPortSchedule.ExpVoyageNo;
                this.Pod = mstBooking.Pod;
                this.Por = mstBooking.Por;
                this.Pol = mstBooking.Pol;
            }

            this.OperatorCd = operatorCd;
        }

        public string? ContainerNo { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? DeliveryTime { get; set; }
        public string BoatNote { get; set; }
        public string CallSign { get; set; }
        public string? VoyageNo { get; set; }
        public string FreightFormCd { get; set; }
        public string TempDsFlg { get; set; }
        public string NaccsContainerSizeCd { get; set; }
        public string NaccsContainerTypeCd { get; set; }
        public string Dch { get; set; }
        public string Dm1 { get; set; }
        public string Dm2 { get; set; }
        public string Dm3 { get; set; }
        public string Dm4 { get; set; }
        public string Dm5 { get; set; }
        public string NaccsCd { get; set; }
        public string? BookingNo { get; set; }
        public string Pod { get; set; }
        public string Por { get; set; }
        public string Pol { get; set; }
        public string OperatorCd { get; set; }

        public MstNaccsCya ConvertToMstNaccsCya()
        {
            return new MstNaccsCya
            {
                ReqGroupId = 1,
                OperatorCd = this.OperatorCd,
                NaccsCd = "CYA",
                Cno = this.ContainerNo,
                Dtm = this.DeliveryDate.Value.ToString("yyyyMMdd"),
                Tim = this.DeliveryTime.Value.ToString("HHmm"),
                Sen = this.CallSign,
                Voy = this.VoyageNo,
                Efg = this.FreightFormCd,
                Ckd = this.TempDsFlg,
                Siz = this.NaccsContainerSizeCd,
                Typ = this.NaccsContainerTypeCd,
                Sca = this.NaccsCd,
                Bok = this.BookingNo,
                Dpr = this.Pod,
                Rcp = this.Por,
                Lpr = this.Pol,
                LastUpdatedByCd = "CYA_UI",
                NaccsSendDt = DateTime.Now,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };
        }
    }
}
