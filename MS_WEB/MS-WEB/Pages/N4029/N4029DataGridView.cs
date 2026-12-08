using MS_WEB.Data;
using System.Runtime.CompilerServices;

namespace MS_WEB.Pages.N4029
{
    public class N4029DataGridView
    {
        public N4029DataGridView() { }

        public N4029DataGridView(MstPortschedule portSchedule, MstPermission permission, MsmShippingLine shippingLines, MsmOperator msmOperator, MstContainer container)
        {
            CallSign = portSchedule?.CallSign;
            DsListNo = permission?.DsListNo?.Length > 9 ? permission?.DsListNo?.Substring(0, 9) : permission?.DsListNo;
            NaccsCd = shippingLines?.NaccsCd?.Length > 4 ? shippingLines?.NaccsCd?.Substring(0, 4) : shippingLines?.NaccsCd;
            NaccsCyUser = !string.IsNullOrWhiteSpace(msmOperator?.NaccsCyUser) ? msmOperator?.NaccsCyUser : "99999";
            ListNo = container?.ListNo;
            BerthCd = FindBerthCd(portSchedule?.BerthCd);
        }

        public string? DsListNo { get; set; }
        public DateTime? SystemDateTime { get; set; } = DateTime.Now;
        public string? CallSign { get; set; }
        public string Dpr { get; set; } = "JPTYO";
        public string? Eda { get; set; }
        public string? NaccsCd { get; set; }
        public string BerthCd { get; set; }
        public string BerthCdName { get; set; }
        public string NaccsCyUser { get; set; }
        public string? Cmc { get; set; }
        public string? Cmn { get; set; }
        public string? Cma { get; set; }
        public string? ListNo { get; set; }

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

        public MstNaccsDcl01 ConvertToMstNaccsDcl01(string operatorCd, int cnrCount)
        {
            return new MstNaccsDcl01
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "DCL01",
                Tno = DsListNo,
                Sen = CallSign,
                Dpr = Dpr,
                Eda = Eda,
                Sca = NaccsCd,
                Cyc = NaccsCyUser,
                Brt = BerthCdName,
                Cmc = Cmc,
                Cmn = Cmn,
                Cma = Cma,
                CnrCount = cnrCount,
                ListNo = ListNo?.Length > 3 ? ListNo?.Substring(0, 3) : ListNo,
                NaccsSendDt = SystemDateTime,
                LastUpdatedByCd = "DCL01_UI",
                CreateDt = SystemDateTime,
                UpdateDt = SystemDateTime,
            };
        }
    }
}
