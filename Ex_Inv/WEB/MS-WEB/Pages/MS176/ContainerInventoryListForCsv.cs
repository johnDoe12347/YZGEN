using MS_WEB.Data;

namespace MS_WEB.Pages.MS176
{
    public class ContainerInventoryListForCsv
    {
        public ContainerInventoryListForCsv() { }

        public ContainerInventoryListForCsv(int rowNo, MstContainer container, YotWorkResult yotWorkResultForIO, YotWorkResult yotWorkResultForVI, MstDamage mstDamage, int? detentionOverDays, YotYard yotYard)
        {
            No = rowNo.ToString();
            ContainerNo = container.ContainerNo;
            ContainerSize = container.ContainerSize;
            ContainerType = container.ContainerType;
            FullEmpty = container.FreightformCd;
            OPE = container.OperatorCd;

            if (container.ImpOrExp == 1)
                ImpOrExp = "IMP";
            else if (container.ImpOrExp == 2)
                ImpOrExp = "EXP";
            else if (container.ImpOrExp == null)
                ImpOrExp = "VAN";
          
            BlNo = container.Bls.FirstOrDefault()?.BlNo ?? "";
            InventoryStatus = container.InventoryStatus;
            StockPlace = yotYard?.YardBlockId;
            ReturnPlace = container.ReturnPlaceCd;
            OutDay = yotWorkResultForIO?.WorkEndDt?.ToString("yyyy/MM/dd");
            InDay = yotWorkResultForVI?.WorkEndDt?.ToString("yyyy/MM/dd");
            DetentionOverDays = detentionOverDays != 0 ? detentionOverDays.ToString() : "";
            SoundDamage = mstDamage.DamagePartsCd?.Substring(0, 1);
            DamageRank = container.RankCd;
            ReExportPeriod = container?.ReexportPermissionDate?.ToString("yyyy/MM/dd");
        }

        public string No { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string FullEmpty { get; set; }
        public string OPE { get; set; }
        public string ImpOrExp { get; set; }
        public string BlNo { get; set; }
        public string InventoryStatus { get; set; }
        public string StockPlace { get; set; }
        public string ReturnPlace { get; set; }
        public string OutDay { get; set; }
        public string InDay { get; set; }
        public string DetentionOverDays { get; set; }
        public string SoundDamage { get; set; }
        public string DamageRank { get; set; }
        public string ReExportPeriod { get; set; }
    }
}
