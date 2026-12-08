using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Exceptions;

namespace MS_WEB.Services.Commands
{
    public class UsersCommandService : IUsersCommandService
    {
        private UserManager<IdentityUser> _userManager;
        private MSWeb01Context _context;

        public UsersCommandService(
            UserManager<IdentityUser> userManager,
            MSWeb01Context context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async ValueTask SaveAsync(User user, User executingUser)
        {
            if (user is NewUser newUser)
                await CreateAsync(newUser, executingUser);
            else
                await UpdateAsync(user, executingUser);
        }

        private async ValueTask CreateAsync(NewUser newUser, User executingUser)
        {
            var user = new IdentityUser()
            {
                UserName = newUser.Name,
                Email = newUser.Name,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, newUser.Password);
            if (!result.Succeeded)
            {
                var message = result.Errors.Select(x => x.Description);
                throw new InvalidIdentityException(message);
            }

            await UpdateUserClaimsAsync(newUser);
            await SaveFunctionAuthoritiesAsync(newUser, executingUser);
        }

        private async ValueTask UpdateAsync(User updatedUser, User executingUser)
        {
            await UpdateUserClaimsAsync(updatedUser);
            await SaveFunctionAuthoritiesAsync(updatedUser, executingUser);
        }

        private async ValueTask UpdateUserClaimsAsync(User user)
        {
            var updatedUser = await _userManager.FindByNameAsync(user.Name);
            if (updatedUser is null)
                return;

            var removedUserClaims = await _userManager.GetClaimsAsync(updatedUser);
            await _userManager.RemoveClaimsAsync(updatedUser, removedUserClaims);
            var userClaims = user.ApplicationClaims.Items
                .Select(applicationClaim => applicationClaim.ToClaim())
                .ToList();
            await _userManager.AddClaimsAsync(updatedUser, userClaims);
        }

        private async ValueTask SaveFunctionAuthoritiesAsync(User user, User executingUser)
        {
            var currentFunctionAuthorities = _context.MsmFunctionAuths
                .Where(x => x.UserCd == user.Name)
                .ToArray();
            _context.MsmFunctionAuths.RemoveRange(currentFunctionAuthorities);

            await _context.SaveChangesAsync();

            foreach (var functionAuthority in user.FunctionAuthorities.Items)
            {
                var newFunctionAuthority = new MsmFunctionAuth()
                {
                    UserCd = user.Name,
                    FunctionCd = functionAuthority.FunctionCode,
                    AuthCd = functionAuthority.AuthorityCode,
                    DeleteFlg = 0,
                    LastUpdatedByCd = executingUser.Name,
                    CreateDt = DateTime.Now,
                    UpdateDt = DateTime.Now
                };
                _context.Entry(newFunctionAuthority).State = EntityState.Added;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask<bool> HasAsync(User user)
            => await _userManager.Users
                .AnyAsync(x => x.UserName == user.Name);

        public async ValueTask DeleteAsync(User user)
        {
            if (!await HasAsync(user))
                return;

            var deletedUser = await _userManager.FindByNameAsync(user.Name);
            await _userManager.DeleteAsync(deletedUser);

            var deletedFunctionAuthorities = await _context.MsmFunctionAuths
                .Where(x =>
                    x.UserCd == user.Name
                    && x.DeleteFlg == 0)
                .ToArrayAsync();

            foreach (var deletedFunctionAuthority in deletedFunctionAuthorities)
                deletedFunctionAuthority.DeleteFlg = 1;

            _context.MsmFunctionAuths.UpdateRange(deletedFunctionAuthorities);
            _context.SaveChanges();
        }
    }
}
