using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MstDamageListExtensions
    {
        public static MstDamage FindByContainerInfoId(this List<MstDamage> mstDamageList, int containerInfoId)
        {
            return mstDamageList
                .FirstOrDefault(x => x.ContainerInfoId == containerInfoId);
        }
    }
}
