using MS_WEB.Data;

namespace MS_WEB.Pages.N2027
{
    public class N2027DataGridView
    {
        public N2027DataGridView() { }
        public N2027DataGridView(MstPortschedule mstPortschedule, string? berthName)
        {
            WorkEndDt = mstPortschedule.WorkEndDt;
            CallSign = !string.IsNullOrEmpty(mstPortschedule.CallSign) ? mstPortschedule.CallSign : "9999";
            ExpVoyageNo = mstPortschedule.ExpVoyageNo?.Length > 10 ? mstPortschedule.ExpVoyageNo?.Substring(0, 10) : mstPortschedule.ExpVoyageNo;
            BerthName = berthName;
            PortCd = "JPTYO";
        }

        public string Lfd { get; set; }
        public string ProcessingDivision { get; set; }
        public string Knd { get; set; }
        public string? LdListNo { get; set; }
        public DateTime? WorkEndDt { get; set; }
        public string? CallSign { get; set; }
        public string? VesselName { get; set; }
        public string? PortCd { get; set; }
        public string? ExpVoyageNo { get; set; }
        public string? BondedAreaCode { get; set; }
        public string? BerthName { get; set; }
        public string? ContainerAdministratorCd { get; set; }
        public string? ContainerAdministratorNm { get; set; }
        public string? ContainerAdministratorAdd { get; set; }
        public string? Ovr { get; set; }
        public string? ListNo { get; set; }
        public int? CnrCount { get; set; }
        public List<ContainerInformation> ContainerInformationList { get; set; } = new();

        public MstNaccsClr ConvertToMstNaccsClr(string operatorCd)
        {
            return new MstNaccsClr
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "CLR",
                Lfd = this.Lfd,
                Knd = this.Knd,
                Lno = this.LdListNo,
                Cdt = this.WorkEndDt?.ToString("yyyyMMdd"),
                Sen = this.CallSign,
                Sna = this.VesselName,
                Lpr = this.PortCd,
                Voy = this.ExpVoyageNo,
                Brt = this.BerthName,
                Ovr = this.Ovr,
                CnrCount = this.CnrCount,
                ListNo = this.ListNo,
                LastUpdatedByCd = "CLR_UI",
                NaccsSendDt = DateTime.Now,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };
        }
    }
}
