using MS_WEB.Data;
using MS_WEB.Shared;

namespace MS_WEB.Pages.GT004
{
    public class GT004FgContainerDamage
    {
        public GT004FgContainerDamage() { }

        public GT004FgContainerDamage(MstDamage? damage)
        {
            DamageId = damage.DamageId;
            ContainerInfoId = damage.ContainerInfoId;
            DamagePointDtlCd = damage.DamagePointDtlCd;
            DamageSplitCd = damage.DamageSplitCd;
            DamagePartsCd = damage.DamagePartsCd;
            DamageContentsCd = damage.DamageContentsCd;
            DamageRemark = damage.DamageRemark;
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
        public string DamageRepairName { get; set; }
        public string DamageRepairCostName { get; set; }
    }
}
