using MS_WEB.Data;

namespace MS_WEB.Pages.MS035
{
    public class FgContainer
    {
        public FgContainer(MstContainer mstContainers, YotWorkResult yotWorkResult)
        {
            ContainerInfoId = mstContainers.ContainerInfoId;
            ContainerNo = mstContainers.ContainerNo;
            ContainerSize = mstContainers.ContainerSize;
            ContainerType = mstContainers.ContainerType;
            ContainerHeight = mstContainers.ContainerHeight;
            VanFlg = mstContainers.VanFlg;
            YardLocation = mstContainers.YardLocation;
            RankCd = mstContainers.RankCd;
            GrossWeight = $"{mstContainers.GrossWeight / 1000.0M:0.000}";
            WorkEndDt = yotWorkResult == null ? null : $"{yotWorkResult.WorkEndDt:yyyy/MM/dd}";
        }

        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public int? VanFlg { get; set; }
        public string YardLocation { get; set; }
        public string WorkEndDt { get; set; }
        public string RankCd { get; set; }
        public string ContainerHeight { get; set; }
        public string GrossWeight { get; set; }
        public string DamageRepair { get; set; }
        public string DamageClean { get; set; }
    }
}
