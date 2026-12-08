using MS_WEB.Data;
using MS_WEB.Shared;

namespace MS_WEB.Pages.MS129
{
    public class FGForwardingContainerDamage
    {
        public FGForwardingContainerDamage(MstDamage damage)
        {            
            DamageId = damage.DamageId;
            ContainerInfoId = damage.ContainerInfoId;
            DamagePointDtlCd = damage.DamagePointDtlCd;
            DamageSplitCd = damage.DamageSplitCd;
            DamagePartsCd = damage.DamagePartsCd;
            DamageContentsCd = damage.DamageContentsCd;
            DamageRemark = damage.DamageRemark;
            DamageRepairDiv = damage.DamageRepairDiv;
            DamageRepairCostDiv = damage.DamageRepairCostDiv;
            DamagePartsName = "";
            DamageContentsName = "";
            DamageRepairName = MswCode.DamageRepairDiv.GetName(damage.DamageRepairDiv);
            DamageRepairCostName = MswCode.DamageRepairCostDiv.GetName(damage.DamageRepairCostDiv);
        }

        public int DamageId { get; set; }
        public int? ContainerInfoId { get; set; }
        public string DamagePointDtlCd { get; set; }
        public string DamageSplitCd { get; set; }
        public string DamagePartsCd { get; set; }
        public string DamageContentsCd { get; set; }
        public string DamageRemark { get; set; }
        public int? DamageRepairDiv { get; set; }
        public int? DamageRepairCostDiv { get; set; }
        public string DamagePartsName { get; set; }
        public string DamageContentsName { get; set; }
        public string DamageRepairName { get; set; }
        public string DamageRepairCostName { get; set; }
    }
}
