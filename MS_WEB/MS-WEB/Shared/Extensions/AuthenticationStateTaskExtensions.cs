using Microsoft.AspNetCore.Components.Authorization;

namespace MS_WEB.Shared.Extensions
{
    public static class AuthenticationStateTaskExtensions
    {
        public static async ValueTask<string> GetUserNameAsync(this Task<AuthenticationState> authenticationStateTask)
        {
            var authenticationState = await authenticationStateTask;
            return authenticationState.User.Identity?.Name ?? "Unknown user";
        }

        public static async ValueTask<bool> ConfirmsUserIsInRoleAsync(this Task<AuthenticationState> authenticationStateTask, string roleName)
        {
            var authenticationState = await authenticationStateTask;
            return authenticationState.User.IsInRole(roleName);
        }

        public static async ValueTask<bool> ConfirmsUserIsAdministratorAsync(this Task<AuthenticationState> authenticationStateTask)
        {
            return await authenticationStateTask.ConfirmsUserIsInRoleAsync("Administrator");
        }


    }
}
