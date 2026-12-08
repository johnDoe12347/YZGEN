using MS_WEB.Data;

namespace MS_WEB.Pages.N4027
{
    public class N4027DataGridView
    {
        public N4027DataGridView() { }

        public N4027DataGridView(MstPortschedule portschedule, MsmOperator msmOperator, MstContainer container)
        {
            WorkStartDt = portschedule?.WorkStartDt;
            Etd = portschedule?.Etd;
            CallSign = portschedule?.CallSign;
            BondedAreaCd = msmOperator?.BondedAreaCd;
            BerthCd = FindBerthCd(portschedule?.BerthCd);
            ListNo = container?.ListNo;
        }

        public DateTime? WorkStartDt { get; set; }
        public DateTime? Etd { get; set; }
        public string BondedAreaCd { get; set; }
        public string? CallSign { get; set; }
        public DateTime? Stm { get; set; }
        public DateTime? Etm { get; set; }
        public string Dpr { get; set; } = "JPTYO";
        public string? Eda { get; set; }
        public string? BerthCd { get; set; }
        public string? BerthCdName { get; set; }
        public string Dcn { get; set; }
        public string? Ovr { get; set; }
        public string? ListNo { get; set; }
        public DateTime? SystemDateTime { get; set; } = DateTime.Now;

        private string? FindBerthCd(string berthCd)
        {
            var berthCdName = "";

            if (berthCd == "A0")
                berthCdName = "AJ00C";
            else if (berthCd == "A1")
                berthCdName = "AJ01C";
            else if (berthCd == "A2")
                berthCdName = "AK02C";
            else if (berthCd == "A3")
                berthCdName = "AL00C";

            return berthCdName;
        }

        public MstNaccsPkk ConvertToMstNaccsPkk(string operatorCd, int containerCount)
        {
            return new MstNaccsPkk()
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "PKK",
                Sdt = WorkStartDt?.ToString("yyyyMMdd"),
                Stm = Stm?.ToString("HHmm"),
                Edt = Etd?.ToString("yyyyMMdd"),
                Etm = Etm?.ToString("HHmm"),
                Sen = CallSign,
                Dpr = Dpr,
                Eda = Eda,
                Plc = BondedAreaCd,
                Brt = BerthCd,
                Dcn = Dcn,
                Ovr = Ovr,
                CnrCount = containerCount,
                ListNo = ListNo?.Length > 3 ? ListNo?.Substring(0, 3) : ListNo,
                NaccsSendDt = SystemDateTime,
                LastUpdatedByCd = "PKK_UI",
                CreateDt = SystemDateTime,
                UpdateDt = SystemDateTime
            };
        }
    }
}
