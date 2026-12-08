using MS_WEB.Data;
using MS_WEB.Shared.User.Groups;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmMenuAuthorityQueryService
    {
        public ValueTask<List<MsmMenuAuth>> FetchAllAsync();
        public ValueTask<MsmMenuAuth?> FetchPersonalMenuAuthorityAsync(User user, string pageName);
        public ValueTask<MsmMenuAuth?> FetchGroupMenuAuthorityAsync(Group group, string pageName);
        public ValueTask<bool> HasSameMenuAuthAsync(int specifyKind, string useCd);
        public ValueTask<bool> HasSameMenuAuthAsync(int specifyKind, string useCd, string menuCd);
        public ValueTask<bool> HasSameMenuAuthAsync(int specifyKind, string useCd, string menuCd, DateTime? updateTd);
    }
}
