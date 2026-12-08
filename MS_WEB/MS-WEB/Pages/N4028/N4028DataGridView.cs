using MS_WEB.Data;

namespace MS_WEB.Pages.N4028
{
    public class N4028DataGridView
    {
        public N4028DataGridView() { }

        public N4028DataGridView(MstPortschedule portschedule, MsmOperator msmOperator, MstContainer container, List<MstPermission> mstPermissionList)
        {
            WorkStartDt = portschedule?.WorkStartDt;
            Etd = portschedule?.Etd;
            CallSign = portschedule?.CallSign;
            BondedAreaCd = msmOperator?.BondedAreaCd;
            BerthCd = FindBerthCd(portschedule?.BerthCd);
            ListNo = container?.ListNo;
            Dcn = mstPermissionList.Any() ? "N" : "Y";
        }

        public DateTime? WorkStartDt { get; set; }
        public DateTime? Stm { get; set; }
        public DateTime? Etd { get; set; }
        public DateTime? Etm { get; set; }
        public string CallSign { get; set; }
        public string Dpr { get; set; } = "JPTYO";
        public string? Eda { get; set; }
        public string? BondedAreaCd { get; set; }
        public string? BerthCd { get; set; }
        public string? BerthCdName { get; set; }
        public string Dcn { get; set; }
        public string? Ovr { get; set; }
        public string? ListNo { get; set; }
        public DateTime? NaccsSendDt { get; set; } = DateTime.Now;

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

        public MstNaccsPki ConvertToMstNaccsPKI(string operatorCd, List<PkiNaccsCd> naccsCdList)
        {
            return new MstNaccsPki
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "PKI",
                Sdt = WorkStartDt?.ToString("yyyyMMdd"),
                Stm = Stm?.ToString("HHmm"),
                Edt = Etd?.ToString("yyyyMMdd"),
                Etm = Etm?.ToString("HHmm"),
                Sen = CallSign,
                Dpr = Dpr,
                Eda = string.IsNullOrWhiteSpace(Eda) ? null : Eda,
                Plc = BondedAreaCd,
                Brt = BerthCd,
                Dcn = Dcn,
                Ovr = Ovr,
                Sca1 = naccsCdList != null && naccsCdList.Count > 0 ? naccsCdList[0].NaccsCd : null,
                Sca2 = naccsCdList != null && naccsCdList.Count > 1 ? naccsCdList[1].NaccsCd : null,
                Sca3 = naccsCdList != null && naccsCdList.Count > 2 ? naccsCdList[2].NaccsCd : null,
                Sca4 = naccsCdList != null && naccsCdList.Count > 3 ? naccsCdList[3].NaccsCd : null,
                Sca5 = naccsCdList != null && naccsCdList.Count > 4 ? naccsCdList[4].NaccsCd : null,
                Sca6 = naccsCdList != null && naccsCdList.Count > 5 ? naccsCdList[5].NaccsCd : null,
                Sca7 = naccsCdList != null && naccsCdList.Count > 6 ? naccsCdList[6].NaccsCd : null,
                Sca8 = naccsCdList != null && naccsCdList.Count > 7 ? naccsCdList[7].NaccsCd : null,
                Sca9 = naccsCdList != null && naccsCdList.Count > 8 ? naccsCdList[8].NaccsCd : null,
                Sca10 = naccsCdList != null && naccsCdList.Count > 9 ? naccsCdList[9].NaccsCd : null,
                Sca11 = naccsCdList != null && naccsCdList.Count > 10 ? naccsCdList[10].NaccsCd : null,
                Sca12 = naccsCdList != null && naccsCdList.Count > 11 ? naccsCdList[11].NaccsCd : null,
                Sca13 = naccsCdList != null && naccsCdList.Count > 12 ? naccsCdList[12].NaccsCd : null,
                Sca14 = naccsCdList != null && naccsCdList.Count > 13 ? naccsCdList[13].NaccsCd : null,
                Sca15 = naccsCdList != null && naccsCdList.Count > 14 ? naccsCdList[14].NaccsCd : null,
                Sca16 = naccsCdList != null && naccsCdList.Count > 15 ? naccsCdList[15].NaccsCd : null,
                Sca17 = naccsCdList != null && naccsCdList.Count > 16 ? naccsCdList[16].NaccsCd : null,
                Sca18 = naccsCdList != null && naccsCdList.Count > 17 ? naccsCdList[17].NaccsCd : null,
                Sca19 = naccsCdList != null && naccsCdList.Count > 18 ? naccsCdList[18].NaccsCd : null,
                Sca20 = naccsCdList != null && naccsCdList.Count > 19 ? naccsCdList[19].NaccsCd : null,
                ListNo = ListNo?.Length > 3 ? ListNo?.Substring(0, 3) : ListNo,
                LastUpdatedByCd = "PKI_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
                NaccsSendDt = NaccsSendDt,
            };
        }
    }
}
