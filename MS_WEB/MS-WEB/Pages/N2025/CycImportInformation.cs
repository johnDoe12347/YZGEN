using MS_WEB.Data;

namespace MS_WEB.Pages.N2025
{
    public class CycImportInformation
    {
        public string Knd { get; set; }
        public string CallSign { get; set; }
        public string ExpVoyageNo { get; set; }
        public string Man { get; set; }
        public string OperatorCd { get; set; }
        public List<ContainerInformation> ContainerInformationList { get; set; } = new();

        public MstNaccsCyc ConvertToMstNaccsCyc()
        {
            return new MstNaccsCyc
            {
                ReqGroupId = 1,
                OperatorCd = this.OperatorCd,
                NaccsCd = "CYC",
                Knd = this.Knd,
                Man = this.Man,
                Sen = this.CallSign,
                Voy = this.ExpVoyageNo,
                CnrCount = this.ContainerInformationList.Count(),
                LastUpdatedByCd = "CYC_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
                NaccsSendDt = DateTime.Now
            };
        }
    }
}
