using MS_WEB.Data;

namespace MS_WEB.Pages.N7019
{
    public class CcxViewModal
    {
        public CcxViewModal() { }

        public CcxViewModal(MstContainer container)
        {
            ContainerInfoId = container.ContainerInfoId;
            ContainerNo = container.ContainerNo?.Length > 12 ? container.ContainerNo?.Substring(0, 12) : container.ContainerNo;
            Sel1 = container.Reseal1;
            Sel2 = container.Reseal2;
            Sel3 = container.Reseal3;
            Sel4 = container.Reseal4;
            Sel5 = container.Reseal5;
            Sel6 = container.Reseal6;
        }

        public string? ContainerNo { get; set; }
        public int ContainerInfoId { get; set; }
        public string? Dch { get; set; }
        public string? Dm_1 { get; set; }
        public string? Dm_2 { get; set; }
        public string? Dm_3 { get; set; }
        public string? Dm_4 { get; set; }
        public string? Dm_5 { get; set; }
        public string? Sel1 { get; set; }
        public string? Sel2 { get; set; }
        public string? Sel3 { get; set; }
        public string? Sel4 { get; set; }
        public string? Sel5 { get; set; }
        public string? Sel6 { get; set; }
        public DateTime? SystemDateTime { get; set; } = DateTime.Now;

        public MstNaccsCcx ConvertToMstNaccsCcx(string operatorCd)
        {
            return new MstNaccsCcx
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "CCX",
                Cno = ContainerNo,
                Dch = Dch,
                Dm1 = Dm_1,
                Dm2 = Dm_2,
                Dm3 = Dm_3,
                Dm4 = Dm_4,
                Dm5 = Dm_5,
                Sel1 = Sel1,
                Sel2 = Sel2,
                Sel3 = Sel3,
                Sel4 = Sel4,
                Sel5 = Sel5,
                Sel6 = Sel6,
                LastUpdatedByCd = "CCX_UI",
                NaccsSendDt = SystemDateTime,
                CreateDt = SystemDateTime,
                UpdateDt = SystemDateTime
            };
        }
    }
}
