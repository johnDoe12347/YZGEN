using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmDamageListExtensions
    {
        public static MsmDamage? FindByDamagePartsContentsCd(this List<MsmDamage> MsmDamages, string partsContentsCd)
        {
            return MsmDamages.FirstOrDefault(x => x.DamagePartsContentsCd == partsContentsCd);
        }
    }
}
