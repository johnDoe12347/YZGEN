using MS_WEB.Data;

namespace MS_WEB.Pages.N4031
{
    public class N4031DataGridView
    {
        public N4031DataGridView() { }

        public N4031DataGridView(MstPermission permission)
        {
            DsListNo = permission?.DsListNo?.Length > 9 ? permission?.DsListNo?.Substring(0, 9) : permission?.DsListNo;
        }

        public string? DsListNo { get; set; }
        public string Knd { get; set; }
        public string Ovr { get; set; }
        public DateTime? SystemDateTime { get; set; } = DateTime.Now;

        public MstNaccsDcl02 ConvertToMstNaccsDcl02(string operatorCd)
        {
            return new MstNaccsDcl02
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "DCL02",
                Tno = DsListNo,
                Knd = Knd,
                Ovr = Ovr,
                NaccsSendDt = SystemDateTime,
                LastUpdatedByCd = "DCL02_UI",
                CreateDt = SystemDateTime,
                UpdateDt = SystemDateTime,
            };
        }
    }
}
