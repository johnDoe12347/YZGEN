using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS180
{
    public partial class PermissionRegistrationModal : ComponentBase
    {
        [Inject]
        public ILogger<MS180> Logger { get; set; } = null!;
        [Inject]
        public IMstPermissionCommandService MstPermissionCommandService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public List<ImportContainer> SelectedContainers { get; set; } = new();
        [Parameter]
        public bool ShowsPermissionRegistrationModal
        {
            get => _showssPermissionRegistrationModal;
            set
            {
                if (_showssPermissionRegistrationModal == value) return;
                _showssPermissionRegistrationModal = value;
                ShowsPermissionRegistrationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsPermissionRegistrationModalChanged { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }


        private MstPermission _inputPermission = new();
        private string _dischargeListNoBackColor = DefaultColor.BackColor;
        private string _dischargeListPermissionDateBackColor = DefaultColor.BackColor;
        private string _dsListDateTextColor = DefaultColor.DateEmptyTextColor;
        private bool _showssPermissionRegistrationModal = false;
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
                ClosePermissionRegistrationModal();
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
                await RegisterDischargeListPermissionNoAndDateAsync();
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
                ClosePermissionRegistrationModal();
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

        private void ClosePermissionRegistrationModal()
        {
            _inputPermission = new();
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

            if (!_inputPermission.DsListNo.MatchesDischargeListNoFormat())
            {
                _dischargeListNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「卸コンテナ許可番号」は半角数字11桁以下で入力してください。");
            }

            if (_inputPermission.DsListDate == null)
            {
                _dischargeListPermissionDateBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「卸コンテナ許可日」を選択してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private async ValueTask RegisterDischargeListPermissionNoAndDateAsync()
        {
            foreach (var selectedContainer in SelectedContainers)
            {
                selectedContainer.DischargeListPermissionNo = _inputPermission.DsListNo;
                selectedContainer.DischargeListPermissionDate = _inputPermission.DsListDate;
                await MstPermissionCommandService.SaveDischargeListPermissionNoAndDateAsync(selectedContainer);
            }
        }

        private void ResetInputItemsBackColor()
        {
            _dischargeListNoBackColor = DefaultColor.BackColor;
            _dischargeListPermissionDateBackColor = DefaultColor.BackColor;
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

        private async Task DsListDate_OnChangeAsync(ChangeEventArgs e)
        {
            _dsListDateTextColor = DefaultColor.DateEmptyTextColor;
            _inputPermission.DsListDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _inputPermission.DsListDate = Convert.ToDateTime(e.Value);
            _dsListDateTextColor = DefaultColor.TextColor;
        }
    }
}