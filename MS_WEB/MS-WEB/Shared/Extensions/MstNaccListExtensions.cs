using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MstNaccListExtensions
    {
        public static MstNacc? FindMstNaccs(this List<MstNacc> naccsList, int containerInfoId)
        {
            return naccsList
                .FirstOrDefault(x => x.ContainerInfoId == containerInfoId);
        }
    }
}
