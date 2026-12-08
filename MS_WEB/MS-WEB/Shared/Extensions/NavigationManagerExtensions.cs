using Microsoft.AspNetCore.Components;

namespace MS_WEB.Shared.Extensions
{
    public static class NavigationManagerExtensions
    {
        public static void NavigateToAccessDenied(this NavigationManager navigationManager)
        {
            navigationManager.NavigateTo("access-denied");
        }
    }
}
