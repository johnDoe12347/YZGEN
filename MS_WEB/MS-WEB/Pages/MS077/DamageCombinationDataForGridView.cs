using MS_WEB.Data;

namespace MS_WEB.Pages.MS077
{
    public class DamageCombinationDataForGridView
    {
        public DamageCombinationDataForGridView(MsmDamageCombination damageCombination, MsmCommon msmCommon, MsmDamage damagePart, MsmDamage damageContent)
        {
            DamagePointCd = damageCombination.DamagePointCd;
            DamagePointName = msmCommon?.Value2 ?? string.Empty;
            DamagePartsCd = damageCombination.DamagePartsCd;
            DamagePartsName = damagePart?.DamagePartsContentsNmJpn ?? string.Empty;
            DamageContentsCd = damageCombination.DamageContentsCd;
            DamageContentsName = damageContent?.DamagePartsContentsNmJpn ?? string.Empty;
            UpdateDt = damageCombination.UpdateDt;
            DeleteFlg = damageCombination.DeleteFlg;
        }

        public DamageCombinationDataForGridView() { }

        public string DamagePointCd { get; set; } = "F";
        public string DamagePointName { get; set; }
        public string DamagePartsCd { get; set; }
        public string DamagePartsName { get; set; }
        public string DamageContentsCd { get; set; }
        public string DamageContentsName { get; set; }
        public DateTime? UpdateDt { get; set; }
        public int? DeleteFlg { get; set; } = 0;

        public DamageCombinationDataForGridView Clone()
        {
            return new DamageCombinationDataForGridView
            {
                DamagePointCd = this.DamagePointCd,
                DamagePointName = this.DamagePointName,
                DamagePartsCd = this.DamagePartsCd,
                DamagePartsName = this.DamagePartsName,
                DamageContentsCd = this.DamageContentsCd,
                DamageContentsName = this.DamageContentsName,
                UpdateDt = this.UpdateDt,
                DeleteFlg = this.DeleteFlg
            };
        }

        public MsmDamageCombination ConvertToMsmDamageCombination(string userName)
        {
            return new MsmDamageCombination
            {
                DamagePointCd = this.DamagePointCd,
                DamagePartsCd = this.DamagePartsCd,
                DamageContentsCd = this.DamageContentsCd,
                UpdateDt = this.UpdateDt,
                DeleteFlg = this.DeleteFlg,
                LastUpdatedByCd = userName
            };
        }
    }
}
