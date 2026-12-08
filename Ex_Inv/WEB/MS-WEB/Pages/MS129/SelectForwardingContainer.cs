using MS_WEB.Data;

namespace MS_WEB.Pages.MS129
{
    public class SelectForwardingContainer
    {
        public SelectForwardingContainer() { }

        public SelectForwardingContainer(string userName, MstContainer mstContainer, MstDamage mstDamage, YotEir yotEir)
        {
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = mstContainer.ContainerNo;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            ContainerHeight = mstContainer.ContainerHeight;
            RankCd = mstContainer.RankCd;
            CarrierJp = mstContainer.CarrierJp;
            DamageCleanDiv = mstDamage.DamageCleanDiv;
            GateRemark = mstContainer.GateRemark;
            OverTop = mstContainer.OverTop;
            OverWideLeft = mstContainer.OverWideLeft;
            OverWideRight = mstContainer.OverWideRight;
            OverLengthFront = mstContainer.OverLengthFront;
            OverLengthAfter = mstContainer.OverLengthAfter;
            UserNm = userName;
            YardLocation = yotEir.YardLocation;
        }

        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public string RankCd { get; set; }
        public string CarrierJp { get; set; }
        public int? DamageCleanDiv { get; set; }
        public string DamageCleanDivName { get; set; }
        public string GateRemark { get; set; }
        public int? OverTop { get; set; }
        public int? OverWideLeft { get; set; }
        public int? OverWideRight { get; set; }
        public int? OverLengthFront { get; set; }
        public int? OverLengthAfter { get; set; }
        public string UserNm { get; set; }
        public string YardLocation { get; set; }
        public string LastUpdatedByCd { get; set; }
    }
}
