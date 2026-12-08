using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS090
{
    public partial class UserDeleteModal : ComponentBase
    {
        [Inject]
        public IUsersCommandService UsersCommandService { get; set; } = null!;
        [Inject]
        public ILogger<UserDeleteModal> Logger { get; set; } = null!;
        [Parameter]
        public bool IsDisplayed
        {
            get => _isDisplayed;
            set
            {
                if (_isDisplayed == value)
                    return;

                _isDisplayed = value;
                if (value is true)
                    ActivateDeleteButton();
                IsDisplayedChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> IsDisplayedChanged { get; set; }
        [Parameter]
        public IReadOnlyList<User> DeletedUsers { get; set; } = new List<User>();
        [Parameter]
        public User OperatingUser { get; set; } = null!;
        [Parameter]
        public EventCallback OnClose { get; set; }

        private bool _isDisplayed = false;
        private bool _showsDeleteCompletionModal = false;
        private List<string> _errorMessages = new();
        private bool _deactivatesDeleteButton = true;


        protected override void OnInitialized()
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private async Task DeleteUsersAsync()
        {
            DeactivateDeleteButton();
            foreach (var deletedUser in DeletedUsers)
                await UsersCommandService.DeleteAsync(deletedUser);
            await OpenDeleteCompletionModalAsync();
        }

        private async ValueTask OpenDeleteCompletionModalAsync()
        {
            _showsDeleteCompletionModal = true;
            await CloseAsync();
        }

        private void ActivateDeleteButton()
            => _deactivatesDeleteButton = false;

        private void DeactivateDeleteButton()
            => _deactivatesDeleteButton = true;

        private async void UserDeleteButton_OnClick()
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                await DeleteUsersAsync();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private async ValueTask CloseAsync()
        {
            IsDisplayed = false;
            if (OnClose.HasDelegate)
                await OnClose.InvokeAsync();
        }

        private async Task CloseButton_OnClick()
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                await CloseAsync();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private async Task SaveSuccessModalCloseButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                await CloseSaveSuccessModalAsync();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private async ValueTask CloseSaveSuccessModalAsync()
        {
            _showsDeleteCompletionModal = false;
            await CloseAsync();
        }

        private bool ShowsErrorModal()
            => _errorMessages.Any();

        private void OpenErrorModal(Exception exception)
        {
            _errorMessages = new() { exception.Message };
        }

        private async void ErrorModalCloseButton_OnClick()
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                CloseErrorModal();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
                await CloseAsync();
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private void CloseErrorModal()
            => _errorMessages.Clear();


    }
}
