using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS181
{
    public partial class PermissionRegistrationModal : ComponentBase
    {
        [Inject]
        public ILogger<MS181> Logger { get; set; } = null!;
        [Inject]
        public IMstPermissionCommandService MstPermissionCommandService { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public List<ExportContainer> SelectedContainers { get; set; } = new();
        [Parameter]
        public MstPermission InputPermission { get; set; } = new();
        [Parameter]
        public bool ShowsPermissionRegistrationModal
        {
            get => _showsPermissionRegistrationModal;
            set
            {
                if (_showsPermissionRegistrationModal == value) return;
                _showsPermissionRegistrationModal = value;
                ShowsPermissionRegistrationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsPermissionRegistrationModalChanged { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private string _loadingListNoBackColor = DefaultColor.BackColor;
        private string _loadingListPermissionDateBackColor = DefaultColor.BackColor;
        private bool _showsPermissionRegistrationModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessages = new();

        private void OpenConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                ValidatePermissionNoAndDate();
                OpenConfirmationModal();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseRegistrationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseRegistrationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task RegisterPermissionNoAndDateButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await RegisterLoadingListPermissionNoAndDateAsync();
                CloseConfirmationModal();
                OpenSavedMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseSavedMessageModal();
                CloseRegistrationModal();
                await OnAfterSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseErrorMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void OpenConfirmationModal()
        {
            _showsConfirmationModal = true;
        }

        private void OpenSavedMessageModal()
        {
            _showsSavedMessageModal = true;
        }

        private void CloseRegistrationModal()
        {
            InputPermission = new();
            ResetInputItemsBackColor();
            ShowsPermissionRegistrationModal = false;
        }

        private void CloseConfirmationModal()
        {
            _showsConfirmationModal = false;
        }

        private void CloseSavedMessageModal()
        {
            _showsSavedMessageModal = false;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
        }

        private void ValidatePermissionNoAndDate()
        {
            ResetInputItemsBackColor();

            if (!InputPermission.LdListNo.MatchesLoadingListNoFormat())
            {
                _loadingListNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「積コンテナ許可番号」は半角英数字(大文字)(改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)11文字以下で入力してください。");
            }

            if (InputPermission.LdListDate is null)
            {
                _loadingListPermissionDateBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「積コンテナ許可日」を選択してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private async ValueTask RegisterLoadingListPermissionNoAndDateAsync()
        {
            foreach (var selectedContainer in SelectedContainers)
            {
                selectedContainer.LoadingListPermissionNo = InputPermission.LdListNo;
                selectedContainer.LoadingListPermissionDate = InputPermission.LdListDate;
                await MstPermissionCommandService.SaveLoadingListPermissionNoAndDateAsync(selectedContainer);
            }
        }

        private void ResetInputItemsBackColor()
        {
            _loadingListNoBackColor = DefaultColor.BackColor;
            _loadingListPermissionDateBackColor = DefaultColor.BackColor;
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            _showsErrorMessageModal = true;
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add(ErrorMessage._unexpectedException);
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }
    }
}