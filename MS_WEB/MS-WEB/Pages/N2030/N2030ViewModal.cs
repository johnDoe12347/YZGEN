using MS_WEB.Data;

namespace MS_WEB.Pages.N2030
{
    public class N2030ViewModal
    {
        public N2030ViewModal() { }

        public N2030ViewModal(MstPortschedule mstPortschedule, MsmVessel vessel)
        {
            CallSign = !string.IsNullOrWhiteSpace(mstPortschedule?.CallSign) ? mstPortschedule?.CallSign : "9999";
            ExpVoyageNo = mstPortschedule?.ExpVoyageNo?.Length > 10 ? mstPortschedule.ExpVoyageNo?.Substring(0, 10) : mstPortschedule?.ExpVoyageNo;
            VesselNmEng = vessel?.VesselNmEng?.Length > 35 ? vessel.VesselNmEng?.Substring(0, 35) : vessel?.VesselNmEng;
            VesselNmEngDisabled = !string.IsNullOrWhiteSpace(this.CallSign) && this.CallSign != "9999" ? true : false;
        }

        public string? ExpVoyageNo { get; set; }
        public string? CallSign { get; set; }
        public string? VesselNmEng { get; set; }
        public bool? VesselNmEngDisabled { get; set; }
        public string ShippingPort { get; set; } = "JPTYO";
        public DateTime? SystemDateTime { get; set; } = DateTime.Now;

        public MstNaccsCcl ConvertToMstNaccsCcl(string operatorCd)
        {
            return new MstNaccsCcl
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "CCL",
                Sen = CallSign,
                Sna = VesselNmEng,
                Lpr = ShippingPort,
                Voy = ExpVoyageNo,
                NaccsSendDt = SystemDateTime,
                LastUpdatedByCd = "CCL_UI",
                CreateDt = SystemDateTime,
                UpdateDt = SystemDateTime,
            };
        }
    }
}
