using Microsoft.AspNetCore.Identity;
using MS_WEB.Data;
using MS_WEB.Shared.CommonWrappers;

namespace MS_WEB.Shared.User.FunctionAuthorities
{
    public record FunctionAuthority
    {
        public FunctionAuthority(MenuFunction menuFunction, MenuFunctionAuthorityKind menuFunctionAuthorityKind)
        {
            FunctionCode = menuFunction.Code;
            FunctionName = menuFunction.Name ?? "";
            AuthorityCode = menuFunctionAuthorityKind.Code;
            AuthorityName = menuFunctionAuthorityKind.Name;
        }

        public int FunctionCode { get; init; }
        public string FunctionName { get; init; }
        public int AuthorityCode { get; init; }
        public string AuthorityName { get; init; }

        public bool IsAdministrator
            => AuthorityCode == 1;
    }
}
