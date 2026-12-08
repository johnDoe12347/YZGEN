using MS_WEB.Data;

namespace MS_WEB.Pages.MS032
{
    public class DamageDataForGridView
    {
        public DamageDataForGridView(MstDamage mstDamage)
        {
            DamageId = mstDamage.DamageId;
            ContainerInfoId = mstDamage.ContainerInfoId ?? 0;
            DamagePointDtlCd = mstDamage.DamagePointDtlCd ?? String.Empty;
            DamageSplitCd = mstDamage.DamageSplitCd ?? String.Empty;
            DamagePartsCd = mstDamage.DamagePartsCd ?? String.Empty;
            DamageContentsCd = mstDamage.DamageContentsCd ?? String.Empty;
            DamageRemark = mstDamage.DamageRemark ?? String.Empty;
            DamageRepairDiv = mstDamage.DamageRepairDiv ?? 0;
            DamageRepairCostDiv = mstDamage.DamageRepairCostDiv ?? 0;
            DeleteFlg = mstDamage.DeleteFlg ?? 1;
            UpdateDt = mstDamage.UpdateDt;
        }

        public DamageDataForGridView() { }

        public int DamageId { get; set; }
        public int ContainerInfoId { get; set; }
        public int DamageCleanDiv { get; set; }
        public int DamageCleanCostDiv { get; set; }
        public string DamagePointDtlCd { get; set; }
        public string DamageSplitCd { get; set; }
        public string DamagePartsCd { get; set; }
        public string DamageContentsCd { get; set; }
        public string DamageRemark { get; set; }
        public int DamageRepairDiv { get; set; }
        public int DamageRepairCostDiv { get; set; }
        public int? DeleteFlg { get; set; } = 0;
        public DateTime? UpdateDt { get; set; }

        public string StrDamageRepairDiv
        {
            get
            {
                return DamageRepairDiv switch
                {
                    0 => "なし",
                    1 => "小修理",
                    2 => "大修理",
                    3 => "仮修理",
                    4 => "修理不要",
                    _ => "",
                };
            }
        }

        public string StrDamageRepairCostDiv
        {
            get
            {
                return DamageRepairCostDiv switch
                {
                    0 => "なし",
                    1 => "荷主負担",
                    2 => "船社負担",
                    3 => "港運業者負担",
                    _ => "",
                };
            }
        }

        public DamageDataForGridView Clone()
        {
            return new DamageDataForGridView
            {
                DamageId = this.DamageId,
                ContainerInfoId = this.ContainerInfoId,
                DamageCleanDiv = this.DamageCleanDiv,
                DamageCleanCostDiv = this.DamageCleanCostDiv,
                DamagePointDtlCd = this.DamagePointDtlCd,
                DamageSplitCd = this.DamageSplitCd,
                DamagePartsCd = this.DamagePartsCd,
                DamageContentsCd = this.DamageContentsCd,
                DamageRemark = this.DamageRemark,
                DamageRepairDiv = this.DamageRepairDiv,
                DamageRepairCostDiv = this.DamageRepairCostDiv,
                UpdateDt = this.UpdateDt,
            };
        }

        public DamageDataForGridView Clone(int damageId, DateTime? updateDt)
        {
            return new DamageDataForGridView
            {
                DamageId = damageId,
                ContainerInfoId = this.ContainerInfoId,
                DamageCleanDiv = this.DamageCleanDiv,
                DamageCleanCostDiv = this.DamageCleanCostDiv,
                DamagePointDtlCd = this.DamagePointDtlCd,
                DamageSplitCd = this.DamageSplitCd,
                DamagePartsCd = this.DamagePartsCd,
                DamageContentsCd = this.DamageContentsCd,
                DamageRemark = this.DamageRemark,
                DamageRepairDiv = this.DamageRepairDiv,
                DamageRepairCostDiv = this.DamageRepairCostDiv,
                UpdateDt = updateDt,
            };
        }

        public MstDamage ConvertToMstDamage(int containerInfoId, int damageCleanDiv, int damageCleanCostDiv)
        {
            return new MstDamage
            {
                DamageId = this.DamageId,
                ContainerInfoId = containerInfoId,
                DamageCleanDiv = damageCleanDiv,
                DamageCleanCostDiv = damageCleanCostDiv,
                DamagePointDtlCd = this.DamagePointDtlCd,
                DamageSplitCd = this.DamageSplitCd,
                DamagePartsCd = this.DamagePartsCd,
                DamageContentsCd = this.DamageContentsCd,
                DamageRemark = this.DamageRemark,
                DamageRepairDiv = this.DamageRepairDiv,
                DamageRepairCostDiv = this.DamageRepairCostDiv,
                DeleteFlg = this.DeleteFlg,
                UpdateDt = this.UpdateDt,
            };
        }
    }
}
