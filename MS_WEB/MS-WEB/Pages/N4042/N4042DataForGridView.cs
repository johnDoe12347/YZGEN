using MS_WEB.Data;

namespace MS_WEB.Pages.N4042
{
    public class N4042DataForGridView
    {
        public N4042DataForGridView() { }

        public N4042DataForGridView(MstContainer container, MstInspection inspection)
        {
            Cno = container.ContainerNo.Length > 12 ? container.ContainerNo.Substring(0, 12) : container.ContainerNo;
            Okd = inspection?.InspectionContentsDiv == 2 || inspection?.InspectionCd == "08" ? "K" : "";
        }

        public string Cno { get; set; }
        public string? Knd { get; set; }
        public DateTime? SystemDateTime { get; set; } = DateTime.Now;
        public DateTime? Dtm { get; set; }
        public DateTime? Tim { get; set; }
        public string? Okd { get; set; }
        public string? Arr { get; set; }

        public MstNaccsCyo ConvertToMstNaccsCyo(string operatorCd)
        {
            return new MstNaccsCyo
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "CYO",
                Knd = Knd,
                Dtm = Dtm?.ToString("yyyyMMdd"),
                Tim = Tim?.ToString("HHmm"),
                Arr = Arr,
                Cno = Cno,
                Okd = Okd,
                LastUpdatedByCd = "CYO_UI",
                NaccsSendDt = SystemDateTime,
                CreateDt = SystemDateTime,
                UpdateDt = SystemDateTime
            };
        }
    }
}
