using MS_WEB.Data;

namespace MS_WEB.Pages.N4058
{
    public class ContainerInformation
    {
        public ContainerInformation() { }

        public ContainerInformation(MstContainer mstContainerInfo, MsmNaccsTypeChange naccsTypeChange, MsmContainer msmContainer, MstBl mstBl)
        {
            this.ContainerNo = mstContainerInfo.ContainerNo?.Length > 12 ? mstContainerInfo.ContainerNo?.Substring(0, 12) : mstContainerInfo.ContainerNo;

            var emtpy = "E";
            var full = "F";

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
            this.DsServiceCd = mstBl.DsServiceCd;
            this.ContainerOwnershipCd = msmContainer.ContainerOwnershipCd;
            this.VanningForm = msmContainer.VanningForm;
            this.ContainerApplicableTreatyCd = msmContainer.ContainerApplicableTreatyCd;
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
        public string? DsServiceCd { get; set; }
        public string? ContainerOwnershipCd { get; set; }
        public string? VanningForm { get; set; }
        public string? ContainerApplicableTreatyCd { get; set; }

        public MstNaccsContainer ConvertToMstNaccsContainer(String operatorCd)
        {
            return new MstNaccsContainer
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "SAI",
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
                Dlv = this.DsServiceCd,
                Cow = this.ContainerOwnershipCd,
                Van = this.VanningForm,
                Ctr = this.ContainerApplicableTreatyCd,
                LastUpdatedByCd = "SAI_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
            };
        }
    }
}
