using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.User;
using MS_WEB.Shared.User.FunctionAuthorities;

namespace MS_WEB.Services.Queries
{
    public class UsersQueryService : IUsersQueryService
    {
        private UserManager<IdentityUser> _userManager;
        private IMsmCommonQueryService _msmCommonQueryService;
        private IMsmFunctionAuthQueryService _msmFunctionAuthQueryService;

        public UsersQueryService(
            UserManager<IdentityUser> userManager,
            IMsmCommonQueryService msmCommonQueryService,
            IMsmFunctionAuthQueryService msmFunctionAuthQueryService)
        {
            _userManager = userManager;
            _msmCommonQueryService = msmCommonQueryService;
            _msmFunctionAuthQueryService = msmFunctionAuthQueryService;
        }

        public async ValueTask<List<User>> FetchAllAsync()
        {
            var originalUsers = await _userManager.Users.ToListAsync();
            var users = new List<User>();
            foreach (var originalUser in originalUsers)
            {
                var user = await CreateApplicationUserAsync(originalUser);
                users.Add(user);
            }

            return users
                .OrderBy(x => x.Name)
                .ToList();
        }

        public async ValueTask<User> FetchByUserName(string userName)
        {
            var originalUser = await _userManager.FindByNameAsync(userName);
            if (originalUser is null)
                return new();

            return await CreateApplicationUserAsync(originalUser);
        }

        private async ValueTask<User> CreateApplicationUserAsync(IdentityUser identityUser)
        {
            var applicationClaimList = await CreateApplicationClaimListAsync(identityUser);
            var functionAuthorityList = await CreateUserFunctionAuthorityListAsync(identityUser);
            return new(identityUser, applicationClaimList, functionAuthorityList);
        }

        private async ValueTask<ApplicationClaimList> CreateApplicationClaimListAsync(IdentityUser identityUser)
        {
            var userClaims = await _userManager.GetClaimsAsync(identityUser);
            return new(userClaims);
        }

        private async ValueTask<UserFunctionAuthorityList> CreateUserFunctionAuthorityListAsync(IdentityUser identityUser)
        {
            var userMsmFunctionAuthorities = await _msmFunctionAuthQueryService.FetchByUserNameAsync(identityUser.UserName);
            var menuFunctions = await _msmCommonQueryService.FetchMenuFunctionsAsync();
            var menuFunctionAuthorityKinds = await _msmCommonQueryService.FetchMenuFunctionAuthorityKindsAsync();
            var userFunctionAuthorityList = userMsmFunctionAuthorities
                .Select(msmFunctionAuthority =>
                {
                    var targetFunction = menuFunctions
                        .Single(menuFunction => menuFunction.Code == msmFunctionAuthority.FunctionCd);
                    var targetFunctionAuthorityKind = menuFunctionAuthorityKinds
                        .Single(authorityKinds => authorityKinds.Code == msmFunctionAuthority.AuthCd);
                    return new FunctionAuthority(targetFunction, targetFunctionAuthorityKind);
                });

            return new(userFunctionAuthorityList);
        }
    }
}
