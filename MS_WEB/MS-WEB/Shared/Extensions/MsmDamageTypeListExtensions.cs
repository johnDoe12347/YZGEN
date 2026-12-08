using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmDamageTypeListExtensions
    {
        public static int FindByDamageType(this List<MsmDamageType> msmDamageTypeList, string code)
        {
            return msmDamageTypeList
                .FirstOrDefault(x => x.Code == code)
                ?.Id 
                ?? 0;
        }
    }
}
