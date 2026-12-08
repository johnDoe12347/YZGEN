using MS_WEB.Data;

namespace MS_WEB.Pages.MS077
{
    public class DamageDataForGridView
    {
        public DamageDataForGridView(MsmDamage damagePart)
        {
            DamagePartsContentsDiv = damagePart.DamagePartsContentsDiv;
            DamagePartsContentsCd = damagePart.DamagePartsContentsCd;
            DamagePartsContentsNmEng = damagePart.DamagePartsContentsNmEng;
            DamagePartsContentsNmJpn = damagePart.DamagePartsContentsNmJpn;
            UpdateDt = damagePart.UpdateDt;
        }

        public DamageDataForGridView() { }

        public int DamagePartsContentsDiv { get; set; }
        public string DamagePartsContentsCd { get; set; }
        public string DamagePartsContentsNmEng { get; set; }
        public string DamagePartsContentsNmJpn { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string AlreadyRegistered { get; set; }

        public DamageDataForGridView Clone()
        {
            return new DamageDataForGridView
            {
                DamagePartsContentsDiv = this.DamagePartsContentsDiv,
                DamagePartsContentsCd = this.DamagePartsContentsCd,
                DamagePartsContentsNmEng = this.DamagePartsContentsNmEng,
                DamagePartsContentsNmJpn = this.DamagePartsContentsNmJpn,
                UpdateDt = this.UpdateDt
            };
        }

        public MsmDamage ConvertToMsmDamage(string userName)
        {
            return new MsmDamage
            {
                DamagePartsContentsDiv = this.DamagePartsContentsDiv,
                DamagePartsContentsCd = this.DamagePartsContentsCd,
                DamagePartsContentsNmEng = this.DamagePartsContentsNmEng,
                DamagePartsContentsNmJpn = this.DamagePartsContentsNmJpn,
                UpdateDt = this.UpdateDt,
                LastUpdatedByCd = userName
            };
        }
    }
}
