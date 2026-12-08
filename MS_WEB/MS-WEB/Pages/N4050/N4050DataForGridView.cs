using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Pages.MS001;

namespace MS_WEB.Pages.N4050
{
    public class N4050DataForGridView
    {
        public N4050DataForGridView() { }

        public N4050DataForGridView(CybContainerData cybContainer, CtstWorkResult ctstWorkResult, MsmNaccsTypeChange selectedNaccsSize, MsmNaccsTypeChange selectedNaccsType, MsmContainer msmContainer, List<CybContainerBL> lstCybContainerBl)
        {
            Cno = cybContainer.ContainerNo;
            SL_1 = cybContainer?.Seal1;
            SL_2 = cybContainer?.Seal2;
            SL_3 = cybContainer?.Seal3;
            SL_4 = cybContainer?.Seal4;
            SL_5 = cybContainer?.Seal5;
            SL_6 = cybContainer?.Seal6;
            SIZ = selectedNaccsSize?.NaccsContainerSizeCd;
            TYP = selectedNaccsType?.NaccsContainerTypeCd;
            DLV = cybContainer.DsServiceCd;
            COW = msmContainer?.ContainerOwnershipCd;
            VAN = msmContainer?.VanningForm;
            CTR = msmContainer?.ContainerApplicableTreatyCd;
            Dtm = ctstWorkResult?.VehicleWorkEndToDt;
            Tim = ctstWorkResult?.VehicleWorkEndToDt;
            CybContainerBlList = lstCybContainerBl;
        }

        public string Cno { get; set; }
        public string? SIZ { get; set; }
        public string TYP { get; set; }
        public string? SL_1 { get; set; }
        public string? SL_2 { get; set; }
        public string? SL_3 { get; set; }
        public string? SL_4 { get; set; }
        public string? SL_5 { get; set; }
        public string? SL_6 { get; set; }
        public string DLV { get; set; }
        public string COW { get; set; }
        public string VAN { get; set; }
        public string CTR { get; set; }
        public string DCH { get; set; }
        public string DM_1 { get; set; }
        public string DM_2 { get; set; }
        public string DM_3 { get; set; }
        public string DM_4 { get; set; }
        public string DM_5 { get; set; }
        public int BlCount { get; set; }
        public DateTime? Dtm { get; set; }
        public DateTime? Tim { get; set; }
        public DateTime? SystemDate { get; set; } = DateTime.Now;
        public List<CybContainerBL> CybContainerBlList { get; set; } = new();

        public MstNaccsCyb ConvertToMstNaccsCyb(int blCount, string operatorCd)
        {
            return new MstNaccsCyb()
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "CYB",
                Cno = this.Cno,
                Dtm = this.Dtm?.ToString("yyyyMMdd"),
                Tim = this.Tim?.ToString("HHmm"),
                Sl1 = this.SL_1,
                Sl2 = this.SL_2,
                Sl3 = this.SL_3,
                Sl4 = this.SL_4,
                Sl5 = this.SL_5,
                Sl6 = this.SL_6,
                Siz = this.SIZ,
                Typ = this.TYP,
                Dlv = this.DLV,
                Cow = this.COW,
                Van = this.VAN,
                Ctr = this.CTR,
                Dch = this.DCH,
                Dm1 = this.DM_1,
                Dm2 = this.DM_2,
                Dm3 = this.DM_3,
                Dm4 = this.DM_4,
                Dm5 = this.DM_5,
                Bln = CybContainerBlList?.FirstOrDefault().BLN,
                BlCount = this.BlCount,
                DeleteFlg = false,
                LastUpdatedByCd = "CYB_UI",
                NaccsSendDt = SystemDate,
                CreateDt = SystemDate,
                UpdateDt = SystemDate
            };
        }

        public List<MstNaccsContainer> ConvertToMstNaccsContainerList(string operatorCd)
        {
            var containerList = new List<MstNaccsContainer>();

            foreach (var bl in CybContainerBlList)
            {
                containerList.Add(new MstNaccsContainer
                {
                    Cno = this.Cno,
                    Se1 = this.SL_1,
                    Se2 = this.SL_2,
                    Se3 = this.SL_3,
                    Se4 = this.SL_4,
                    Se5 = this.SL_5,
                    Se6 = this.SL_6,
                    Siz = this.SIZ,
                    Typ = this.TYP,
                    Dlv = this.DLV,
                    Cow = this.COW,
                    Van = this.VAN,
                    Ctr = this.CTR,
                    Bln = bl.BLN,
                    Dch = this.DCH,
                    Dm1 = this.DM_1,
                    Dm2 = this.DM_2,
                    Dm3 = this.DM_3,
                    Dm4 = this.DM_4,
                    Dm5 = this.DM_5,
                    DeleteFlg = false,
                    LastUpdatedByCd = "CYB_UI",
                    CreateDt = SystemDate,
                    UpdateDt = SystemDate
                });
            }
            return containerList;
        }
    }
}
