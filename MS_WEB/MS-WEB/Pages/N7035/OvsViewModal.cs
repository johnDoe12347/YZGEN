using MS_WEB.Data;

namespace MS_WEB.Pages.N7035
{
    public class OvsViewModal
    {
        public OvsViewModal() { }

        public OvsViewModal(MstPortschedule mstPortschedule, MsmVessel msmvessel)
        {
            CallSign = mstPortschedule?.CallSign;
            VesselNmEng = !string.IsNullOrWhiteSpace(msmvessel?.VesselNmEng) && msmvessel?.VesselNmEng.Length > 35 ? msmvessel?.VesselNmEng.Substring(0, 35) : msmvessel?.VesselNmEng;
            IsDisabledVesselNmEng = string.IsNullOrWhiteSpace(msmvessel?.VesselNmEng) ? false : true;
        }

        public string CallSign { get; set; }
        public string? VesselNmEng { get; set; }
        public string BerthCd { get; set; }
        public string? SubmissionCode { get; set; } = "1A";
        public string ShippingPort { get; set; } = "JPTYO";
        public string LoadingUnloadingType { get; set; } = "LU";
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? Stm { get; set; }
        public DateTime? Etm { get; set; }
        public string CommodityNmEng { get; set; }
        public decimal? Measurement { get; set; }
        public string MeasurementUnit { get; set; }
        public DateTime? SystemDateTime { get; set; } = DateTime.Now;
        public bool? IsDisabledVesselNmEng { get; set; }

        public MstNaccsOv ConvertToMstNaccsOvs(string operatorCd)
        {
            return new MstNaccsOv
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "OVS",
                Vec = CallSign,
                Vna = VesselNmEng,
                Apz = SubmissionCode,
                Pac = ShippingPort,
                Bec = BerthCd,
                Lsc = LoadingUnloadingType,
                Tkd = StartDate?.ToString("yyyyMMdd"),
                Tkt = Stm?.ToString("HHmm"),
                Tsd = EndDate?.ToString("yyyyMMdd"),
                Tst = Etm?.ToString("HHmm"),
                Hin = CommodityNmEng,
                Qua = Measurement.ToString(),
                Stc = MeasurementUnit,
                NaccsSendDt = SystemDateTime,
                LastUpdatedByCd = "OVS_UI",
                CreateDt = SystemDateTime,
                UpdateDt = SystemDateTime,
            };
        }
    }
}
