using MS_WEB.Shared.CommonWrappers;
using MS_WEB.Shared.User.Groups;

namespace MS_WEB.Shared.Extensions
{
    public static class UserGroupListExtensions
    {
        public static string FindUserGroupName(this IEnumerable<UserGroup> userGroups, Group group)
        {
            var userGroup = userGroups.FirstOrDefault(x => x.Code == group?.Code);
            return userGroup?.Name ?? "";
        }
    }
}
