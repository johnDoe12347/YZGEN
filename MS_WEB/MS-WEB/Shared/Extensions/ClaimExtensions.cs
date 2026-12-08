using System.Security.Claims;
using MS_WEB.Shared.User;
using MS_WEB.Shared.User.Groups;
using MS_WEB.Shared.User.FunctionAuthorities;
using MS_WEB.Shared.User.OperatorCodes;

namespace MS_WEB.Shared.Extensions
{
    public static class ClaimExtensions
    {
        public static ApplicationClaim ConvertToApplicationClaim(this Claim claim)
        {
            if (claim is null)
                throw new ArgumentNullException(nameof(claim));

            return claim.Type switch
            {
                nameof(Group) => new Group(claim),
                nameof(OperatorCode) => new OperatorCode(claim),
                _ => ApplicationClaim.Invalid
            };
        }
    }
}
