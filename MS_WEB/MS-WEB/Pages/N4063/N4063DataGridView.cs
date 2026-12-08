using MS_WEB.Data;

namespace MS_WEB.Pages.N4063
{
    public class N4063DataGridView
    {
        public N4063DataGridView() { }
        public N4063DataGridView(string callSign, string naccsCd)
        {
            Kbn = "D";
            Sen = callSign;
            Dpr = "JPTYO";
            Sca = naccsCd;
        }

        public string Kbn { get; set; }
        public string Sen { get; set; }
        public string Dpr { get; set; }
        public string? Eda { get; set; }
        public string? Sca { get; set; }
        public string? Cyc { get; set; }
        public string? Bln { get; set; }

        public MstNaccsImi ConvertToMstNaccsImi(string operatorCd)
        {
            return new MstNaccsImi
            {
                ReqGroupId = "1",
                OperatorCd = operatorCd,
                NaccsCd = "IMI",
                Sen = this.Sen,
                Dpr = this.Dpr,
                NaccsSendDt = DateTime.Now,
                DeleteFlg = 0,
                LastUpdatedByCd = "IMI_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };
        }
    }
}
