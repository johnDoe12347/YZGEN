using MS_WEB.Data;

namespace MS_WEB.Pages.N2025
{
    public class ContainerInformation
    {
        public ContainerInformation() { }
        public ContainerInformation(MstContainer mstContainerInfo, MsmNaccsTypeChange naccsTypeChange, MsmContainer msmContainer)
        {
            var emtpy = "E";
            var full = "F";

            this.ContainerNo = mstContainerInfo.ContainerNo?.Length > 12 ? mstContainerInfo.ContainerNo?.Substring(0, 12) : mstContainerInfo.ContainerNo;

            if (mstContainerInfo.FreightformCd == emtpy)
                this.FreightformCd = "4";
            else if (mstContainerInfo.FreightformCd == full)
                this.FreightformCd = "5";
            else
                this.FreightformCd = "";

            this.Seal1 = mstContainerInfo.Seal1;
            this.Seal2 = mstContainerInfo.Seal2;
            this.Seal3 = mstContainerInfo.Seal3;
            this.Seal4 = mstContainerInfo.Seal4;
            this.Seal5 = mstContainerInfo.Seal5;
            this.Seal6 = mstContainerInfo.Seal6;

            this.NaccsContainerSizeCd = naccsTypeChange.NaccsContainerSizeCd + naccsTypeChange.NaccsContainerHeightCd;
            this.NaccsContainerTypeCd = naccsTypeChange.NaccsContainerTypeCd;
        }

        public string? ContainerNo { get; set; }
        public string? FreightformCd { get; set; }
        public string? Seal1 { get; set; }
        public string? Seal2 { get; set; }
        public string? Seal3 { get; set; }
        public string? Seal4 { get; set; }
        public string? Seal5 { get; set; }
        public string? Seal6 { get; set; }
        public string? NaccsContainerSizeCd { get; set; }
        public string? NaccsContainerTypeCd { get; set; }

        public MstNaccsContainer ConvertToMstNaccsContainer(string operatorCd)
        {
            return new MstNaccsContainer
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "CYC",
                Cno = this.ContainerNo,
                Efg = this.FreightformCd,
                Se1 = this.Seal1,
                Se2 = this.Seal2,
                Se3 = this.Seal3,
                Se4 = this.Seal4,
                Se5 = this.Seal5,
                Se6 = this.Seal6,
                Siz = this.NaccsContainerSizeCd,
                Typ = this.NaccsContainerTypeCd,
                LastUpdatedByCd = "CYC_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };
        }
    }
}
