using MS_WEB.Data;

namespace MS_WEB.Pages.MS177
{
    public class EmptyContainerForCsv
    {
        public EmptyContainerForCsv(MstContainer mstContainer, List<MstDamage> mstDamageList, List<MstPermission> mstPermissionList)
        {
            Now = $"{DateTime.Now:yyyy/MM/dd}";
            ShippingCd = mstContainer.ShippingCd;
            ContainerNo = mstContainer.ContainerNo;
            YardLocation = mstContainer.YardLocation;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            ContainerHeight = mstContainer.ContainerHeight;
            DamageRepairDiv = mstDamageList
                .Count(damage => damage.ContainerInfoId == mstContainer.ContainerInfoId) == 0 ? "" : string.Join(", ", mstDamageList
                    .Where(damage => damage.ContainerInfoId == mstContainer.ContainerInfoId)
                    .Select(damage => damage.DamageRepairDiv <= DamageRepairDivList.Count ? DamageRepairDivList[(int)damage.DamageRepairDiv] : ""));
            DamageCleanDiv = mstDamageList
                .Count(damage => damage.ContainerInfoId == mstContainer.ContainerInfoId) == 0 ? "" : mstDamageList
                    .Where(damage => damage.ContainerInfoId == mstContainer.ContainerInfoId)
                    .Select(damage => damage.DamageCleanDiv <= DamageCleanDivList.Count ? DamageCleanDivList[(int)damage.DamageCleanDiv] : "")
                    .First();
            GateInDate = mstPermissionList
                .Count(permission => permission.ContainerInfoId == mstContainer.ContainerInfoId) == 0 ? "" : mstPermissionList
                    .FirstOrDefault(permission => permission.ContainerInfoId == mstContainer.ContainerInfoId)?.GateInDate?
                    .ToString("yyyy/MM/dd");
        }

        public EmptyContainerForCsv() { }

        public string Now { get; set; }
        public string ShippingCd { get; set; }
        public string ContainerNo { get; set; }
        public string YardLocation { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public string DamageRepairDiv { get; set; }
        public string DamageCleanDiv { get; set; }
        public string GateInDate { get; set; }

        private List<string> DamageRepairDivList = new List<string>() { "なし", "小修理", "大修理", "仮修理", "修理不要" };
        private List<string> DamageCleanDivList = new List<string>() { "なし", "水洗い", "科学洗浄", "温水洗浄", "清掃", "洗浄不要" };
    }
}
