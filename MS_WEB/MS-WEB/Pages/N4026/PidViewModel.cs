using MS_WEB.Data;

namespace MS_WEB.Pages.N4026
{
    public class PidViewModel
    {
        public PidViewModel() { }

        public PidViewModel(MstPortschedule mstPortschedule, string operatorCd)
        {
            this.Sen = mstPortschedule?.CallSign;
            this.Idt = mstPortschedule?.Eta;
        }

        public string Sen { get; set; }
        public string Dpr { get; set; } = "JPTYO";
        public string? Dpe { get; set; }
        public DateTime? Idt { get; set; }
        public DateTime? SystemDateTime { get; set; } = DateTime.Now;

        public MstNaccsPid ConvertToMstNacccsPid(string operatorCd)
        {
            return new MstNaccsPid
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "PID",
                Sen = Sen,
                Dpr = Dpr,
                Dpe = Dpe,
                Idt = Idt?.ToString("yyyyMMdd"),
                LastUpdatedByCd = "PID_UI",
                CreateDt = SystemDateTime,
                UpdateDt = SystemDateTime,
                NaccsSendDt = SystemDateTime,
            };
        }
    }
}
