using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmMenuAuthListExtensions
    {
        public static MsmMenuAuth? FindBySpecifyKindUseCdAndMenuCd(this List<MsmMenuAuth> msmMenuAuthority, int specifyKind, string useCd, string menuCd)
        {
            return msmMenuAuthority
                .FirstOrDefault(x =>
                    x.SpecifyKind == specifyKind
                    && x.UseCd == useCd
                    && x.MenuCd == menuCd);
        }
    }
}
