using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Shared.AccessValidator
{
    public class PageAccessValidator : IPageAccessValidator
    {
        private IMsmMenuAuthorityQueryService _menuAuthorityQueryService;
        private NavigationManager _navigationManager;
        private ILogger<PageAccessValidator> _logger;

        public PageAccessValidator(
            IMsmMenuAuthorityQueryService menuAuthorityQueryService
            , NavigationManager navigationManager
            , ILogger<PageAccessValidator> logger)
        {
            _menuAuthorityQueryService = menuAuthorityQueryService;
            _navigationManager = navigationManager;
            _logger = logger;
        }

        public async ValueTask ValidateAsync(Data.User user, IAppPage appPage)
        {
            try
            {
                var personalAuthority = await _menuAuthorityQueryService.FetchPersonalMenuAuthorityAsync(user, appPage.Id.Value);
                var groupAuthority = await _menuAuthorityQueryService.FetchGroupMenuAuthorityAsync(user.Group, appPage.Id.Value);
                if (personalAuthority is null && groupAuthority is null)
                    throw new InvalidPageAccessException(user, appPage.Id);
            }
            catch (InvalidPageAccessException ex)
            {
                _logger.WriteExpectedExceptionOccured(ex);
                _navigationManager.NavigateToAccessDenied();
            }
        }
    }
}
